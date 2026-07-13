# Compatibility and expected behavior

## Supported versions

- Terra Invicta 1.0.39
- Unity Mod Manager 0.32.5
- Harmony 2.3.6

Game updates may change the methods or template schema used by the mod. Check compatibility before reapplying the manual JSON after an update.

## Manual laser JSON

- Contains all 125 laser templates in their normal order.
- Changes only `targetingRange_km`.
- Uses positive whole-kilometre ranges from 189 km to 49,999 km.
- Floors every range at or below the configured 1 m-spot limit.
- Uses default graser ranges of 38,461 km and 49,999 km.

## Laser optics and damage

- The 720 cm Green Phaser Cannon produces a calculated 1 m spot at approximately `9468.397 km`; its stored range is `9468 km`.
- Its 350 MJ pulse couples approximately `237.8 MJ` to steel under the reference conditions in `PHYSICS.md`.
- Against 20 points of steel armor, calculated hull damage rises from zero at long range to approximately `11.89` points at the point-blank limit.
- Nonpenetrating hits can erode armor using stopped energy and removed physical volume.
- Automated firing recognizes armor erosion when evaluating armored targets.
- Material coupling remains bounded between zero and one.
- Invalid optics use the game's standard calculations.

## Graser behavior

- Raw graser wavelength is `0.1 nm`.
- The 1024 cm graser reaches approximately 49,999 km with the default jitter multiplier, 23.86 million km at `0.002`, and 79.94 million km at the ideal diffraction-only setting of `0`.
- Surface absorption and transmitted radiation share one finite energy budget.

## Settings

- All 22 settings are available through Unity Mod Manager.
- Invalid numeric values are replaced with safe defaults and clamped before saving.
- Saving or closing the options panel applies the settings.
- Active battle fire modes may retain cached targeting ranges until the next battle or reload.

## Installation check

After starting Terra Invicta, open Unity Mod Manager with `Ctrl+F10` and confirm that Realistic Military Overhaul is active and reports recalculated laser templates.
