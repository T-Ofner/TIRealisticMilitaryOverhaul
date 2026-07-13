# Realistic Military Overhaul 0.1.0

Realistic Military Overhaul provides configurable national economy scaling and a physics-based space-laser model for Terra Invicta 1.0.39.

## What is included

- A compiled Unity Mod Manager/Harmony assembly: `RealisticMilitaryOverhaul.dll`.
- Complete C# source and a reproducible `Build.ps1`.
- A manually installed replacement `Manual JSON/TILaserWeaponTemplate.json`.
- Editable `Settings.xml` values for economy, optics, range cap, absorption, plasma shielding, concentration, and armor-material bounds.
- Technical documentation in `Documentation/PHYSICS.md`.

## Installation

1. Close Terra Invicta and remove any other Realistic Military Overhaul installation from `Mods/Enabled`.
2. Copy this entire directory into the game's `Mods/Enabled` directory used by Unity Mod Manager.
3. Keep `ModInfo.json`, `Settings.xml`, and `RealisticMilitaryOverhaul.dll` together in that directory.
4. Back up the game's current `TerraInvicta_Data/StreamingAssets/Templates/TILaserWeaponTemplate.json`.
5. Manually copy `Manual JSON/TILaserWeaponTemplate.json` over that game template. The DLL deliberately does not write or replace this file.
6. Start the game and open Unity Mod Manager with `Ctrl+F10`. Confirm that **Realistic Military Overhaul** loaded and that its log reports recalculated laser templates.

Game updates can replace the manually installed JSON. Reapply the included file only after checking that the game's template schema has not changed.

## Economy behavior

The core national economy score follows this formula:

```text
raw = max((GDP_billions ^ IPPowerMultiplier) / BillionsPerIP, 1)
microstateBonus = 1 + 0.5 / (1 + ((raw - 1) / 3)^2)
economyScore = raw * microstateBonus
```

`BillionsPerIP` defaults to `100`. Adviser, occupation, unrest, army, and navy adjustments apply afterward.

With `EnableExtendedEconomyPriorities=true`, the mod applies population scaling and revised Economy, Welfare, emissions, Military, Spoils, infrastructure, and region-transfer inequality behavior.

## Laser behavior

- Range is calculated from wavelength, mirror radius, beam quality, and jitter. The physical limit is where the corrected Airy-disc diameter reaches 1 metre.
- `MaximumOperationalRange_km` defaults to `0`, so the physical 1 m-spot limit is used without a secondary cap. A positive value (for example `5000`) enables an optional engine/gameplay cap.
- Damage rises smoothly as the spot shrinks, but the deposition function is asymptotic and energy-conserving. It cannot diverge at zero range.
- Hot-surface absorption is imperfect, and a concentration-dependent plasma-shielding proxy reduces useful coupling as the spot tightens.
- Armor composition modifies laser coupling using density, heat of vaporization, and any existing `LaserResistance` specialty. Because the game already normalizes armor points to 20 MJ, the extra composition proxy is deliberately damped by a square root and tight clamps; it is a gameplay approximation, not an independent measured absorptivity.
- The two 0.1 nm graser entries are read from raw JSON because the game's declared integer wavelength field otherwise deserializes them to zero.

See `Documentation/PHYSICS.md` for equations and defaults.

## Configuration

Edit `Settings.xml` while the game is closed. Important fields:

- `BillionsPerIP`: default `100`.
- `EnableExtendedEconomyPriorities`: set `false` to retain only GDP-to-IP replacement.
- `TargetSpotDiameter_m`: default `1`.
- `MaximumOperationalRange_km`: default `0` (uncapped physical range); use a positive value to opt into an operational cap.
- `MaximumConcentrationGain`: default `16`.
- `HotSurfaceAbsorption`: default `0.70`.
- `MaximumPlasmaShieldingLoss`: default `0.30`.
- `MinimumArmorMaterialMultiplier` / `MaximumArmorMaterialMultiplier`: default `0.50` / `1.35`.

The bundled manual JSON was generated with the default optics and the operational cap disabled. Runtime calculations override its range fields when the mod is active, so alternate settings still work.

## Known limitations

- True wavelength-dependent armor reflectivity, pulse duration, conductivity, and ablation thresholds are absent from Terra Invicta's templates. Plasma/absorption behavior is therefore a configurable phenomenological model, not a material-science simulation.
- Displayed weapon sizes are hardcoded localization strings and are not derived from `mirrorRadius_cm`; this release documents the mismatch rather than rewriting localization.
- Compatibility target: Terra Invicta 1.0.39.
