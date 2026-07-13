# Laser physics model - version 0.2.0

This model is designed around three constraints:

1. A successful in-range hit places the complete emitted pulse on the struck location.
2. Finite pulse energy must never produce infinite damage.
3. Range changes penetration through spot area and fluence, rather than through an arbitrary energy multiplier.

## Optical range

The game stores `mirrorRadius_cm` as a radius. The aperture diameter is therefore:

```text
D = 2 * mirrorRadius_cm / 100
```

The far-field angular spot diameter is:

```text
thetaDiffraction = 2.44 * M2 * wavelength / D
thetaJitter = 2 * jitter * LaserJitterMultiplier
theta = sqrt(thetaDiffraction^2 + thetaJitter^2)
```

At range `R`:

```text
spotDiameter = R * theta
spotArea = pi * spotDiameter^2 / 4
```

The default targeting limit is where `spotDiameter = 1 m`. Runtime and JSON ranges are floored to whole kilometres. Flooring keeps the stored range at or inside the physical spot limit.

`LaserJitterMultiplier` defaults to `1`, which uses the pointing stability stated in each template. The two graser apertures are diffraction-limited to roughly 60.0 and 79.9 million km, but their stated jitter dominates the diffraction term and reduces the one-metre-spot ranges to roughly 38,462 and 50,000 km. A multiplier of `0.002` gives roughly 18.3 and 23.9 million km. A multiplier of `0` is the ideal diffraction-only case, not the realistic default. Extreme settings also create long light times and engine-scale risks, so `MaximumOperationalRange_km` can impose an upper cap.

## Full-hit energy accounting

Once combat registers a laser hit, the model assumes the complete emitted pulse reaches the struck location:

```text
Eincident = emitted pulse energy after ship/faction weapon bonuses
fluence = Eincident / spotArea
```

`efficiency` is not applied to the target. In the game's code it is wall-plug efficiency: it controls electrical consumption and waste heat, while `shotPower_MJ` is already emitted beam energy.

The game randomizes constructed damage to 80-120% after the weapon-level reference coupling is calculated. At the target, the mod numerically recovers the corresponding per-shot incident energy, recomputes coupling for the struck material at that same fluence, and caps the result at the recovered energy. The random roll is therefore interpreted as pulse-energy variation; it cannot make the material correction multiply energy without limit.

## Wavelength- and material-dependent absorption

Armor data does not include complex refractive index, coating, or measured spectral reflectivity. Version 0.2.0 therefore uses explicit cold-surface engineering priors and log-wavelength interpolation between 1080, 540, and 270 nm.

| Armor profile | 1080 nm | 540 nm | 270 nm |
|---|---:|---:|---:|
| Steel | 0.350 | 0.450 | 0.650 |
| Titanium | 0.385 | 0.480 | 0.680 |
| Silicon carbide | 0.450 | 0.600 | 0.850 |
| Boron carbide | 0.700 | 0.800 | 0.920 |
| Composite | 0.700 | 0.800 | 0.920 |
| Foamed metal | 0.750 | 0.820 | 0.920 |
| Nanotube | 0.930 | 0.960 | 0.980 |
| Adamantane | 0.250 | 0.350 | 0.750 |
| Exotic | 0.500 | 0.600 | 0.850 |
| Hybrid | 0.500 | 0.600 | 0.850 |
| Unknown/modded armor fallback | 0.500 | 0.600 | 0.800 |

Alien adamantane and alien exotic armor inherit their corresponding human profiles. Hybrid armor then applies the game's 0.75 `LaserResistance` multiplier exactly once.

These values are model inputs, not claimed measurements for fictional materials. They are exposed globally through `AbsorptivityScale`, minimum absorptivity, and maximum absorptivity settings.

### Hot surfaces and plasma

Laser absorptance is dynamic: roughening, melting, vapor-channel geometry, and repeated internal reflection can raise coupling, while the ablation plume limits that enhancement. The bounded response is:

```text
s = fluence / (fluence + F50)
Ahot = A0 + H * (1 - A0)
plasmaWavelengthFactor = Pmax * sqrt(clamp(wavelength_nm / 1080, 0, 1))
Ainfinity = max(A0, Ahot * (1 - plasmaWavelengthFactor))
Aeffective = A0 + (Ainfinity - A0) * s
```

Defaults:

```text
F50 = 0.10 MJ/m2
H = 0.75
Pmax = 0.30
```

The final value is scaled and clamped to `[0.02, 0.995]` by default. `Ainfinity` is never lower than `A0`, so greater fluence cannot make coupling fall. Plasma shielding limits hot-surface enhancement rather than causing close-range damage to reverse direction.

The spectral branches are deliberately discrete because the template set contains a large gap: wavelengths at or below 1 nm use the hard-X branch; values above 1 and at or below 20 nm use the EUV/soft-X branch; values above 20 and through 270 nm use the UV material anchor; and log interpolation begins from 270 nm toward the visible and IR anchors. The model does not claim a continuous measured spectrum through the 20-270 nm gap.

The weapon-level calculation uses steel as a reference profile so tooltips, automated targeting estimates, strategic damage paths, and point defense have a bounded wavelength response without knowing a target material. Tactical ship and hab damage recover incident energy from that reference result and recompute the struck material's coupling, preventing absorption from being applied twice or evaluated at a mismatched fluence.

## Local armor penetration

The game's armor construction provides an unusually useful physical normalization:

```text
one armor point = 20 MJ vaporization energy
reference patch area = 0.005 m2
```

Density and heat of vaporization determine the mass and thickness of an armor point. They must not also multiply its resistance, because that would count the same material property twice.

