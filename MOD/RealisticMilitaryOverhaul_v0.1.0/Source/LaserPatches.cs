using HarmonyLib;
using PavonisInteractive.TerraInvicta;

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
            __result = (float)area;
            return false;
        }
    }

    [HarmonyPatch(typeof(TILaserWeaponTemplate), "DamageAtRange_MJ")]
    internal static class LaserDamageAtRangePatch
    {
        private static void Postfix(
            TILaserWeaponTemplate __instance,
            float range_km,
            float targetCrossSectionalArea_m2,
            ref float __result)
        {
            if (!Main.Config.EnableLaserOverhaul)
                return;
            __result *= (float)LaserPhysics.DamageScaleForTarget(
                __instance,
                range_km,
                targetCrossSectionalArea_m2);
        }
    }

    [HarmonyPatch(typeof(TILaserWeaponTemplate), "BaseDamageAtRange_MJ")]
    internal static class LaserBaseDamageAtRangePatch
    {
        private static void Postfix(TILaserWeaponTemplate __instance, float range_km, ref float __result)
        {
            if (!Main.Config.EnableLaserOverhaul)
                return;
            __result *= (float)LaserPhysics.DamageScale(__instance, range_km);
        }
    }

    [HarmonyPatch(typeof(TILaserWeaponTemplate), "ModifyArmorValueForLaserShot")]
    internal static class LaserArmorPenetrationPatch
    {
        private static bool Prefix(
            TILaserWeaponTemplate __instance,
            float baseArmorValue,
            ref float __result)
        {
            if (!Main.Config.EnableLaserOverhaul)
                return true;
            double angularDiameter;
            if (!LaserPhysics.TryGetOptics(__instance, out angularDiameter))
                return true;
            // Range concentration is already represented by bounded deposition damage.
            // Keeping armor linear prevents applying the same inverse-area effect twice.
            __result = baseArmorValue;
            return false;
        }
    }

    [HarmonyPatch(typeof(TILaserWeaponTemplate), "ArmorEffectivenessAtRange")]
    internal static class LaserArmorEffectivenessPatch
    {
        private static bool Prefix(TILaserWeaponTemplate __instance, ref float __result)
        {
            if (!Main.Config.EnableLaserOverhaul)
                return true;
            double angularDiameter;
            if (!LaserPhysics.TryGetOptics(__instance, out angularDiameter))
                return true;
            __result = 1f;
            return false;
        }
    }

    [HarmonyPatch(typeof(TILaserWeaponTemplate), "chipping")]
    internal static class LaserChippingPatch
    {
        private static bool Prefix(TILaserWeaponTemplate __instance, float range_km, ref float __result)
        {
            if (!Main.Config.EnableLaserOverhaul)
                return true;
            float fraction = LaserPhysics.ChippingFraction(__instance, range_km);
            if (float.IsNaN(fraction))
                return true;
            __result = fraction;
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

            const float referenceDamageArea_m2 = 0.005f;
            float closeDamage = __instance.DamageAtRange_MJ(
                0f,
                referenceDamageArea_m2,
                ship,
                0f,
                0f,
                true) / 20f;
            if (closeDamage < desiredDamage_Points)
            {
                __result = 0f;
                return false;
            }

            float farDamage = __instance.DamageAtRange_MJ(
                maximumRange,
                referenceDamageArea_m2,
                ship,
                0f,
                0f,
                true) / 20f;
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
                    referenceDamageArea_m2,
                    ship,
                    0f,
                    0f,
                    true) / 20f;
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
}
