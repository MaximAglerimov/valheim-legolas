using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace Legolas
{
    /// <summary>
    /// Legolas mode phases for the local player holding a bow.
    /// </summary>
    internal enum Phase
    {
        Idle,    // RMB not held
        Aiming,  // RMB held, aiming in progress (full draw takes AimTime)
        Ready,   // aim complete, waiting for LMB
        Burst    // RMB + LMB: auto-fire, full draw takes BurstDrawTime
    }

    internal static class LegolasState
    {
        public static Phase Phase = Phase.Idle;
        public static bool Rmb;
        public static bool Lmb;

        /// <summary>Mod enabled, this is the local player and a bow (draw weapon) is equipped.</summary>
        public static bool IsActive(Humanoid character)
        {
            if (!LegolasPlugin.Enabled.Value) return false;
            if (!(character is Player player) || player != Player.m_localPlayer) return false;
            ItemDrop.ItemData weapon = player.GetCurrentWeapon();
            return weapon != null && weapon.m_shared.m_attack.m_bowDraw;
        }

        public static void Reset()
        {
            Phase = Phase.Idle;
            Rmb = false;
            Lmb = false;
        }
    }

    /// <summary>
    /// Intercepts input: with a bow equipped, RMB does not block and LMB does not draw directly.
    /// Drawing is then driven by BowDrawPatch through m_attackHold.
    /// </summary>
    [HarmonyPatch(typeof(Player), nameof(Player.SetControls))]
    internal static class SetControlsPatch
    {
        private static void Prefix(Player __instance, ref bool attack, ref bool attackHold, ref bool block, ref bool blockHold)
        {
            if (__instance != Player.m_localPlayer) return;

            if (!LegolasState.IsActive(__instance))
            {
                LegolasState.Reset();
                return;
            }

            LegolasState.Lmb = attackHold;
            LegolasState.Rmb = blockHold;

            attack = false;
            attackHold = false;
            block = false;
            blockHold = false;
        }
    }

    /// <summary>
    /// Drives the vanilla bow draw. Vanilla logic:
    /// m_attackHold == true  - the bow is being drawn (and stamina is drained);
    /// m_attackHold == false while m_attackDrawTime > 0 - the arrow is released.
    /// We only decide when to hold and when to release.
    /// </summary>
    [HarmonyPatch(typeof(Player), "UpdateAttackBowDraw")]
    internal static class BowDrawPatch
    {
        private static void Prefix(Player __instance, ItemDrop.ItemData weapon,
            ref bool ___m_attackHold, ref float ___m_attackDrawTime, ZSyncAnimation ___m_zanim, Animator ___m_animator)
        {
            if (!LegolasState.IsActive(__instance)) return;

            // RMB released - cancel everything without shooting.
            if (!LegolasState.Rmb)
            {
                if (LegolasState.Phase != Phase.Idle)
                {
                    CancelDraw(weapon, ref ___m_attackDrawTime, ___m_zanim);
                }
                LegolasState.Phase = Phase.Idle;
                ___m_attackHold = false;
                return;
            }

            // Draw is blocked (no ammo, minor action, etc.) - let vanilla reset the timer.
            if (___m_attackDrawTime < 0f)
            {
                ___m_attackHold = false;
                return;
            }

            float pct = __instance.GetAttackDrawPercentage();

            switch (LegolasState.Phase)
            {
                case Phase.Idle:
                    LegolasState.Phase = Phase.Aiming;
                    ___m_attackHold = true;
                    break;

                case Phase.Aiming:
                    ___m_attackHold = true;
                    if (pct >= 1f)
                    {
                        LegolasState.Phase = Phase.Ready;
                    }
                    break;

                case Phase.Ready:
                    ___m_attackHold = true;
                    if (LegolasState.Lmb && !__instance.InAttack())
                    {
                        // First shot of the burst: release the string, vanilla fires the arrow.
                        LegolasState.Phase = Phase.Burst;
                        ___m_attackHold = false;
                    }
                    break;

                case Phase.Burst:
                    if (!LegolasState.Lmb)
                    {
                        // LMB released - burst interrupted, aiming starts over.
                        CancelDraw(weapon, ref ___m_attackDrawTime, ___m_zanim);
                        LegolasState.Phase = Phase.Aiming;
                        ___m_attackHold = true;
                        break;
                    }
                    ShotAnimation.SpeedUp(__instance, ___m_animator, ___m_zanim);
                    ___m_attackHold = true;
                    // Fire once the quick draw is complete and the previous shot animation has finished
                    // (otherwise vanilla rejects the attack and the draw is wasted).
                    if (pct >= 1f && !__instance.InAttack())
                    {
                        ___m_attackHold = false;
                    }
                    break;
            }
        }

        private static void CancelDraw(ItemDrop.ItemData weapon, ref float drawTime, ZSyncAnimation zanim)
        {
            drawTime = 0f;
            string anim = weapon?.m_shared.m_attack.m_drawAnimationState;
            if (!string.IsNullOrEmpty(anim))
            {
                zanim.SetBool(anim, false);
            }
        }
    }

    /// <summary>
    /// Speeds up the shot (attack) animation during a burst so that it fits into BurstDrawTime.
    /// Vanilla does not allow the next shot until the attack animation ends, so without this
    /// the fire rate is capped by the animation length.
    /// Vanilla resets the animator speed to 1 by itself once the attack animation is over
    /// (CharacterAnimEvent.CustomFixedUpdate), so nothing outside the shot is affected.
    /// The animator speed is synced over the network, so other players see the fast shots too.
    /// </summary>
    internal static class ShotAnimation
    {
        // Safety cap for the animator speed multiplier.
        private const float MaxSpeed = 10f;

        private static readonly int AttackTag = ZSyncAnimation.GetHash("attack");

        // Natural (speed 1) length of each attack animation state, keyed by its full path hash.
        private static readonly Dictionary<int, float> BaseLengths = new Dictionary<int, float>();

        public static void SpeedUp(Player player, Animator animator, ZSyncAnimation zanim)
        {
            if (animator == null || zanim == null || !player.InAttack()) return;

            // Same layer and tag check as vanilla Character.InAttack().
            AnimatorStateInfo state;
            if (animator.IsInTransition(0) && animator.GetNextAnimatorStateInfo(0).tagHash == AttackTag)
            {
                state = animator.GetNextAnimatorStateInfo(0);
            }
            else
            {
                state = animator.GetCurrentAnimatorStateInfo(0);
                if (state.tagHash != AttackTag) return;
            }

            if (!BaseLengths.TryGetValue(state.fullPathHash, out float baseLength))
            {
                // Measure the natural length only while the animator still runs at normal speed.
                if (Mathf.Abs(animator.speed - 1f) > 0.01f || state.length <= 0f) return;
                baseLength = state.length;
                BaseLengths[state.fullPathHash] = baseLength;
                LegolasPlugin.Log.LogDebug($"Shot animation length: {baseLength:0.000} s");
            }

            float speed = Mathf.Clamp(baseLength / LegolasPlugin.BurstDrawTime.Value, 1f, MaxSpeed);
            if (Mathf.Abs(animator.speed - speed) > 0.01f)
            {
                zanim.SetSpeed(speed);
            }
        }
    }

    /// <summary>
    /// Replaces the full draw duration depending on the phase.
    /// Vanilla uses the draw percentage to compute arrow damage, velocity and accuracy.
    /// </summary>
    [HarmonyPatch(typeof(Humanoid), nameof(Humanoid.GetAttackDrawPercentage))]
    internal static class DrawPercentagePatch
    {
        private static void Postfix(Humanoid __instance, ref float __result, float ___m_attackDrawTime)
        {
            if (___m_attackDrawTime <= 0f) return;
            if (!LegolasState.IsActive(__instance)) return;

            float fullDraw = LegolasState.Phase == Phase.Burst
                ? LegolasPlugin.BurstDrawTime.Value
                : LegolasPlugin.AimTime.Value;

            __result = Mathf.Clamp01(___m_attackDrawTime / Mathf.Max(0.01f, fullDraw));
        }
    }
}
