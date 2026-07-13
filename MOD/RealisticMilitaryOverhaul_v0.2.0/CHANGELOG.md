# Changelog

## 0.2.0 - 2026-07-12

### Energy-conserving laser damage

- Replaced the artificial concentration curve with finite coupled pulse energy.
- A registered in-range hit treats the complete emitted pulse as incident on the struck location.
- Removed the coarse target-cross-section dilution applied after a successful hit.
- Damage is limited by the emitted pulse energy and can no longer grow without bound at close range.
- Range improves penetration through a smaller spot and higher fluence rather than creating energy.
- Tooltips, automated targeting estimates, strategic damage, and point defense use a bounded reference wavelength profile.

### Wavelength and armor interaction

- Added spectral absorption profiles for steel, titanium, silicon carbide, boron carbide, composite, foamed metal, nanotube, adamantane, exotic, hybrid, and alien armor.
- Added log-wavelength interpolation across ultraviolet, visible, and near-infrared wavelengths.
- Added hot-surface coupling and wavelength-sensitive plasma shielding.
- Preserved each armor's `LaserResistance` modifier without applying it twice.
- Added a conservative fallback profile for unknown or modded armor.

### Local armor penetration and erosion

- Based penetration on the game's definition of one armor point as 20 MJ over a 0.005 m2 reference patch.
- Replaced nonlinear armor scaling with the energy needed to remove the local armor column beneath the beam.
- Added persistent armor erosion from energy stopped by intact armor.
- Applied erosion after the current hit resolves, allowing later hits to exploit damaged armor.
- Added corresponding behavior for tactical hab combat.
- Preserved radiator interception without applying radiator damage again as hull damage.

### Xasers and grasers

- Treats 10 nm xasers as near-surface EUV/soft-X-ray deposition.
- Treats 0.1 nm grasers as hard X-rays and recovers their raw wavelength from JSON when the game's integer field reads zero.
- Uses `xRayHalfValue_cm` and incidence-adjusted armor thickness to divide graser energy between armor heating and transmission.
- Routes transmitted graser energy into internal radiation damage on ships.
- Uses the game's reduced irradiation behavior for transmitted graser energy against hab modules.
- Conserves the harmful-energy budget across surface and transmitted portions.

### Range and manual JSON

- Calculates range from aperture, wavelength, beam quality, pointing jitter, and the configured maximum spot diameter.
- Added `LaserJitterMultiplier`; `1` uses template jitter and `0` represents the ideal diffraction-only limit.
- Stores generated and runtime targeting ranges as whole kilometres, floored so they never exceed the selected spot-size limit.
- Updated all 125 manual JSON range fields. Default values range from 189 km to 49,999 km.
- Added an optional operational range cap.

### Settings and reliability

- Exposed all `Settings.xml` options in the Unity Mod Manager menu with bounds and tooltips.
- Settings are normalized, saved, and applied through UMM Save or when the options panel closes.
- Disabling the mod restores the original in-memory laser ranges.
- Invalid optics fall back to the game's original behavior.
- Optics changes clear cached laser damage ranges; active fire modes may retain cached values until the next battle or reload.

### Economy

- Uses a configurable national economy baseline of $100 billion per investment point by default.
- Retains the one-IP floor, diminishing microstate bonus, and downstream adviser, occupation, unrest, army, and navy modifiers.
- Provides optional revised Economy, Welfare, Military, Spoils, emissions, infrastructure, population-scaling, and region-transfer inequality behavior.

### Compatibility

- Targets Terra Invicta 1.0.39, Unity Mod Manager 0.32.5, and Harmony 2.3.6.
- The manual laser JSON must be reapplied after game updates only when its template schema remains compatible.
