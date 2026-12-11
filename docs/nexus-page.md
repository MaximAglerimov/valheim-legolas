# Nexus Mods page draft

Working notes for the Nexus upload form. The description below is BBCode (the Nexus editor format):
paste it into the description field in BBCode/source mode.

## Form fields

- **Game:** Valheim
- **Mod name:** Valheim:Legolas
- **Version:** 1.0.0
- **Summary (short):** Rapid-fire archery. Aim your bow for 3 seconds, then hold both mouse buttons to fire a stream of arrows - up to 5 per second.
- **Category / tags:** pick the combat / weapons-related category and accurate tags (bow, archery, combat, gameplay). Nexus rules require tags to match the mod.
- **Requirements:** BepInExPack for Valheim
- **File:** `dist\Legolas-1.0.0.zip` (built by `build\release.ps1`), category "Main file".
- **File description:** Initial release.
- **Images:** at least one; a GIF/video of a burst works best.
- **Permissions:** decide "AI Training/Tool Usage" and "Forks/Parallel Versions" (default "Ask Me").
- **AI disclosure:** TODO (owner decision) - the code was largely written with an AI assistant (Claude).
  Nexus 2026 policy: "AI-Generated Content" if AI produced the majority of the code;
  "AI Assisted" requires listing tools, what exactly is AI output, and development history.
- **Source code link (optional):** link to the public repository, if published.

## Description (BBCode)

```bbcode
[size=5][b]Valheim:Legolas[/b][/size]

Turns the bow into a rapid-fire weapon. Take your time to aim - then unleash a stream of arrows.

[size=4][b]How it works[/b][/size]
With a bow equipped:
[list]
[*][b]Hold RMB[/b] - draw and aim. A full aim takes 3 seconds. You cannot shoot before the aim is complete. (RMB does not block while a bow is equipped.)
[*][b]Aim complete - hold RMB + LMB[/b] - auto-fire! After each shot the bow is drawn again in just 0.2 seconds: up to 5 arrows per second.
[*][b]Release LMB or RMB[/b] - auto-fire stops. The next burst needs a full aim again.
[/list]

Every shot uses the vanilla attack: ammo, damage, skill gain, durability and stamina drain work as usual. Each auto-fire arrow is fired at full draw. Other weapons are not affected.

[size=4][b]Configuration[/b][/size]
[code]BepInEx\config\valheim.legolas.cfg[/code] (created on first launch), or in-game with Configuration Manager (F1):
[list]
[*][b]Enabled[/b] - enable/disable the mod.
[*][b]AimTime[/b] - aiming time before shooting, 2.0 - 3.0 s (step 0.1). Default: 3.0.
[*][b]BurstDrawTime[/b] - draw time between auto-fire shots, 0.2 - 2.0 s (step 0.1). Default: 0.2 (5 arrows/s).
[/list]

[size=4][b]Requirements[/b][/size]
[list]
[*]BepInExPack for Valheim
[/list]

[size=4][b]Installation[/b][/size]
[list]
[*][b]Vortex:[/b] click "Mod Manager Download" - the mod is installed to BepInEx\plugins\Legolas.
[*][b]Manual:[/b] extract the [i]Legolas[/i] folder from the archive into [i]<Valheim>\BepInEx\plugins[/i].
[/list]

[size=4][b]Compatibility[/b][/size]
[list]
[*]Client-side: only changes how your own character shoots. Shots go through the vanilla attack, so other players see them normally.
[*]Not yet tested in multiplayer.
[*]May conflict with other mods that change bow controls or bow draw (e.g. mods that move drawing to RMB).
[/list]
```
