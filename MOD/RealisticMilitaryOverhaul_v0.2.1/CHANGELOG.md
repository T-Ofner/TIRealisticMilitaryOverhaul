# Changelog

## 0.2.1 - 2026-07-13

### Laser target acquisition

- Fixed laser target acquisition against armored ships.
- Automated firing logic now recognizes up to one damage point of stopped armor energy when persistent armor erosion is enabled.
- Actual laser damage, material coupling, local armor penetration, and erosion are unchanged.

## 0.2.0 - 2026-07-12

### Energy-conserving laser damage

- Replaced the artificial concentration curve with finite coupled pulse energy.
- A registered in-range hit treats the complete emitted pulse as incident on the struck location.
- Removed the coarse target-cross-section dilution applied after a successful hit.
- Damage is limited by emitted pulse energy and can no longer grow without bound at close range.
- Range improves penetration through a smaller spot and higher fluence rather than creating energy.

### Wavelength and armor interaction

- Added wavelength-dependent absorption for steel, titanium, carbides, composites, foamed metal, nanotube, adamantane, exotic, hybrid, and alien armor.
- Added hot-surface coupling and wavelength-sensitive plasma shielding.
- Preserved each armor's `LaserResistance` modifier without applying it twice.
- Added persistent armor erosion from energy stopped by intact armor.
- Added local-column penetration based on the game's 20 MJ per armor point and 0.005 m2 reference area.
- Preserved radiator interception without applying radiator damage again as hull damage.

### Xasers and grasers

- Treats 10 nm xasers as near-surface EUV/soft-X-ray deposition.
- Treats 0.1 nm grasers as hard X-rays and recovers their raw wavelength from JSON when the game's integer field reads zero.
- Uses armor half-value thickness to divide graser energy between armor heating and transmitted internal radiation.
- Uses the game's reduced irradiation behavior for transmitted graser energy against hab modules.
- Conserves energy across the surface and transmitted portions of each hit.

### Range and settings

- Calculates targeting range from aperture, wavelength, beam quality, pointing jitter, and the configured maximum spot diameter.
- Added `LaserJitterMultiplier`; `1` uses template jitter and `0` represents the ideal diffraction-only limit.
- Stores generated and runtime ranges as whole kilometres, floored so they never exceed the selected spot-size limit.
- Updated all 125 manual JSON range fields. Default values range from 189 km to 49,999 km.
- Exposed all `Settings.xml` options through Unity Mod Manager.
- Optics changes clear cached laser damage ranges; active fire modes may retain cached values until the next battle or reload.

### Economy

- Uses a configurable national economy baseline of $100 billion per investment point by default.
- Retains the one-IP floor, diminishing microstate bonus, and downstream adviser, occupation, unrest, army, and navy modifiers.
- Provides optional revised Economy, Welfare, Military, Spoils, emissions, infrastructure, population-scaling, and region-transfer inequality behavior.

### Compatibility

- Targets Terra Invicta 1.0.39, Unity Mod Manager 0.32.5, and Harmony 2.3.6.
- The manual laser JSON must be reapplied after game updates only when its template schema remains compatible.
