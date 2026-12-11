# Changelog

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project follows [Semantic Versioning](https://semver.org/).

## [1.0.0] - 2026-12-12

### Added
- Aim mode: with a bow equipped, holding RMB draws the bow for `AimTime` seconds; shooting is not possible before the aim completes. RMB no longer blocks while a bow is equipped.
- Auto-fire: after the aim completes, holding RMB + LMB fires continuously, re-drawing the bow in `BurstDrawTime` seconds between shots.
- Releasing LMB or RMB stops auto-fire and requires a full aim again.
- Shot animation speed-up during auto-fire so the fire rate is not capped by the animation length.
- Config: `Enabled`, `AimTime` (2.0 – 3.0 s, step 0.1), `BurstDrawTime` (0.2 – 2.0 s, step 0.1).
- Released under the MIT license.
