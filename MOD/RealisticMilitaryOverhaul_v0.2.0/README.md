# Realistic Military Overhaul 0.2.0

Realistic Military Overhaul provides configurable national economy scaling and a finite-energy, fluence-based space-laser and armor model.

## Installation

1. Close Terra Invicta.
2. Remove any other Realistic Military Overhaul installation from `Mods/Enabled`.
3. Copy this entire folder into the `Mods/Enabled` directory used by Unity Mod Manager.
4. Keep `ModInfo.json`, `Settings.xml`, and `RealisticMilitaryOverhaul.dll` together in that folder.
5. Back up `TerraInvicta_Data/StreamingAssets/Templates/TILaserWeaponTemplate.json`.
6. Copy `Manual JSON/TILaserWeaponTemplate.json` over that game template.
7. Start Terra Invicta, press `Ctrl+F10`, select **Realistic Military Overhaul**, and confirm that version 0.2.0 is active.

Game updates can replace the manually installed JSON. Reapply it only after confirming that the template schema has not changed.

## Unity Mod Manager settings

Open Unity Mod Manager with `Ctrl+F10`, expand **Realistic Military Overhaul**, and edit the options shown there. Every value stored in `Settings.xml` is available in the menu.

Press UMM's Save button or close the mod's options panel to normalize, save, and apply the values. Economy and laser-material settings are read during gameplay. Optics and targeting-range changes are recalculated when saved, but an active battle may retain cached fire-mode ranges; start the next battle or reload the game for those changes to take full effect.

## Economy behavior

The national economy score uses:

```text
raw = max((GDP_billions ^ IPPowerMultiplier) / BillionsPerIP, 1)
microstateBonus = 1 + 0.5 / (1 + ((raw - 1) / 3)^2)
economyScore = raw * microstateBonus
```

`BillionsPerIP` defaults to `100`. The one-IP floor and microstate bonus produce 1.5 economy score at the floor. Adviser, occupation, unrest, army, and navy modifiers apply afterward.

`EnableExtendedEconomyPriorities` controls the additional Economy, Welfare, Military, Spoils, emissions, infrastructure, population-scaling, and region-transfer inequality changes.

## Laser range

- `mirrorRadius_cm` is a radius. A weapon named "60 cm" currently uses a 60 cm radius and a 120 cm aperture diameter.
- Range uses wavelength, aperture diameter, beam quality, and pointing jitter.
- `LaserJitterMultiplier=1` uses each template's stated jitter. `0` selects an ideal diffraction-only limit; it is useful for experiments but is not the realistic default.
- The targeting limit is the distance where the calculated spot reaches 1 metre in diameter by default.
- Generated and runtime ranges are floored to whole kilometres, so rounding never extends a weapon beyond the selected spot limit.
- `MaximumOperationalRange_km=0` leaves the optical range uncapped. A positive value adds an upper operational cap.
- With stated jitter, the 768/1024 cm grasers reach about 38,462/50,000 km. A multiplier of `0.002` gives roughly 18.3/23.9 million km; `0` gives ideal diffraction-only limits of roughly 60.0/79.9 million km. Use an operational cap when experimenting with such ranges.
- The DLL reads the two graser entries as raw `0.1 nm` values. The game's integer wavelength field, its stock UI, and unpatched code still see `0 nm`.

## Laser damage

- A registered in-range hit is treated as the complete emitted pulse striking the selected location. The game's coarse target-area estimate no longer discards energy after a hit has already been registered.
- Wavelength and armor type determine absorptivity. The model distinguishes steel, titanium, carbides, composites, foamed metal, nanotube, adamantane, exotic, hybrid, and alien armor.
- Hot, roughened, and vapor-channel surfaces increase coupling, while a bounded wavelength-sensitive plasma term limits that enhancement.
- The game defines one armor point as 20 MJ of vaporization energy over 0.005 square metres. The mod uses that definition to calculate the local armor column under the laser spot.
- Energy stopped by intact armor removes persistent armor volume. A nonpenetrating hit can therefore weaken armor instead of disappearing without effect.
- Maximum damage is automatically finite: before target-specific modifiers, no hit can couple more useful energy than the game's randomized per-shot incident pulse after absorption losses.
- `10 nm` xasers use near-surface EUV/soft-X-ray coupling.
- `0.1 nm` grasers use each armor material's X-ray half-value thickness. Energy absorbed in armor becomes local heating/ablation; transmitted energy is routed into internal radiation damage on ships.

See `Documentation/PHYSICS.md` for the equations, material table, assumptions, and a worked 350 MJ green-phaser example.

## Known limitations

- Armor templates do not contain measured complex refractive indices, surface finish, coating state, incidence-dependent reflectivity, pulse duration, heat capacity, or conductivity. Real-material absorptivity anchors are engineering priors; fictional-material values are explicitly approximations.
- A registered hit is assumed to place the complete pulse on the struck location. Tracking error, target rotation, aim-point wander, and partial beam overlap are outside this damage model.
- The `xRayHalfValue_cm` armor value is a scalar provided by the game's data and does not state a photon energy. Version 0.2.0 uses it as the best available attenuation proxy for 12.4 keV grasers, not as a claimed laboratory measurement at that energy.
- Tactical ship combat receives material-specific coupling, graser attenuation, and internal-radiation routing. Tactical hab combat uses material coupling and local armor plus the game's reduced irradiated-damage proxy. Tooltips, automated targeting, point defense, and strategic paths use the reference wavelength profile when no struck armor object is available.
- Active combat fire modes cache some ranges. Save optics settings before starting a battle.
- Revalidate Harmony targets and the manual JSON after a Terra Invicta update.
