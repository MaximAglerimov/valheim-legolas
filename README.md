# Valheim:Legolas

A BepInEx mod for Valheim that turns the bow into a rapid-fire weapon: aim first, then unleash a stream of arrows.

## Gameplay

With a bow equipped:

| Input | Result |
|---|---|
| Hold **RMB** | Draw and aim. A full aim takes `AimTime` (3 s by default). Shooting is not possible before that. RMB does not block while a bow is equipped. |
| Aim complete, hold **RMB + LMB** | Auto-fire. After each shot the vanilla draw runs again, but takes only `BurstDrawTime` (0.2 s by default, up to 5 arrows per second). |
| Release **LMB** or **RMB** | Auto-fire stops. The next burst needs a full aim again. |

Every shot goes through the vanilla attack code, so ammo, damage, skill gain, durability and stamina drain work as usual. Each auto-fire shot is fired at full draw. During a burst the shot animation is sped up to fit into `BurstDrawTime`.

Other weapons are not affected.

## Configuration

`BepInEx\config\valheim.legolas.cfg` (created on first launch), or in-game via Configuration Manager (F1):

| Key | Range | Default | Description |
|---|---|---|---|
| `Enabled` | true / false | true | Enable the mod. When disabled, bows behave as in vanilla. |
| `AimTime` | 2.0 – 3.0, step 0.1 | 3.0 | Aiming time in seconds before shooting is allowed. |
| `BurstDrawTime` | 0.2 – 2.0, step 0.1 | 0.2 | Draw time between shots in auto-fire mode, in seconds. |

## Installation

Requires [BepInExPack for Valheim](https://thunderstore.io/c/valheim/p/denikson/BepInExPack_Valheim/).

- **Vortex:** install the release archive; it goes to `BepInEx\plugins\Legolas`.
- **Manual:** extract the `Legolas` folder from the release archive into `<Valheim>\BepInEx\plugins`.

## Building from source

Requirements: .NET SDK (any version that can build `netstandard2.1`), Valheim with BepInEx installed.

```powershell
dotnet build src\Legolas\Legolas.csproj -c Release
```

The project references the game and BepInEx assemblies from the Valheim folder. The default path is
`C:\Program Files (x86)\Steam\steamapps\common\Valheim`; override it with `-p:ValheimDir="..."` or the
`VALHEIM_DIR` environment variable. After a build the DLL is copied to `BepInEx\plugins\Legolas`
(disable with `-p:DeployToGame=false`).

### Release package

```powershell
powershell -ExecutionPolicy Bypass -File build\release.ps1
```

Creates `dist\Legolas-<version>.zip` ready for upload. The script checks that the version in
`Legolas.csproj` matches `LegolasPlugin.ModVersion`.

## License

[MIT](LICENSE)

## How it works

- `SetControlsPatch` (prefix on `Player.SetControls`): with a bow equipped, captures LMB/RMB and hides them from vanilla (no block on RMB, no direct draw on LMB).
- `BowDrawPatch` (prefix on `Player.UpdateAttackBowDraw`): a small state machine (Idle → Aiming → Ready → Burst) that drives the vanilla draw via `m_attackHold` — holding draws, releasing fires.
- `DrawPercentagePatch` (postfix on `Humanoid.GetAttackDrawPercentage`): replaces the full draw duration with `AimTime` or `BurstDrawTime` depending on the phase.
- `ShotAnimation`: during a burst, raises the animator speed so the shot animation fits into `BurstDrawTime`. Vanilla resets the speed after the attack ends.
