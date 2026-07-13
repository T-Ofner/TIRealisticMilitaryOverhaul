# Changelog

All notable changes to Realistic Military Overhaul are recorded here.

## 0.1.0 - 2026-07-12

### Distribution

- Added a Unity Mod Manager manifest targeting UMM 0.32.5 and Terra Invicta 1.0.39.
- Added Harmony 2.3.6 integration with reversible enable/disable behavior.
- Included the compiled mod, symbols, source code, and build script.
- Added `Tools/GenerateLaserJson.ps1`, which reads the game's laser template and writes the replacement to the mod's `Manual JSON` directory.
- Added installation, configuration, physics, validation, and manual-JSON documentation.

### Economy overhaul

- Set the default baseline to `$100 billion per IP` (GDP of $20T = 200 IP).

- Left vanilla adviser, occupation, unrest, army, and navy adjustments downstream of economy score.
- Extended behavior behind `EnableExtendedEconomyPriorities`:
  - inverse population scaling for priority effects;
  - institution/core/resource-based Economy returns;
  - Economy and Welfare completion behavior;
  - infrastructure and decolonization thresholds;
  - Welfare inequality return model;
  - large-economy Military dampening;
  - per-capita/institutional Spoils returns;
  - configurable economy emissions multiplier;
  - GDP- and population-aware inequality after region transfer.

### Laser JSON (manual replacement)

- Added a complete replacement `Manual JSON/TILaserWeaponTemplate.json` for manual installation by the user.
- Regenerated all 125 `targetingRange_km` fields with the corrected, uncapped Airy-disc 1 m-diameter calculation.
- Verified the replacement JSON parses successfully.
- The replacement preserves the game's template properties and changes only `targetingRange_km` values.
- Kept JSON installation outside the DLL; neither the mod nor its build process writes to the game installation.

### Laser runtime overhaul

- Replaced the mislabeled vanilla Airy-radius coefficient with the physical Airy-disc diameter coefficient `2.44`.
- Added dynamic range calculation from:
  - `mirrorRadius_cm`;
  - `wavelength_nm`;
  - `beam_quality`;
  - `jitter_Rad`;
  - configurable target spot diameter (default 1 m).
- Added an optional operational compatibility cap. It defaults to zero, so the physical 1 m-spot distance controls range.
- Applied calculated ranges after template initialization so all direct field consumers see the new values.
- Replaced the old cached point-defense damage-range solution with a numerical solution based on the new damage curve.
- Updated projectile-defense range behavior so it cannot exceed the recalculated template range.
- Corrected spot area for live combat, automated targeting estimates, simulations, and bombardment through the shared laser damage path.
- Added a smooth, bounded concentration response. Damage increases as range falls but approaches a finite asymptote rather than infinity.
- Added imperfect hot-surface absorption and a concentration-dependent plasma-shielding proxy.
- Preserved target interception and emitted-pulse-energy accounting; target damage never manufactures energy.
- Combined target interception and localized deposition as `min(intercepted fraction, deposition response)`, preventing artificial inverse-area double counting on small targets.
- Replaced the old `baseArmor^1.5 * spotArea` double-scaling path with linear armor because range concentration is now represented in bounded deposited energy.
- Added range-dependent ablative chipping capped at 25%.
- Added composition-sensitive laser coupling using armor density, heat of vaporization, and existing `LaserResistance` specialties.
- Added the same material-resistance ordering and penetration threshold to the separate hab-module damage path while retaining its distinct post-penetration formula.
- Added a raw-JSON wavelength fallback for the two 0.1 nm graser entries that otherwise deserialize to zero through the game's integer field.
- Target damage does not multiply JSON `efficiency`, because the game treats it as wall-plug efficiency while `shotPower_MJ` is emitted energy.

### Safeguards

- Validated and clamped every editable optics, concentration, absorption, plasma, armor, and economy setting.
- Replaced non-finite editable values with documented defaults before clamping.
- Dynamically caps plasma shielding at the monotonic limit for the selected concentration gain, ensuring damage always rises or plateaus as range falls.
- Falls back to the JSON targeting range if radius/wavelength optics are invalid.
- Retains vanilla spot, damage, armor-range, chipping, and point-defense calculations when optics are invalid instead of treating malformed data as maximum concentration.
- Uses double precision for range and spot calculations before assigning the game's float field.
- Matches JSON generation to the runtime precision of integer radius/wavelength fields and float beam-quality/jitter fields, while preserving raw decimal graser wavelength.
- Assigns the nearest representable float at or below the physical range so float rounding cannot extend a weapon past the 1 m-spot limit.
- Bounds the deposition response to `[0,1]`.
- Bounds absorption to `[0,1]` and maximum plasma loss below 100%.
- Bounds armor-material response with configurable defaults of `0.50` and `1.35`.
- Avoids applying range concentration simultaneously to both damage and armor, preventing double counting.
- Uses the game's 0.005 m² armor/damage reference area in point-defense range solving rather than a ship-sized target area.
- Restores original in-memory laser ranges when the UMM mod is disabled.

### Compatibility and behavior

- Targets Terra Invicta 1.0.39, Unity Mod Manager 0.32.5, and Harmony 2.3.6.
- The 60 cm IR battery produces a 1.000000 m spot at approximately 503.885 km; JSON and runtime ranges remain at or below the physical limit.
- The default damage scale is 0.043750 at the 1 m spot and approaches a finite 0.490000 zero-range limit.
- Armor-material multipliers follow the documented density, heat-of-vaporization, and specialty formula.
