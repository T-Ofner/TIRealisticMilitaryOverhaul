using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using PavonisInteractive.TerraInvicta.Ship;
using PavonisInteractive.TerraInvicta.SpaceCombat;

namespace RealisticMilitaryOverhaul
{
    [HarmonyPatch(typeof(TIShipArmorTemplate), "GetSpecialtyModifiers")]
    internal static class ArmorMaterialLaserCouplingPatch
    {
        private static void Postfix(
            TIShipArmorTemplate __instance,
            ArmorSpecialty specialty,
            ref float __result)
        {
            if (!Main.Config.EnableLaserOverhaul || specialty != ArmorSpecialty.LaserResistance)
                return;

            // Vanilla already represents each armor point as 20 MJ, so use a damped
            // square-root proxy instead of applying volumetric ablation energy linearly.
            __result *= LaserPhysics.ArmorMaterialMultiplier(__instance);
        }
    }

    [HarmonyPatch]
    internal static class HabLaserArmorMaterialPatch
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

        private static void Prefix(
            DamageSource source,
            TIShipArmorTemplate armorTemplate,
            ref float armor,
            out float __state)
        {
            __state = armor;
            if (!Main.Config.EnableLaserOverhaul || source == null ||
                source.damage.weapon == null || !source.damage.weapon.isLaserWeapon ||
                armorTemplate == null)
                return;

            // Hab damage omits the ship path's LaserResistance call. Express the same
            // material coupling through temporary effective armor, then restore the
            // caller's persistent armor value in the postfix.
            float multiplier = armorTemplate.GetSpecialtyModifiers(ArmorSpecialty.LaserResistance);
            if (multiplier > 0f)
                armor /= multiplier;
        }

        private static void Postfix(ref float armor, float __state)
        {
            armor = __state;
        }
    }
}
