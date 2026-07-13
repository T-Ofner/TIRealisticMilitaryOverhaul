using System;
using System.Reflection;
using HarmonyLib;
using PavonisInteractive.TerraInvicta;

namespace RealisticMilitaryOverhaul
{
    internal static class EconomyModel
    {
        internal static float EconomyScore(double gdp)
        {
            double gdpBillions = Math.Max(0.0, gdp / 1000000000.0);
            double raw = Math.Pow(gdpBillions, Main.Config.IPPowerMultiplier) /
                         Main.Config.BillionsPerIP;
            raw = Math.Max(raw, 1.0);

            double distanceFromFloor = (raw - 1.0) / 3.0;
            double smallNationBonus = 1.0 + 0.5 /
                (1.0 + distanceFromFloor * distanceFromFloor);
            return (float)(raw * smallNationBonus);
        }

        internal static bool ExtendedEnabled
        {
            get
            {
                return Main.Config.EnableEconomyOverhaul &&
                       Main.Config.EnableExtendedEconomyPriorities;
            }
        }
    }

    [HarmonyPatch(typeof(TINationState), "ModifyGDP")]
    internal static class EconomyScorePatch
    {
        private static readonly FieldInfo EconomyScoreField =
            AccessTools.Field(typeof(TINationState), "<economyScore>k__BackingField");

        private static void Postfix(TINationState __instance)
        {
            if (!Main.Config.EnableEconomyOverhaul)
                return;
            EconomyScoreField.SetValue(__instance, EconomyModel.EconomyScore(__instance.GDP));
        }
    }

    [HarmonyPatch(typeof(TINationState), "SetPriorityEffectPopScaling")]
    internal static class PriorityEffectPopulationScalingPatch
    {
        private static readonly FieldInfo ScalingField =
            AccessTools.Field(typeof(TINationState), "<priorityEffectPopScaling>k__BackingField");

        private static bool Prefix(TINationState __instance)
        {
            if (!EconomyModel.ExtendedEnabled)
                return true;

            ScalingField.SetValue(
                __instance,
                (__instance.extant && __instance.population > 0f)
                    ? 50000000f / __instance.population
                    : 0f);
            return false;
        }
    }

    [HarmonyPatch(typeof(TINationState), "get_economyPriorityPerCapitaIncomeChange")]
    internal static class EconomyPerCapitaReturnPatch
    {
        private static void Postfix(TINationState __instance, ref float __result)
        {
            if (!EconomyModel.ExtendedEnabled)
                return;

            float resourceReturn = __instance.currentResourceRegions *
                (TemplateManager.global.economyPriorityPerCapitaIncomeChange_perResourceRegion +
                 TIEffectsState.SumEffectsModifiers(
                     Context.Economy_ResourcePCGDPMultiplier,
                     __instance,
                     TemplateManager.global.economyPriorityPerCapitaIncomeChange_perResourceRegion,
                     null));
            float coreReturn = __instance.numCoreEconomicRegions_dailyCache *
                (TemplateManager.global.economyPriorityPerCapitaIncomeChange_perCoreEcoRegion +
                 TIEffectsState.SumEffectsModifiers(
                     Context.Economy_CoreEcoPCGDPMultiplier,
                     __instance,
                     TemplateManager.global.economyPriorityPerCapitaIncomeChange_perCoreEcoRegion,
                     null));
            float institutions = __instance.democracy * __instance.democracy / 5f;
            __result = resourceReturn + coreReturn + institutions + __instance.education;
        }
    }

