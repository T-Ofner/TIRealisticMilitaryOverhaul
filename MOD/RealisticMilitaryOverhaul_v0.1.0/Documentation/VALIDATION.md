# Compatibility and expected behavior

## Supported versions

- Terra Invicta 1.0.39
- Unity Mod Manager 0.32.5
- Harmony 2.3.6

Game updates may change the methods or template schema used by the mod. Check compatibility before reapplying the manual JSON after an update.

## Laser optics

- The 60 cm IR battery produces a calculated 1 m spot at approximately `503.885 km`.
- Targeting ranges remain at or below their physical spot-size limit.
- All 125 bundled JSON ranges use the uncapped 1 m-spot formula.
- The replacement JSON changes only `targetingRange_km` values.

## Laser damage

- The default damage scale is `0.043750` at the 1 m spot.
- The default zero-range limit is finite at `0.490000` of the pre-randomization pulse energy.
- Armor multipliers follow the density, heat-of-vaporization, and specialty formula documented in `PHYSICS.md`.
- Invalid optics use the game's standard calculations.

## Installation check

After starting Terra Invicta, open Unity Mod Manager with `Ctrl+F10` and confirm that Realistic Military Overhaul is active and reports recalculated laser templates.