For an incidence-adjusted armor value `Npath`:

```text
effectiveArmorPoints = Npath * spotArea / 0.005
coupledDamagePoints = Eincident * Aeffective / 20
hullDamagePoints = max(coupledDamagePoints - effectiveArmorPoints, 0)
```

This is the energy required to vaporize the local armor column under the spot. A smaller spot challenges a smaller column. At zero range, the armor-column term approaches zero, but hull damage remains bounded by the finite coupled pulse energy.

The game's incidence-angle adjustment is applied before the local spot-area factor. Armor `LaserResistance` and the target's general damage-reduction effects are then applied once. A hit on a chipped/open region is allowed to bypass the intact local column.

The tooltip's "Armor Effectiveness at Range" value is the same `spotArea / 0.005` factor. It is no longer forced to 100%.

## Persistent armor erosion

A pulse stopped by intact armor still removes material. After the current shot resolves, the energy consumed by the local armor column is converted to removed volume:

```text
Estopped_MJ = min(surfaceEnergy after armor/target modifiers, localArmorEnergy)
Vremoved_m3 = Estopped_MJ / (density * heatOfVaporization)
chipIncrement = Vremoved / armorFacingVolume * ChippingResistance
```

Applying erosion after the shot prevents that same shot from immediately passing through the hole it created. Later hits can encounter the damaged region through the game's armor-chipping system.

## Xasers and grasers

### 10 nm xasers

`10 nm` corresponds to about 124 eV EUV/very soft X-rays. Macroscopic armor absorbs this near the surface, so the default model uses 0.98 coupling and ordinary local-column ablation.

### 0.1 nm grasers

`0.1 nm` corresponds to about 12.4 keV hard X-rays. The game's integer wavelength field converts these two template values to zero, so the DLL reads the raw decimal value from JSON.

Visible-light reflectivity is not used. Each armor template provides `xRayHalfValue_cm`, allowing Beer-Lambert half-value attenuation:

```text
pathThickness_cm = armor.armor_section_thickness_m(pathArmorPoints) * 100
T = 2^(-pathThickness_cm / xRayHalfValue_cm)
Earmor = Ecoupled * (1 - T)
Etransmitted = Ecoupled * T
```

`Earmor` follows the local thermal/ablation path. On ships, `Etransmitted` bypasses the surface armor and enters the game's internal X-ray radiation-damage path. The split conserves the harmful-energy budget; it does not apply both portions as full-strength hits.

The game rolls whether a shot lands on an intact or previously chipped armor region after the initial thickness split. If no intact local column is applied, version 0.2.0 treats the path thickness as zero, reroutes the complete coupled pulse to transmitted radiation, and suppresses the ordinary thermal-hull result. This prevents a precomputed thick-plate attenuation value from being applied to an armor hole.

`xRayHalfValue_cm` is the only spectral attenuation value in the armor templates. The game's data gives no associated photon energy or measurement conditions, so using it at 12.4 keV is explicitly a game-data proxy rather than a claim that every value is a measured half-value layer at that energy.

Hab modules do not expose the ship internal-radiation system. For them, transmitted graser energy uses the game's hab irradiation proxy: the penetrating portion is multiplied by `clamp(0.0625 * irradiatedMultiplier, 0, 1)` and can force a random weapon into cooldown. Tactical ship combat is therefore the complete graser path; hab results deliberately use a reduced proxy.

## Worked 350 MJ green-phaser example

For the 720 cm, 540 nm Green Phaser Cannon:

```text
physical 1 m-spot range = 9468.397 km
stored targeting range = 9468 km
steel effective absorptivity at weapon fluence = about 0.6795
coupled energy = about 237.8 MJ
raw coupled damage = about 11.89 points
```

Against 20 points of steel armor at normal incidence:

| Range | Spot-area armor factor | Effective local armor | Hull damage | Armor result |
|---:|---:|---:|---:|---|
| 9,468 km | 157.080 | 3,141.6 | 0.00 | Erosion only |
| 4,500 km | 35.481 | 709.6 | 0.00 | Erosion only |
| 600 km | 0.631 | 12.62 | 0.00 | Erosion only |
| 400 km | 0.280 | 5.61 | 6.29 | Penetration plus erosion |
| 200 km | 0.070 | 1.40 | 10.49 | Strong penetration |
| Point blank limit | 0 | 0 | 11.89 maximum | Finite pulse cap |

The exact tactical result still includes the game's normal 80-120% shot randomization, incidence angle, officer/faction modifiers, chipped-armor chance, target damage reductions, and the struck armor profile. The finite cap is evaluated against that randomized per-shot incident pulse before target-specific modifiers.

## Evidence and limitations

- [NIST dynamic absorptance research](https://www.nist.gov/programs-projects/measuring-dynamic-light-absorption-during-laser-welding-and-laser-powder-bed) documents why absorptance changes with material state and process geometry.
- [Experimental green-laser stainless-steel work](https://www.nature.com/articles/s41598-024-54305-4) reports approximately 37% absorptance near 1070 nm and 45% near 535 nm for the studied stainless steels, supporting the steel anchor trend.
- [Laser-ablation plasma measurements](https://link.springer.com/article/10.1007/s00339-021-04648-w) show that transient plume absorption and shielding are real but difficult to predict without pulse-resolved plasma data.
- [LBNL CXRO X-ray interaction resources](https://henke.lbl.gov/optical_constants/) provide the physical attenuation framework used for the hard-X-ray branch.

The game does not specify pulse duration, surface finish, coating condition, thermal conductivity, heat capacity, or optical constants. The model is therefore physically structured and energy-conserving, but it is not a pulse-resolved hydrodynamic simulation.
