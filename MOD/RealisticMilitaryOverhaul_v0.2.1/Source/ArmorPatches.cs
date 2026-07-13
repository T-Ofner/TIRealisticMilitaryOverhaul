using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Ship;
using PavonisInteractive.TerraInvicta.SpaceCombat;

namespace RealisticMilitaryOverhaul
{
    [HarmonyPatch(typeof(TISpaceShipState), "AbsorbAndApplyArmorDamage")]
    internal static class ShipLaserArmorInteractionPatch
    {
        private static readonly FieldInfo RadiatorsExtendedField = AccessTools.Field(
            typeof(TISpaceShipState),
            "<radiatorsExtended>k__BackingField");
        private static readonly FieldInfo RadiatorsExtendingField = AccessTools.Field(
            typeof(TISpaceShipState),
            "<radiatorsExtending>k__BackingField");
        private static readonly FieldInfo RadiatorsRetractingField = AccessTools.Field(
            typeof(TISpaceShipState),
            "<radiatorsRetracting>k__BackingField");

        private sealed class HitState
        {
            internal bool Active;
            internal bool ContextRestored;
            internal bool ContextPushed;
            internal bool RadiatorStateSuppressed;
            internal bool RadiatorsExtended;
            internal bool RadiatorsExtending;
            internal bool RadiatorsRetracting;
            internal LaserPhysics.ArmorHitContext PreviousContext;
            internal LaserPhysics.ArmorHitContext CurrentContext;
            internal TISpaceShipState Ship;
            internal TISpaceShipState.ArmorData ArmorData;
            internal TIShipArmorTemplate ArmorTemplate;
            internal ArmorFacing Facing;
            internal TILaserWeaponTemplate Laser;
            internal float Range_km;
            internal float Angle;
            internal float SurfaceCoupledPoints;
            internal float LaserResistance = 1f;
            internal float TransmittedXRayPoints;
            internal TIFactionState AttackingFaction;
        }

        private static bool Prefix(
            TISpaceShipState __instance,
            TIShipWeaponTemplate attackingWeapon,
            ArmorFacing facing,
            float range_km,
            ref float damageAmount,
            ref float chippingAmount,
            float angle,
            TIFactionState attackingFaction,
            ref float internalDamageAssessedHere,
            ref float appliedRadiationDamage,
            ref float __result,
            out HitState __state)
        {
            __state = new HitState();
            if (!Main.Config.EnableLaserOverhaul || attackingWeapon == null ||
                !attackingWeapon.isLaserWeapon || attackingWeapon.ref_laserWeapon == null)
                return true;

            TILaserWeaponTemplate laser = attackingWeapon.ref_laserWeapon;
            double angularDiameter;
            if (!LaserPhysics.TryGetOptics(laser, out angularDiameter))
                return true;
            float referenceCoupledPoints = Math.Max(0f, damageAmount + chippingAmount);

            __state.Active = true;
            __state.Ship = __instance;
            __state.Facing = facing;
            __state.Laser = laser;
            __state.Range_km = range_km;
            __state.Angle = angle;
            __state.AttackingFaction = attackingFaction;

            float radiatorDamageApplied;
            if (TryResolveRadiatorHit(
                    __instance,
                    attackingWeapon,
                    referenceCoupledPoints,
                    __state,
                    out radiatorDamageApplied))
            {
                damageAmount = 0f;
                chippingAmount = 0f;
                internalDamageAssessedHere = radiatorDamageApplied;
                appliedRadiationDamage = 0f;
                // ApplyDamage's caller interprets this method's return as energy that
                // continues into the hull. A radiator hit is a separate exposed-part
                // impact: energy beyond the radiator's remaining HP passes through the
                // panel into space instead of being counted a second time internally.
                __result = 0f;
                return false;
            }

            TIShipArmorTemplate armorTemplate = TISpaceShipState.ArmorData.GetArmorTemplate(
                __instance,
                facing);
            TISpaceShipState.ArmorData armorData = null;
            if (__instance.armor != null)
                __instance.armor.TryGetValue(facing, out armorData);

            double coupledPointsCorrected = LaserPhysics.CorrectReferenceCoupledDamagePoints(
                laser,
                armorTemplate,
                range_km,
                referenceCoupledPoints);
            float coupledPoints = (float)Math.Max(0.0, coupledPointsCorrected);
            float laserResistance = armorTemplate == null
                ? 1f
                : armorTemplate.GetSpecialtyModifiers(ArmorSpecialty.LaserResistance);
            if (laserResistance < 0f || float.IsNaN(laserResistance) || float.IsInfinity(laserResistance))
                laserResistance = 1f;

            float transmittedXRayPoints = 0f;
            if (LaserPhysics.IsHardXRay(laser) && armorTemplate != null && armorData != null)
            {
                double pathArmorPoints = IncidenceAdjustedArmorPoints(
                    armorData.armorValue,
                    facing,
                    angle);
                double transmission = LaserPhysics.HardXRayTransmission(
                    armorTemplate,
                    pathArmorPoints);
                transmittedXRayPoints = coupledPoints * (float)transmission;
                coupledPoints -= transmittedXRayPoints;
            }

            damageAmount = coupledPoints;
            chippingAmount = 0f;

            __state.ArmorData = armorData;
            __state.ArmorTemplate = armorTemplate;
            __state.SurfaceCoupledPoints = coupledPoints;
            __state.LaserResistance = laserResistance;
            __state.TransmittedXRayPoints = transmittedXRayPoints;
            __state.PreviousContext = LaserPhysics.PushArmorHit(armorTemplate);
            __state.CurrentContext = LaserPhysics.CurrentArmorHit;
            __state.ContextPushed = true;
            return true;
        }

