using System;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace ConstructionLoyaltyPenaltyRemover
{
    /// <summary>
    /// Vanilla-aligned construction power calculations with low-loyalty penalties removed.
    /// </summary>
    internal static class ConstructionPowerRuntime
    {
        private static readonly TextObject ProductionFromMarketText = new TextObject("{=vaZDJGMx}Construction from Market");
        private static readonly TextObject BoostText = new TextObject("{=yX1RycON}Boost from Reserve");
        private static readonly TextObject HighLoyaltyBonusText = new TextObject("{=aSniKUJv}High Loyalty");

        internal static ExplainedNumber CalculateDailyConstructionPower(DefaultBuildingConstructionModel model, Town town, bool includeDescriptions)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }

            if (town == null)
            {
                throw new ArgumentNullException(nameof(town));
            }

            ExplainedNumber result = new ExplainedNumber(0f, includeDescriptions);
            CalculateDailyConstructionPowerInternal(model, town, ref result, omitBoost: false);
            return result;
        }

        internal static int CalculateDailyConstructionPowerWithoutBoost(DefaultBuildingConstructionModel model, Town town)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }

            if (town == null)
            {
                throw new ArgumentNullException(nameof(town));
            }

            ExplainedNumber result = new ExplainedNumber(0f, false);
            return CalculateDailyConstructionPowerInternal(model, town, ref result, omitBoost: true);
        }

        internal static float CalculateHighLoyaltyBonusFactor(float loyalty)
        {
            if (loyalty < 75f)
            {
                return 0f;
            }

            if (loyalty > 100f)
            {
                loyalty = 100f;
            }

            return MBMath.Map(loyalty, 75f, 100f, 0f, 0.2f);
        }

        internal static bool CanApplyBattanianConstructionFeat(float loyalty)
        {
            return loyalty > 25f;
        }

        internal static int CalculateDailyConstructionPowerInternal(DefaultBuildingConstructionModel model, Town town, ref ExplainedNumber result, bool omitBoost)
        {
            float prosperityContribution = town.Prosperity * 0.01f;
            result.Add(prosperityContribution, TryFindText("str_prosperity", "Prosperity"));

            if (!omitBoost && town.BoostBuildingProcess > 0)
            {
                int boostCost = town.IsCastle ? model.CastleBoostCost : model.TownBoostCost;
                int boostAmount = model.GetBoostAmount(town);
                float boostReserveRatio = MathF.Min(1f, (float)town.BoostBuildingProcess / boostCost);
                float clockworkBonus = 0f;

                if (town.IsTown && town.Governor != null && town.Governor.GetPerkValue(DefaultPerks.Engineering.Clockwork))
                {
                    clockworkBonus += DefaultPerks.Engineering.Clockwork.SecondaryBonus;
                }

                boostAmount += MathF.Round(boostAmount * clockworkBonus);
                result.Add(boostAmount * boostReserveRatio, BoostText);
            }

            if (town.Governor != null && town.Governor.CurrentSettlement?.Town == town)
            {
                SkillHelper.AddSkillBonusForTown(DefaultSkillEffects.TownProjectBuildingBonus, town, ref result);
                PerkHelper.AddPerkBonusForTown(DefaultPerks.Steward.ForcedLabor, town, ref result);
            }

            if (town.Governor != null && town.Governor.CurrentSettlement?.Town == town && !town.BuildingsInProgress.IsEmpty())
            {
                if (town.Governor.GetPerkValue(DefaultPerks.Steward.ForcedLabor) && town.Settlement.Party.PrisonRoster.TotalManCount > 0)
                {
                    float forcedLaborBonus = MathF.Min(
                        0.3f,
                        town.Settlement.Party.PrisonRoster.TotalManCount / 3f * DefaultPerks.Steward.ForcedLabor.SecondaryBonus);
                    result.AddFactor(forcedLaborBonus, DefaultPerks.Steward.ForcedLabor.Name);
                }

                if (town.IsCastle && town.Governor.GetPerkValue(DefaultPerks.Engineering.MilitaryPlanner))
                {
                    result.AddFactor(DefaultPerks.Engineering.MilitaryPlanner.SecondaryBonus, DefaultPerks.Engineering.MilitaryPlanner.Name);
                }
                else if (town.IsTown && town.Governor.GetPerkValue(DefaultPerks.Engineering.Carpenters))
                {
                    result.AddFactor(DefaultPerks.Engineering.Carpenters.SecondaryBonus, DefaultPerks.Engineering.Carpenters.Name);
                }

                Building building = town.BuildingsInProgress.Peek();
                bool isStonecutterBuilding =
                    building.BuildingType == DefaultBuildingTypes.SettlementFortifications ||
                    building.BuildingType == DefaultBuildingTypes.CastleBarracks ||
                    building.BuildingType == DefaultBuildingTypes.SettlementBarracks;

                if (isStonecutterBuilding && town.Governor.GetPerkValue(DefaultPerks.Engineering.Stonecutters))
                {
                    result.AddFactor(DefaultPerks.Engineering.Stonecutters.PrimaryBonus, DefaultPerks.Engineering.Stonecutters.Name);
                }
            }

            int bonusProductionItems = town.SoldItems.Sum(x => x.Category.Properties == ItemCategory.Property.BonusToProduction ? x.Number : 0);
            if (bonusProductionItems > 0)
            {
                result.Add(0.25f * bonusProductionItems, ProductionFromMarketText);
            }

            BuildingType activeBuildingType = town.BuildingsInProgress.IsEmpty() ? null : town.BuildingsInProgress.Peek().BuildingType;

            if (activeBuildingType != null && activeBuildingType.IsMilitaryProject)
            {
                PerkHelper.AddPerkBonusForTown(DefaultPerks.TwoHanded.Confidence, town, ref result);
            }

            if (activeBuildingType == DefaultBuildingTypes.SettlementMarketplace)
            {
                PerkHelper.AddPerkBonusForTown(DefaultPerks.Trade.SelfMadeMan, town, ref result);
            }

            town.AddEffectOfBuildings(BuildingEffectEnum.ConstructionPerDay, ref result);

            float highLoyaltyBonusFactor = CalculateHighLoyaltyBonusFactor(town.Loyalty);
            if (highLoyaltyBonusFactor > 0f)
            {
                result.AddFactor(highLoyaltyBonusFactor, HighLoyaltyBonusText);
            }

            // Intentionally omits vanilla low/very-low loyalty penalties.
            if (CanApplyBattanianConstructionFeat(town.Loyalty) && town.OwnerClan.Culture.HasFeat(DefaultCulturalFeats.BattanianConstructionFeat))
            {
                result.AddFactor(DefaultCulturalFeats.BattanianConstructionFeat.EffectBonus, TryFindText("str_culture", "Culture"));
            }

            result.LimitMin(0f);
            return (int)result.ResultNumber;
        }

        private static TextObject TryFindText(string textId, string fallback)
        {
            try
            {
                return GameTexts.FindText(textId);
            }
            catch
            {
                return new TextObject(fallback);
            }
        }
    }
}