    [HarmonyPatch(typeof(TINationState), "OnEconomyPriorityComplete")]
    internal static class EconomyPriorityCompletionPatch
    {
        private static bool Prefix(TINationState __instance)
        {
            if (!EconomyModel.ExtendedEnabled)
                return true;

            double returnModifier = __instance.economyPriorityPerCapitaIncomeChange / 100.0;
            double convergenceModifier =
                (35000.0 - __instance.GDP / __instance.population) / 100000.0;
            double gdpIncrease = 1500000000.0 *
                (1.0 + returnModifier + convergenceModifier);
            __instance.ModifyGDP(gdpIncrease, TINationState.GDPChangeReason.GDPReason_EconomyPriority);

            float inequalityChange = __instance.economyPriorityInequalityChange +
                TIEffectsState.SumEffectsModifiers(
                    Context.Economy_InequalityMultiplier,
                    __instance,
                    __instance.economyPriorityInequalityChange,
                    null);
            __instance.AddToInequality(
                inequalityChange,
                TINationState.InequalityChangeReason.InqReason_EconomyPriority);
            TIGlobalValuesState.GlobalValues.ModifyMarketValuesForEconomyPriority();

            double infrastructureMultiplier = Main.Config.InfrastructureRegionMultiplier;
            if (__instance.canAccumulateCoreOilTriggers)
            {
                TIRegionState region = __instance.GetNextCoreOilRegion();
                if (region != null)
                {
                    region.accumulatedCoreOilRegionTriggers++;
                    if (region.accumulatedCoreOilRegionTriggers >= 500.0 * infrastructureMultiplier)
                        __instance.OnCoreOilRegionPriorityComplete(region);
                }
            }
            else if (__instance.canAccumulateCoreMiningTriggers)
            {
                TIRegionState region = __instance.GetNextCoreMiningRegion();
                if (region != null)
                {
                    region.accumulatedCoreMiningRegionTriggers++;
                    if (region.accumulatedCoreMiningRegionTriggers >= 750.0 * infrastructureMultiplier)
                        __instance.OnCoreMiningRegionComplete(region);
                }
            }
            else if (__instance.canAccumulateCoreEconomyTriggers)
            {
                TIRegionState region = __instance.GetNextCoreEcoRegion();
                if (region != null)
                {
                    region.accumulatedCoreEconomyRegionTriggers++;
                    if (region.accumulatedCoreEconomyRegionTriggers >= 1200.0 * infrastructureMultiplier)
                        __instance.OnCoreEconomicRegionPriorityComplete(region);
                }
            }

            return false;
        }
    }

    [HarmonyPatch(typeof(TINationState), "OnWelfarePriorityComplete")]
    internal static class WelfarePriorityCompletionPatch
    {
        private static bool Prefix(TINationState __instance)
        {
            if (!EconomyModel.ExtendedEnabled)
                return true;

            __instance.AddToInequality(
                __instance.welfarePriorityInequalityChange,
                TINationState.InequalityChangeReason.InqReason_WelfarePriority);

            if (__instance.canAccumulateDecolonizeTriggers)
            {
                TIRegionState region = __instance.GetNextDecolonizeRegion();
                if (region != null)
                {
                    region.accumulatedDecolonizeTriggers++;
                    if (region.accumulatedDecolonizeTriggers >=
                        1000.0 * Main.Config.InfrastructureRegionMultiplier)
                        __instance.OnDecolonizeRegionPriorityComplete(region);
                }
            }
            return false;
        }
    }

    [HarmonyPatch(typeof(TINationState), "get_welfarePriorityInequalityChange")]
    internal static class WelfareInequalityReturnPatch
    {
        private static bool Prefix(TINationState __instance, ref float __result)
        {
            if (!EconomyModel.ExtendedEnabled)
                return true;
            if (__instance.population <= 0f || __instance.GDP <= 0.0)
            {
                __result = 0f;
                return false;
            }

            double population = __instance.population;
            double oldInequality = __instance.inequality;
            double gdpPerCapita = __instance.GDP / population;
            double upperPole = gdpPerCapita * (1.0 + oldInequality / 20.0);
            double lowerPole = gdpPerCapita * (1.0 - oldInequality / 20.0);
            double welfarePerLowerHalfPerson = 12500000000.0 / population / 2.0;
            double newMean =
                (upperPole * population / 2.0 +
                 (lowerPole + welfarePerLowerHalfPerson) * population / 2.0) /
                population;
            double rawChange =
                ((upperPole * 100.0 / newMean - 100.0) * 20.0 / 100.0) -
                oldInequality;
            double returnMultiplier = Main.Config.WelfareScaler +
                                      __instance.democracy / 100.0;

            __result = (float)(rawChange * returnMultiplier) +
                TIEffectsState.SumEffectsModifiers(
                    Context.WelfareInequalityReductionBonus,
                    __instance,
                    TemplateManager.global.welfarePriorityInequalityChange,
                    null);
            return false;
        }
    }

    [HarmonyPatch(typeof(TINationState), "OnMilitaryPriorityComplete")]
    internal static class MilitaryPriorityCompletionPatch
    {
        private static bool Prefix(TINationState __instance)
        {
            if (!EconomyModel.ExtendedEnabled)
                return true;

            float nominalIP = (float)(__instance.GDP / 150000000000.0);
            float dampener = nominalIP > 45f
                ? (float)Math.Pow(45f / nominalIP, 0.8f)
                : 1f;
            float catchUp = TIGlobalValuesState.GlobalValues.bestGlobalHumanMiltech /
                            Math.Max(1f, __instance.militaryTechLevel);
            __instance.AddToMilitaryTechLevel(
                dampener * TemplateManager.global.militaryPriorityMiltechIncrease * catchUp);
            return false;
        }
    }