        private static void Postfix(
            ref float __result,
            ref float internalDamageAssessedHere,
            ref float appliedRadiationDamage,
            HitState __state)
        {
            if (__state == null || !__state.Active)
                return;

            try
            {
                RerouteHardXRayThroughArmorGap(__state, ref __result);
                ApplyArmorErosion(__state);
                ApplyTransmittedXRayDamage(
                    __state,
                    ref internalDamageAssessedHere,
                    ref appliedRadiationDamage);
            }
            finally
            {
                RestoreContext(__state);
            }
        }

        private static void RerouteHardXRayThroughArmorGap(
            HitState state,
            ref float hullDamageResult)
        {
            if (state == null || !LaserPhysics.IsHardXRay(state.Laser) ||
                state.CurrentContext == null || state.CurrentContext.ArmorWasApplied)
                return;

            // The prefix cannot know whether vanilla's chipped-area roll will put
            // this shot through an existing hole. If no intact armor column was
            // applied, its path thickness is zero: all coupled hard-X energy belongs
            // in the transmitted-radiation channel, not the thermal hull channel.
            state.TransmittedXRayPoints += state.SurfaceCoupledPoints;
            state.SurfaceCoupledPoints = 0f;
            hullDamageResult = 0f;
        }

        private static Exception Finalizer(Exception __exception, HitState __state)
        {
            RestoreContext(__state);
            return __exception;
        }

        private static void ApplyArmorErosion(HitState state)
        {
            if (state.ArmorData == null || state.ArmorTemplate == null ||
                state.CurrentContext == null || !state.CurrentContext.ArmorWasApplied ||
                state.CurrentContext.EffectiveArmorPoints <= 0f ||
                state.SurfaceCoupledPoints <= 0f || Main.Config.ArmorErosionScale <= 0.0)
                return;

            double surfaceAfterTargetReductions = ApplyGeneralDamageReductions(
                state,
                state.SurfaceCoupledPoints * state.LaserResistance);
            double energyStopped_points = Math.Min(
                surfaceAfterTargetReductions,
                state.CurrentContext.EffectiveArmorPoints);
            if (energyStopped_points <= 0.0)
                return;

            double volumetricVaporization_MJm3 =
                state.ArmorTemplate.density_kgm3 *
                state.ArmorTemplate.heatofVaporization_MJkg;
            if (volumetricVaporization_MJm3 <= 0.0 ||
                double.IsNaN(volumetricVaporization_MJm3) ||
                double.IsInfinity(volumetricVaporization_MJm3))
                return;

            double removedVolume_m3 =
                energyStopped_points * 20.0 / volumetricVaporization_MJm3;
            double facingVolume_m3 = TISpaceShipState.ArmorData.GetArmorFacingVolume_m3(
                state.Ship,
                state.Facing);
            if (facingVolume_m3 <= 0.0 || double.IsNaN(facingVolume_m3) ||
                double.IsInfinity(facingVolume_m3))
                return;

            double chippingResistance = state.ArmorTemplate.GetSpecialtyModifiers(
                ArmorSpecialty.ChippingResistance);
            double chipIncrement = removedVolume_m3 / facingVolume_m3 *
                chippingResistance * Main.Config.ArmorErosionScale;
            if (chipIncrement > 0.0 && !double.IsNaN(chipIncrement) &&
                !double.IsInfinity(chipIncrement))
            {
                state.ArmorData.ChipArmor((float)Math.Min(chipIncrement, 1.0));
            }
        }

