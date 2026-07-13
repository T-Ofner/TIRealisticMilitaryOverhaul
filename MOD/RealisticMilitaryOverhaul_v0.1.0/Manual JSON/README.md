# Manual JSON installation

`TILaserWeaponTemplate.json` is intentionally **not** installed or modified by the DLL.

1. Close Terra Invicta.
2. Back up the current game file at `TerraInvicta_Data/StreamingAssets/Templates/TILaserWeaponTemplate.json`.
3. Manually replace it with the file in this directory.
4. Keep the backup so the original can be restored before troubleshooting or updating the game.

The replacement preserves every game-template property except `targetingRange_km`. Those 125 values use the same defaults as the runtime model:

```text
mirror diameter D = 2 * mirrorRadius_cm / 100
angular spot diameter = sqrt((2.44 * beam_quality * wavelength / D)^2 + (2 * jitter)^2)
range = 1 metre / angular spot diameter
operational cap = disabled (the JSON uses the physical 1 m-spot range)
```

Ranges are serialized as round-trip `float` values. When the nearest float would round upward past the physical limit, the generator uses the immediately preceding representable float, so the game's `targetingRange_km` field remains at or inside the 1 m-spot maximum.

The generator also casts `beam_quality` and `jitter_Rad` to the game's runtime `float` precision before calculating range. Decimal wavelength remains double precision only for the raw 0.1 nm graser fallback.

`Tools/GenerateLaserJson.ps1` leaves the game template unchanged and writes only to this mod directory.
