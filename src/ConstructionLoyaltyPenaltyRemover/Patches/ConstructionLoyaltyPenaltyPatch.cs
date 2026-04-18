using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;

namespace ConstructionLoyaltyPenaltyRemover.Patches
{
    [HarmonyPatch(typeof(DefaultBuildingConstructionModel), nameof(DefaultBuildingConstructionModel.CalculateDailyConstructionPower))]
    internal static class CalculateDailyConstructionPowerPatch
    {
        internal static Func<DefaultBuildingConstructionModel, Town, bool, ExplainedNumber> ConstructionPowerCalculator =
            ConstructionPowerRuntime.CalculateDailyConstructionPower;

        internal static void ResetCalculator()
        {
            ConstructionPowerCalculator = ConstructionPowerRuntime.CalculateDailyConstructionPower;
        }

        internal static bool Prefix(DefaultBuildingConstructionModel __instance, Town town, bool includeDescriptions, ref ExplainedNumber __result)
        {
            if (__instance == null)
            {
                return true;
            }

            __result = ConstructionPowerCalculator(__instance, town, includeDescriptions);
            return false;
        }
    }

    [HarmonyPatch(typeof(DefaultBuildingConstructionModel), nameof(DefaultBuildingConstructionModel.CalculateDailyConstructionPowerWithoutBoost))]
    internal static class CalculateDailyConstructionPowerWithoutBoostPatch
    {
        internal static Func<DefaultBuildingConstructionModel, Town, int> ConstructionPowerWithoutBoostCalculator =
            ConstructionPowerRuntime.CalculateDailyConstructionPowerWithoutBoost;

        internal static void ResetCalculator()
        {
            ConstructionPowerWithoutBoostCalculator = ConstructionPowerRuntime.CalculateDailyConstructionPowerWithoutBoost;
        }

        internal static bool Prefix(DefaultBuildingConstructionModel __instance, Town town, ref int __result)
        {
            if (__instance == null)
            {
                return true;
            }

            __result = ConstructionPowerWithoutBoostCalculator(__instance, town);
            return false;
        }
    }
}