        private static void ApplyTransmittedXRayDamage(
            HitState state,
            ref float internalDamageAssessedHere,
            ref float appliedRadiationDamage)
        {
            if (state.TransmittedXRayPoints <= 0f || state.Ship == null)
                return;

            float xRayDamage = state.TransmittedXRayPoints;
            xRayDamage = (float)ApplyGeneralDamageReductions(state, xRayDamage);
            xRayDamage += state.Ship.SumOfficerEffectsModifiers(
                OfficerEffectType.RadiationDamageReduction,
                xRayDamage);
            xRayDamage = Math.Max(0f, xRayDamage);
            if (xRayDamage <= 0f)
                return;

            double spotArea_m2 = LaserPhysics.SpotArea_m2(state.Laser, state.Range_km);
            float targetArea_m2 = state.Ship.GetCrossSectionalArea_m2(state.Angle);
            float diffusion = targetArea_m2 > 0f && !double.IsNaN(spotArea_m2)
                ? (float)Math.Min(1.0, Math.Max(0.0, spotArea_m2 / targetArea_m2))
                : 1f;

            float applied = state.Ship.ApplyInternalRadiationDamage(
                xRayDamage,
                0f,
                state.Facing,
                state.Facing,
                state.Angle,
                diffusion);
            appliedRadiationDamage += applied;
            internalDamageAssessedHere += applied;
        }

        private static double ApplyGeneralDamageReductions(HitState state, double points)
        {
            if (state == null || state.Ship == null || points <= 0.0)
                return Math.Max(0.0, points);

            float adjusted = (float)Math.Min(points, float.MaxValue);
            adjusted += TIEffectsState.SumEffectsModifiers(
                Context.DamageReductionAgainstAllShips,
                state.Ship.faction,
                adjusted,
                null);
            if (state.AttackingFaction != null && state.AttackingFaction.IsAlienFaction)
            {
                adjusted += TIEffectsState.SumEffectsModifiers(
                    Context.DamageReductionAgainstAlienShips,
                    state.Ship.faction,
                    adjusted,
                    null);
            }
            return Math.Max(0.0, adjusted);
        }

        private static bool TryResolveRadiatorHit(
            TISpaceShipState ship,
            TIShipWeaponTemplate weapon,
            float coupledPoints,
            HitState state,
            out float damageApplied)
        {
            damageApplied = 0f;
            if (ship == null || weapon == null || ship.template == null ||
                ship.template.radiatorTemplate == null)
                return false;

            bool radiatorMovingOrExtended =
                ship.radiatorsExtended || ship.radiatorsExtending || ship.radiatorsRetracting;
            bool bombarding = ship.fleet != null && ship.fleet.bombarding;
            ModuleDataEntry radiator = ship.GetPartToDamage(ShipSystem.Radiators, false);
            bool eligible = radiatorMovingOrExtended &&
                (!bombarding || !ship.canEverRetractRadiators) &&
                !ship.PartDestroyed(radiator);
            if (!eligible)
                return false;

            float motionFactor = ship.radiatorsExtending || ship.radiatorsRetracting
                ? 0.5f
                : 1f;
            bool hit = TIUtilities.RandomFloatValue() * 100f <
                ship.template.radiatorTemplate.vulnerability * motionFactor;
            if (hit)
            {
                // The return is unspent beam energy after the radiator reaches zero
                // HP. It continues through the thin exposed panel into space.
                ship.ApplyDamageToPart(radiator, coupledPoints, out damageApplied);
                ship.spaceCombatValueDataDirty = true;
                return true;
            }

            SuppressRadiatorBranch(ship, state);
            return false;
        }

        private static void SuppressRadiatorBranch(TISpaceShipState ship, HitState state)
        {
            if (RadiatorsExtendedField == null || RadiatorsExtendingField == null ||
                RadiatorsRetractingField == null)
                return;

            state.RadiatorsExtended = ship.radiatorsExtended;
            state.RadiatorsExtending = ship.radiatorsExtending;
            state.RadiatorsRetracting = ship.radiatorsRetracting;
            RadiatorsExtendedField.SetValue(ship, false);
            RadiatorsExtendingField.SetValue(ship, false);
            RadiatorsRetractingField.SetValue(ship, false);
            state.RadiatorStateSuppressed = true;
        }

        private static double IncidenceAdjustedArmorPoints(
            float armorPoints,
            ArmorFacing facing,
            float angle)
        {
            double adjusted = Math.Max(0.0, armorPoints);
            if (TIGlobalValuesState.Customizations.cinematicCombatRealismScale)
                return adjusted;

            double degreesFromNormal;
            if (facing == ArmorFacing.Right)
                degreesFromNormal = Math.Abs(90.0 - angle);
            else if (facing == ArmorFacing.Left)
                degreesFromNormal = Math.Abs(-90.0 - angle);
            else
                return adjusted;

            double cosine = Math.Cos(Math.PI / 180.0 * degreesFromNormal);
            return cosine > 0.000001 ? adjusted / cosine : adjusted * 1000000.0;
        }