    [HarmonyPatch(typeof(TINationState), "get_spoilsPriorityMoney")]
    internal static class SpoilsPriorityMoneyPatch
    {
        private static bool Prefix(TINationState __instance, ref float __result)
        {
            if (!EconomyModel.ExtendedEnabled)
                return true;
            if (__instance == null || !__instance.extant || __instance.population <= 0f)
            {
                __result = 0f;
                return false;
            }

            double wealthDensity = __instance.GDP / __instance.population / 1000.0;
            double resourceRents =
                TemplateManager.global.spoilsPriorityMoneyPerResourceRegion *
                __instance.currentResourceRegions * 2.0;
            double institutionalMultiplier =
                Math.Max(0.0, 1.0 + (6.1 - __instance.democracy) / 4.0);
            __result = (float)((wealthDensity + resourceRents) * institutionalMultiplier);
            return false;
        }
    }

    [HarmonyPatch(typeof(TINationState), "GHGsFromEconomy_tons")]
    internal static class EconomyEmissionsPatch
    {
        private static bool Prefix(
            TINationState __instance,
            bool monthly,
            float proposedSustainabilityChange,
            ref Tuple<double, double, double> __result)
        {
            if (!EconomyModel.ExtendedEnabled)
                return true;

            float development15k = Math.Min(__instance.perCapitaGDP / 15000f, 1f);
            float development7k5 = Math.Min(__instance.perCapitaGDP / 7500f, 1f);
            double gdpBillions = __instance.GDP / 1000000000.0;
            double gdpEmissions = gdpBillions * 275000.0;
            double total = gdpEmissions;
            total += __instance.population * 2.41 *
                     development15k * development15k *
                     development7k5 * development7k5;
            total += Math.Min(__instance.oilRegions * 250000000.0, gdpEmissions / 10.0);
            total *= __instance.sustainability + proposedSustainabilityChange;
            if (monthly)
                total /= 12.0;

            double multiplier = Main.Config.EmissionsMultiplier;
            __result = new Tuple<double, double, double>(
                total * 0.8230000138282776 * 0.4000000059604645 * multiplier,
                total * 0.11500000208616257 / 21.0 * multiplier,
                total * 0.06199999898672104 / 289.0 * multiplier);
            return false;
        }
    }

    [HarmonyPatch]
    internal static class RegionTransferInequalityPatch
    {
        private static MethodBase TargetMethod()
        {
            return AccessTools.Method(
                typeof(TINationState),
                "TransferRegionControlTo",
                new Type[]
                {
                    typeof(TIRegionState),
                    typeof(TINationState),
                    typeof(bool),
                    typeof(bool)
                });
        }

        private static void Prefix(TIRegionState region, TINationState newNation, out float __state)
        {
            __state = 5f;
            if (!EconomyModel.ExtendedEnabled || region == null || region.nation == null ||
                newNation == null || region.population <= 0f || newNation.population <= 0f)
                return;

            double donorInequality = region.nation.inequality;
            double recipientInequality = float.IsNaN(newNation.inequality)
                ? donorInequality
                : newNation.inequality;
            double donorPopulation = region.population;
            double recipientPopulation = newNation.population;
            double donorGDP = region.nationalGDPShareValue;
            double recipientGDP = newNation.GDP;
            double donorMean = donorGDP / donorPopulation;
            double recipientMean = recipientGDP / recipientPopulation;
            double combinedPopulation = donorPopulation + recipientPopulation;
            double combinedMean = (donorGDP + recipientGDP) / combinedPopulation;

            if (combinedMean <= 0.0 || combinedPopulation <= 0.0)
                return;

            double donorLow = donorMean * (1.0 - donorInequality / 10.0);
            double donorHigh = donorMean * (1.0 + donorInequality / 10.0);
            double recipientLow = recipientMean * (1.0 - recipientInequality / 10.0);
            double recipientHigh = recipientMean * (1.0 + recipientInequality / 10.0);

            double inequality = 0.0;
            inequality += Math.Abs(donorLow - combinedMean) / combinedMean *
                          (donorPopulation / 2.0) / combinedPopulation;
            inequality += Math.Abs(donorHigh - combinedMean) / combinedMean *
                          (donorPopulation / 2.0) / combinedPopulation;
            inequality += Math.Abs(recipientLow - combinedMean) / combinedMean *
                          (recipientPopulation / 2.0) / combinedPopulation;
            inequality += Math.Abs(recipientHigh - combinedMean) / combinedMean *
                          (recipientPopulation / 2.0) / combinedPopulation;
            __state = (float)(inequality * 10.0);
        }

        private static void Postfix(TINationState newNation, float __state)
        {
            if (!EconomyModel.ExtendedEnabled || newNation == null)
                return;
            if (float.IsNaN(__state) || float.IsInfinity(__state))
                __state = 5f;

            Traverse.Create(newNation).Property("inequality").SetValue(__state);
            newNation.SetDataDirty();
        }
    }
}
