# Laser model and source audit

## Range

Let:

- `r` be `mirrorRadius_cm / 100` in metres;
- `D = 2r` be aperture diameter;
- `lambda` be `wavelength_nm * 1e-9` metres;
- `M2 = max(1, beam_quality)`;
- `j = max(0, jitter_Rad)`;
- `L = 1 m` be the target spot diameter.

The angular diameter is

```text
theta = sqrt((2.44 * M2 * lambda / D)^2 + (2 * j)^2)
```

and the spot diameter at range `R_km` is

```text
d(R) = 1000 * R_km * theta.
```

The physical one-metre-spot range is therefore

```text
R_physical_km = L / (1000 * theta).
```

The factor `2.44` is the Airy first-minimum **diameter** coefficient. Vanilla uses `1.22` inside a method named for spot diameter, which actually applies the Airy-radius coefficient and approximately doubles diffraction-limited range.

With the 60 cm IR battery values (`r=0.60 m`, `lambda=810 nm`, `M2=1.2`, `j=9e-8 rad`), the corrected 1 m range is about `503.885 km`. Both runtime assignment and JSON generation choose the nearest `float` at or below the double-precision result, preventing float rounding from extending the range past the maximum.

Runtime targeting range is

```text
R_operational = min(R_physical, MaximumOperationalRange_km)
```

when the optional operational cap is positive. The default is zero (disabled), so the generated JSON and runtime use the physical 1 m-spot distance. A positive setting enables the secondary compatibility cap.

## Bounded damage and plasma shielding

Terra Invicta's original laser method already computes emitted pulse energy (including faction, officer, and ship bonuses) and the fraction intercepted when the corrected spot is larger than the target. The overhaul retains that energy accounting and adds a localized deposition response without multiplying two independent inverse-area losses.

Let

```text
x = (L / d(R))^2
G = MaximumConcentrationGain
F = x / (G + x - 1)
```

with `F=1` in the zero-spot limit. This curve has three useful properties:

- at a 1 m spot, `F=1/G`;
- it grows continuously as range falls;
- it approaches 1 rather than infinity.

The concentration-dependent plasma-shielding proxy is normalized over the same curve:

```text
P = clamp((F - 1/G) / (1 - 1/G), 0, 1)
eta = HotSurfaceAbsorption * (1 - MaximumPlasmaShieldingLoss * P)
I = min(1, targetArea / spotArea)
E_effective = E_pulse * min(I, F) * eta
```

The original method has already applied intercepted fraction `I`, so the Harmony postfix applies `min(1, F/I) * eta`. This makes total geometric deposition `min(I,F)` rather than `I*F`. Large targets remain limited by localized deposition; small targets remain limited by the energy they intercept. Far-range small-target damage consequently follows the expected inverse-area behavior instead of an artificial `R^-4` double dilution.

Defaults are `G=16`, absorption `0.70`, and maximum plasma loss `0.30`. Thus:

- at the 1 m range, the large-target scale is `0.70 / 16 = 0.04375`;
- in the zero-range limit, the scale is `1 * 0.70 * 0.70 = 0.49`.

The close-range result is finite and below emitted pulse energy. The game's later ±20% damage randomization can raise the 0.49 limit to at most 0.588 of pre-randomization pulse energy, still below both the absorption ceiling and total pulse energy.

Settings normalization also limits plasma shielding to the largest value that keeps this curve monotonic for the selected concentration gain. Thus damage cannot begin falling again as range approaches zero, and the numerical range-to-damage solver retains its monotonic assumption. This is not a pulse-resolved plasma calculation: pulse duration and material-specific plasma thresholds are absent, so the model uses spot concentration rather than claiming a measured fluence threshold.

The JSON `efficiency` field is not applied to target damage. Decompiled `EnergyUsage_GJ` and `HeatGeneration_GJ` show that it is wall-plug efficiency; `shotPower_MJ` is already emitted beam energy.

## Armor composition

The available armor data lacks wavelength-dependent reflectivity, conductivity, and pulse-resolved ablation thresholds. It does provide density `rho`, heat of vaporization `Hv`, and optional specialties.

The material proxy is

```text
q = rho * Hv
q_steel = 7850 * 6.8 = 53380 MJ/m^3
m = clamp(sqrt(q_steel / q), 0.50, 1.35)
```

`m` multiplies the armor's existing `LaserResistance` specialty. A higher result means more incident damage couples through; a lower result means greater resistance. Terra Invicta already normalizes every armor point to 20 MJ through its mass-per-point calculation, so this is intentionally an additional gameplay proxy to make composition affect a hit—not a second independent ablation-energy derivation. The square root and clamps limit, but do not pretend to eliminate, that overlap.

Representative raw material multipliers from the game's armor templates are:

| Armor                                      | Multiplier |
|--------------------------------------------|-----------:|
| Steel                                      |      1.000 |
| Titanium                                   |      1.124 |
| Silicon carbide                            |      1.296 |
| Adamantane                                 |      0.706 |
| Hybrid, before its existing 0.75 specialty |      0.578 |
| Hybrid, combined                           |      0.433 |

The normal ship-facing damage path already requests `LaserResistance`, so patching that lookup covers exact facing material. Hab modules use a separate function that omitted the specialty; the mod temporarily adjusts effective hab armor and restores the persistent armor value after the calculation. This gives habs the same resistance ordering and penetration threshold, although their post-penetration transmitted-damage formula remains the game's separate hab implementation.

## Raw 0.1 nm wavelengths

`TILaserWeaponTemplate.wavelength_nm` is declared as an integer, but two graser JSON entries use `0.1`. The game's serializer converts those to integer zero. When the runtime field is non-positive, this mod reads `wavelength_nm` directly from the raw laser JSON by `dataName`; valid integer fields continue to use the already loaded template value.
