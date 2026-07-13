# Manual laser JSON installation

`TILaserWeaponTemplate.json` is intentionally not installed or modified by the DLL.

1. Close Terra Invicta.
2. Back up `TerraInvicta_Data/StreamingAssets/Templates/TILaserWeaponTemplate.json`.
3. Copy the JSON file from this directory over that game file.
4. Keep the backup so the original can be restored before troubleshooting or updating the game.

The replacement preserves every template property except `targetingRange_km`. All 125 ranges use:

```text
mirror diameter D = 2 * mirrorRadius_cm / 100
angular spot diameter = sqrt((2.44 * beam_quality * wavelength / D)^2 + (2 * jitter * LaserJitterMultiplier)^2)
range = 1 metre / angular spot diameter
stored range = floor(range in kilometres)
```

Ranges are integer-valued kilometres stored in the game's float field. Flooring ensures that serialization never extends a weapon beyond the selected 1 m spot limit.

The bundled file uses `LaserJitterMultiplier=1`. That produces graser ranges of 38,461 and 49,999 km after flooring. Passing `-LaserJitterMultiplier 0.002` to the generator produces roughly 18.3 and 23.9 million km; `0` produces the ideal diffraction-only limits of roughly 60.0 and 79.9 million km. Use `-MaximumOperationalRange_km` if those scales are unsuitable for combat.

The generator matches the game's float precision for beam quality and jitter while retaining the two raw `0.1 nm` graser wavelengths. It accepts explicit `-SourcePath` and `-OutputPath` arguments and writes only the selected output file; the DLL never invokes it.
