using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;

namespace ConstructionLoyaltyPenaltyRemover.Patches
{
    [HarmonyPatch(
        typeof(DefaultBuildingConstructionModel),
        nameof(DefaultBuildingConstructionModel.CalculateDailyConstructionPower),
        new[] { typeof(Town), typeof(bool) })]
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

    [HarmonyPatch(
        typeof(DefaultBuildingConstructionModel),
        nameof(DefaultBuildingConstructionModel.CalculateDailyConstructionPowerWithoutBoost),
        new[] { typeof(Town) })]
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

    [HarmonyPatch(
        typeof(DefaultBuildingConstructionModel),
        "CalculateDailyConstructionPowerInternal",
        new[] { typeof(Town), typeof(ExplainedNumber), typeof(bool) },
        new[] { ArgumentType.Normal, ArgumentType.Ref, ArgumentType.Normal })]
    internal static class CalculateDailyConstructionPowerInternalPatch
    {
        internal static Func<DefaultBuildingConstructionModel, Town, ExplainedNumber, bool, (ExplainedNumber explained, int value)>
            ConstructionPowerInternalCalculator =
                (model, town, explained, omitBoost) =>
                {
                    ExplainedNumber localExplained = explained;
                    int value = ConstructionPowerRuntime.CalculateDailyConstructionPowerInternal(model, town, ref localExplained, omitBoost);
                    return (localExplained, value);
                };

        internal static void ResetCalculator()
        {
            ConstructionPowerInternalCalculator =
                (model, town, explained, omitBoost) =>
                {
                    ExplainedNumber localExplained = explained;
                    int value = ConstructionPowerRuntime.CalculateDailyConstructionPowerInternal(model, town, ref localExplained, omitBoost);
                    return (localExplained, value);
                };
        }

        internal static bool Prefix(
            DefaultBuildingConstructionModel __instance,
            Town town,
            ref ExplainedNumber result,
            bool omitBoost,
            ref int __result)
        {
            if (__instance == null)
            {
                return true;
            }

            (ExplainedNumber explained, int value) = ConstructionPowerInternalCalculator(__instance, town, result, omitBoost);
            result = explained;
            __result = value;
            return false;
        }
    }

    [HarmonyPatch(
        typeof(DefaultSettlementLoyaltyModel),
        nameof(DefaultSettlementLoyaltyModel.CalculateLoyaltyChange),
        new[] { typeof(Town), typeof(bool) })]
    internal static class CalculateLoyaltyChangePatch
    {
        private static readonly TextObject ConstructionLoyaltyCompensationText =
            new TextObject("{=ClprConstructionLoyaltyComp}Construction in progress");

        internal static Func<Town, float> ConstructionLoyaltyCompensationCalculator =
            CalculateConstructionLoyaltyCompensation;

        internal static void ResetCalculator()
        {
            ConstructionLoyaltyCompensationCalculator = CalculateConstructionLoyaltyCompensation;
        }

        internal static float CalculateConstructionLoyaltyCompensation(Town town)
        {
            if (town == null)
            {
                return 0f;
            }

            // In vanilla, starting construction disables Festival and Games (+3 loyalty).
            // Compensate that hidden drop while construction is active.
            if (town.IsTown && town.BuildingsInProgress.Count > 0)
            {
                return 3f;
            }

            return 0f;
        }

        internal static void Postfix(Town town, ref ExplainedNumber __result)
        {
            float compensation = ConstructionLoyaltyCompensationCalculator(town);
            if (compensation > 0f)
            {
                __result.Add(compensation, ConstructionLoyaltyCompensationText);
            }
        }
    }
}
