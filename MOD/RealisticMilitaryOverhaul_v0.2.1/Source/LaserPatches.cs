using System;
using HarmonyLib;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Ship;

namespace RealisticMilitaryOverhaul
{
    [HarmonyPatch(typeof(TemplateManager), "Initialize")]
    internal static class TemplateManagerInitializePatch
    {
        private static void Postfix()
        {
            LaserPhysics.TryApplyTemplateRanges(true);
        }
    }

    [HarmonyPatch(typeof(TemplateManager), "ClearAllTemplates")]
    internal static class TemplateManagerClearPatch
    {
        private static void Postfix()
        {
            LaserPhysics.ForgetTemplateRanges();
        }
    }

    [HarmonyPatch(typeof(TILaserWeaponTemplate), "SpotAreaPrecise_m2")]
    internal static class LaserSpotAreaPatch
    {
        private static bool Prefix(TILaserWeaponTemplate __instance, float range_km, ref float __result)
        {
            if (!Main.Config.EnableLaserOverhaul)
                return true;
            double area = LaserPhysics.SpotArea_m2(__instance, range_km);
            if (double.IsNaN(area) || double.IsInfinity(area))
                return true;
            __result = area >= float.MaxValue ? float.MaxValue : (float)area;
            return false;
        }
    }

    [HarmonyPatch(typeof(TILaserWeaponTemplate), "DamageAtRange_MJ")]
    internal static class LaserDamageAtRangePatch
    {
        private static void Prefix(
            TILaserWeaponTemplate __instance,
            ref float targetCrossSectionalArea_m2)
        {
            if (!Main.Config.EnableLaserOverhaul)
                return;
            double angularDiameter;
            if (!LaserPhysics.TryGetOptics(__instance, out angularDiameter))
                return;
            targetCrossSectionalArea_m2 = float.MaxValue;
        }

        private static void Postfix(
            TILaserWeaponTemplate __instance,
            float range_km,
            ref float __result)
        {
            if (!Main.Config.EnableLaserOverhaul || __result <= 0f)
                return;

            double coupling = LaserPhysics.ReferenceEnergyCoupling(
                __instance,
                range_km,
                __result);
            __result *= (float)coupling;
        }
    }

    [HarmonyPatch(typeof(TILaserWeaponTemplate), "ArmorEffectivenessAtRange")]
    internal static class LaserArmorEffectivenessPatch
    {
        private static bool Prefix(
            TILaserWeaponTemplate __instance,
            float range_km,
            ref float __result)
        {
            if (!Main.Config.EnableLaserOverhaul)
                return true;
            double angularDiameter;
            if (!LaserPhysics.TryGetOptics(__instance, out angularDiameter))
                return true;

            double spotArea_m2 = LaserPhysics.SpotArea_m2(__instance, range_km);
            if (double.IsNaN(spotArea_m2) || double.IsInfinity(spotArea_m2))
                return true;
            double value = spotArea_m2 / Main.Config.ArmorReferenceArea_m2;
            __result = value >= float.MaxValue ? float.MaxValue : (float)Math.Max(0.0, value);
            return false;
        }
    }

    [HarmonyPatch(typeof(TILaserWeaponTemplate), "BaseDamageAtRange_MJ")]
    internal static class LaserBaseDamageAtRangePatch
    {
        private static void Postfix(TILaserWeaponTemplate __instance, float range_km, ref float __result)
        {
            if (!Main.Config.EnableLaserOverhaul || __result <= 0f)
                return;

            double coupling = LaserPhysics.ReferenceEnergyCoupling(
                __instance,
                range_km,
                __result);
            __result *= (float)coupling;
        }
    }

    [HarmonyPatch(typeof(TILaserWeaponTemplate), "ModifyArmorValueForLaserShot")]
    internal static class LaserArmorPenetrationPatch
    {
        private static bool Prefix(
            TILaserWeaponTemplate __instance,
            float range_km,
            float baseArmorValue,
            float armorEffectiveness,
            ref float __result)
        {
            if (!Main.Config.EnableLaserOverhaul)
                return true;

            float effectiveArmor = LaserPhysics.EffectiveArmorPoints(
                __instance,
                range_km,
                baseArmorValue,
                armorEffectiveness);
            if (float.IsNaN(effectiveArmor) || float.IsInfinity(effectiveArmor))
                return true;

            __result = effectiveArmor;
            LaserPhysics.RecordEffectiveArmor(effectiveArmor);
            return false;
        }
    }

    [HarmonyPatch(typeof(TILaserWeaponTemplate), "chipping")]
    internal static class LaserChippingPatch
    {
        private static bool Prefix(TILaserWeaponTemplate __instance, ref float __result)
        {
            if (!Main.Config.EnableLaserOverhaul)
                return true;
            double angularDiameter;
            if (!LaserPhysics.TryGetOptics(__instance, out angularDiameter))
                return true;

            // Armor erosion is applied after the target's intact armor resolves the
            // shot, using removed physical volume. Pre-splitting pulse energy into a
            // separate chipping pool would count the same joules twice.
            __result = 0f;
            return false;
        }
    }

    [HarmonyPatch(typeof(TILaserWeaponTemplate), "EstimatedDamageAtRange_MJ")]
    internal static class LaserEstimatedDamagePatch
    {
        private static readonly int[] ExpectedArmorPoints =
            { 3, 5, 7, 10, 15, 25, 35, 45, 65, 100 };
        private static readonly int[] ExpectedArmorWeights =
            { 2, 3, 4, 12, 8, 8, 12, 8, 4, 2 };

