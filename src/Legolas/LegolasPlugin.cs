using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace Legolas
{
    [BepInPlugin(Guid, ModName, ModVersion)]
    public class LegolasPlugin : BaseUnityPlugin
    {
        public const string Guid = "valheim.legolas";
        public const string ModName = "Valheim:Legolas";
        public const string ModVersion = "1.0.0";

        internal static ManualLogSource Log;
        internal static ConfigEntry<bool> Enabled;
        internal static ConfigEntry<float> AimTime;
        internal static ConfigEntry<float> BurstDrawTime;

        private const float AimTimeMin = 2f;
        private const float AimTimeMax = 3f;
        private const float AimTimeStep = 0.1f;

        private const float BurstDrawTimeMin = 0.2f;
        private const float BurstDrawTimeMax = 2f;
        private const float BurstDrawTimeStep = 0.1f;

        private Harmony _harmony;

        private void Awake()
        {
            Log = Logger;

            Enabled = Config.Bind("General", "Enabled", true,
                "Enable the mod. When disabled, bows behave as in vanilla.");

            AimTime = Config.Bind("General", "AimTime", 3f,
                new ConfigDescription(
                    "Aiming time (full draw while holding RMB) in seconds before shooting is allowed. Step: 0.1.",
                    new AcceptableValueRange<float>(AimTimeMin, AimTimeMax)));

            BurstDrawTime = Config.Bind("General", "BurstDrawTime", 0.2f,
                new ConfigDescription(
                    "Bow draw time between shots in auto-fire mode, in seconds. " +
                    "0.2 = up to 5 arrows per second, if the shot animation keeps up. Step: 0.1.",
                    new AcceptableValueRange<float>(BurstDrawTimeMin, BurstDrawTimeMax)));

            // ConfigurationManager has no slider step setting, so snap the values to 0.1 on every change.
            AimTime.SettingChanged += (_, __) => SnapToStep(AimTime, AimTimeStep);
            SnapToStep(AimTime, AimTimeStep);
            BurstDrawTime.SettingChanged += (_, __) => SnapToStep(BurstDrawTime, BurstDrawTimeStep);
            SnapToStep(BurstDrawTime, BurstDrawTimeStep);

            _harmony = new Harmony(Guid);
            _harmony.PatchAll();
            Log.LogInfo($"{ModName} {ModVersion} loaded");
        }

        /// <summary>
        /// Rounds the entry to the nearest multiple of step. Setting Value raises SettingChanged again,
        /// but the second call finds the value already rounded and does nothing.
        /// </summary>
        private static void SnapToStep(ConfigEntry<float> entry, float step)
        {
            float snapped = Mathf.Round(entry.Value / step) * step;
            snapped = (float)System.Math.Round(snapped, 3);
            if (snapped != entry.Value)
            {
                entry.Value = snapped;
            }
        }

        private void OnDestroy()
        {
            _harmony?.UnpatchSelf();
        }
    }
}
