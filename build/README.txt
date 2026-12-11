Valheim:Legolas
===============

Rapid-fire archery for Valheim. Aim your bow, then unleash a stream of arrows.

HOW IT WORKS (with a bow equipped)
- Hold RMB: draw and aim. Full aim takes 3 seconds (AimTime). You cannot shoot before that.
  RMB no longer blocks while a bow is equipped.
- Aim complete + hold RMB and LMB: auto-fire. After each shot the bow is drawn again
  quickly (BurstDrawTime, default 0.2 s = up to 5 arrows per second).
- Release LMB or RMB: auto-fire stops. The next burst needs a full aim again.

Arrows use the vanilla attack: ammo, damage, skill gain and durability work as usual.
Stamina is drained by drawing, as in vanilla.

REQUIREMENTS
- BepInExPack for Valheim

INSTALLATION
- Vortex: install the archive, it goes to BepInEx\plugins\Legolas automatically.
- Manual: extract the "Legolas" folder into <Valheim>\BepInEx\plugins.

CONFIGURATION
BepInEx\config\valheim.legolas.cfg (created on first launch), or in-game via
Configuration Manager (F1):
- Enabled        Enable/disable the mod.
- AimTime        Aiming time before shooting, 2.0 - 3.0 s, step 0.1. Default 3.0.
- BurstDrawTime  Draw time between auto-fire shots, 0.2 - 2.0 s, step 0.1. Default 0.2.

LICENSE
MIT, see LICENSE.txt.