        private static bool Prefix(
            TILaserWeaponTemplate __instance,
            float range_km,
            float targetCrossSection_m,
            CombatWeaponCarrierState attackingShip,
            ref float __result)
        {
            if (!Main.Config.EnableLaserOverhaul)
                return true;
            double angularDiameter;
            if (!LaserPhysics.TryGetOptics(__instance, out angularDiameter))
                return true;

            float coupledPulse_MJ = __instance.DamageAtRange_MJ(
                range_km,
                float.MaxValue,
                attackingShip,
                0f,
                0f,
                false);
            float armorEffectiveness = __instance.ArmorEffectivenessAtRange(range_km);
            double weightedDamage_MJ = 0.0;
            double weightedStoppedArmorEnergy_MJ = 0.0;
            double totalWeight = 0.0;
            for (int i = 0; i < ExpectedArmorPoints.Length; i++)
            {
                float localArmorPoints = __instance.ModifyArmorValueForLaserShot(
                    range_km,
                    ExpectedArmorPoints[i],
                    armorEffectiveness);
                double localArmorEnergy_MJ = 20.0 * Math.Max(0.0, localArmorPoints);
                double postArmor_MJ = Math.Max(
                    0.0,
                    coupledPulse_MJ - localArmorEnergy_MJ);
                weightedDamage_MJ += postArmor_MJ * ExpectedArmorWeights[i];
                weightedStoppedArmorEnergy_MJ += Math.Min(
                    coupledPulse_MJ,
                    localArmorEnergy_MJ) * ExpectedArmorWeights[i];
                totalWeight += ExpectedArmorWeights[i];
            }

            if (totalWeight > 0.0)
            {
                double estimate_MJ = weightedDamage_MJ / totalWeight;
                double stoppedArmorEnergy_MJ = weightedStoppedArmorEnergy_MJ / totalWeight;
                if (Main.Config.ArmorErosionScale > 0.0)
                    estimate_MJ = Math.Max(
                        estimate_MJ,
                        Math.Min(20.0, stoppedArmorEnergy_MJ));
                __result = (float)estimate_MJ;
            }
            else
            {
                __result = coupledPulse_MJ;
            }
            return false;
        }
    }

    [HarmonyPatch(typeof(TILaserWeaponTemplate), "RangeToDoDamage_km")]
    internal static class LaserRangeToDamagePatch
    {
        private static bool Prefix(
            TILaserWeaponTemplate __instance,
            float desiredDamage_Points,
            TISpaceShipState ship,
            ref float __result)
        {
            if (!Main.Config.EnableLaserOverhaul)
                return true;
            double angularDiameter;
            if (!LaserPhysics.TryGetOptics(__instance, out angularDiameter))
                return true;

            float maximumRange = __instance.targetingRange_km;
            if (desiredDamage_Points <= 0f)
            {
                __result = maximumRange;
                return false;
            }

            float closeDamage = __instance.DamageAtRange_MJ(
                0f,
                float.MaxValue,
                ship,
                0f,
                0f,
                false) / 20f;
            if (closeDamage < desiredDamage_Points)
            {
                __result = 0f;
                return false;
            }

            float farDamage = __instance.DamageAtRange_MJ(
                maximumRange,
                float.MaxValue,
                ship,
                0f,
                0f,
                false) / 20f;
            if (farDamage >= desiredDamage_Points)
            {
                __result = maximumRange;
                return false;
            }

            float low = 0f;
            float high = maximumRange;
            for (int i = 0; i < 36; i++)
            {
                float middle = (low + high) * 0.5f;
                float damage = __instance.DamageAtRange_MJ(
                    middle,
                    float.MaxValue,
                    ship,
                    0f,
                    0f,
                    false) / 20f;
                if (damage >= desiredDamage_Points)
                    low = middle;
                else
                    high = middle;
            }

            __result = low;
            return false;
        }
    }

    [HarmonyPatch(typeof(TILaserWeaponTemplate), "EffectiveRangeAgainstProjectiles_km")]
    internal static class LaserProjectileRangePatch
    {
        private static bool Prefix(TILaserWeaponTemplate __instance, ref float __result)
        {
            if (!Main.Config.EnableLaserOverhaul)
                return true;
            double angularDiameter;
            if (!LaserPhysics.TryGetOptics(__instance, out angularDiameter))
                return true;
            __result = __instance.attackMode
                ? __instance.targetingRange_km / 3f
                : __instance.targetingRange_km;
            return false;
        }
    }

    [HarmonyPatch(typeof(DefenseFireMode), "GetExpectedDamage")]
    internal static class LaserDefenseExpectedDamagePatch
    {
        private static bool Prefix(
            DefenseFireMode __instance,
            float distance_km,
            IDamageable target,
            ref float __result)
        {
            if (!Main.Config.EnableLaserOverhaul)
                return true;

            Weapon weapon = __instance.weapon as Weapon;
            if (weapon == null || weapon.weaponTemplate == null ||
                !weapon.weaponTemplate.isLaserWeapon)
                return true;
            double angularDiameter;
            if (weapon.weaponTemplate.ref_laserWeapon == null ||
                !LaserPhysics.TryGetOptics(
                    weapon.weaponTemplate.ref_laserWeapon,
                    out angularDiameter))
                return true;

            __result = weapon.weaponTemplate.DamageAtRange_points(
                distance_km,
                float.MaxValue,
                weapon.combatant.WeaponCarrierState,
                0f,
                0f,
                false).directDamage_Points;
            return false;
        }
    }
}