        private static void RestoreContext(HitState state)
        {
            if (state == null || !state.Active || state.ContextRestored)
                return;
            if (state.ContextPushed)
                LaserPhysics.RestoreArmorHit(state.PreviousContext);
            if (state.RadiatorStateSuppressed && state.Ship != null)
            {
                RadiatorsExtendedField.SetValue(state.Ship, state.RadiatorsExtended);
                RadiatorsExtendingField.SetValue(state.Ship, state.RadiatorsExtending);
                RadiatorsRetractingField.SetValue(state.Ship, state.RadiatorsRetracting);
            }
            state.ContextRestored = true;
        }
    }

    [HarmonyPatch]
    internal static class HabLaserArmorInteractionPatch
    {
        private static MethodBase TargetMethod()
        {
            return AccessTools.Method(
                typeof(CombatHabModuleController),
                "ApplyDamage",
                new Type[]
                {
                    typeof(TIHabModuleTemplate),
                    typeof(DamageSource),
                    typeof(TIShipArmorTemplate),
                    typeof(float),
                    typeof(float),
                    typeof(float).MakeByRefType(),
                    typeof(float).MakeByRefType(),
                    typeof(float).MakeByRefType(),
                    typeof(IEnumerable<IWeapon>)
                });
        }

        private static bool Prefix(
            DamageSource source,
            TIShipArmorTemplate armorTemplate,
            float baseHitPoints,
            float irradiatedMultiplier,
            ref float armor,
            ref float hitPoints,
            out float absorbedDamage,
            IEnumerable<IWeapon> weapons,
            ref float __result)
        {
            absorbedDamage = 0f;
            if (!Main.Config.EnableLaserOverhaul || source == null ||
                source.damage.weapon == null || !source.damage.weapon.isLaserWeapon ||
                source.damage.weapon.ref_laserWeapon == null)
                return true;

            TILaserWeaponTemplate laser = source.damage.weapon.ref_laserWeapon;
            double angularDiameter;
            if (!LaserPhysics.TryGetOptics(laser, out angularDiameter))
                return true;
            bool armorCoversHit = baseHitPoints <= 0f ||
                TIUtilities.RandomFloatValue() < hitPoints / baseHitPoints;
            bool armorEngaged = armorCoversHit && armorTemplate != null && armor > 0f;
            double correctedCoupledPoints = LaserPhysics.CorrectReferenceCoupledDamagePoints(
                laser,
                armorEngaged ? armorTemplate : null,
                source.damage.range_km,
                Math.Max(0.0, source.damage.amount));
            double laserResistance = !armorEngaged
                ? 1.0
                : armorTemplate.GetSpecialtyModifiers(ArmorSpecialty.LaserResistance);
            if (double.IsNaN(laserResistance) || double.IsInfinity(laserResistance) ||
                laserResistance < 0.0)
                laserResistance = 1.0;

            double transmittedPoints = 0.0;
            double surfacePoints = correctedCoupledPoints;
            if (LaserPhysics.IsHardXRay(laser))
            {
                double transmission = armorEngaged
                    ? LaserPhysics.HardXRayTransmission(armorTemplate, armor)
                    : 1.0;
                transmittedPoints = correctedCoupledPoints * transmission;
                surfacePoints = correctedCoupledPoints - transmittedPoints;
            }
            surfacePoints *= laserResistance;

            float effectiveArmor = armorEngaged
                ? LaserPhysics.EffectiveArmorPoints(
                    laser,
                    source.damage.range_km,
                    armor,
                    -1f)
                : 0f;
            if (float.IsNaN(effectiveArmor) || float.IsInfinity(effectiveArmor))
                return true;

            double residualPoints = Math.Max(0.0, surfacePoints);
            if (armorEngaged && effectiveArmor > 0f)
            {
                absorbedDamage = (float)Math.Min(effectiveArmor, residualPoints);
                residualPoints -= absorbedDamage;
            }

            // Hab modules do not expose the ship internal-radiation system. Mirror
            // the game's particle-radiation proxy: only the irradiated fraction of
            // hard-X energy that penetrates the armor becomes module/system damage.
            double irradiatedFraction = Math.Min(
                1.0,
                Math.Max(0.0, 0.0625 * irradiatedMultiplier));
            double radiationPoints = transmittedPoints * irradiatedFraction;
            if (weapons != null && radiationPoints >= TIUtilities.RandomFloatValue())
            {
                Weapon weapon = weapons.SelectRandomItem<IWeapon>() as Weapon;
                if (weapon != null)
                    weapon.EnterCooldown(false, false, true, 2 + (int)radiationPoints);
            }

            residualPoints += radiationPoints;
            __result = (float)Math.Max(0.0, residualPoints);
            hitPoints -= __result;
            return false;
        }
    }
}
