using ConstructionLoyaltyPenaltyRemover.Patches;
using System.Runtime.Serialization;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using Xunit;

namespace ConstructionLoyaltyPenaltyRemover.Tests
{
    public class ConstructionLoyaltyPenaltyPatchTests
    {
        [Fact]
        public void Prefix_SkipsOriginalAndUsesInjectedDailyPowerCalculator()
        {
            var model = CreateModel();
            var expected = new ExplainedNumber(42f, false);

            CalculateDailyConstructionPowerPatch.ConstructionPowerCalculator = (_, __, ___) => expected;
            ExplainedNumber actual = new ExplainedNumber(0f, false);

            try
            {
                bool runOriginal = CalculateDailyConstructionPowerPatch.Prefix(
                    model,
                    town: null,
                    includeDescriptions: false,
                    __result: ref actual);

                Assert.False(runOriginal);
                Assert.Equal(42f, actual.ResultNumber, 3);
            }
            finally
            {
                CalculateDailyConstructionPowerPatch.ResetCalculator();
            }
        }

        [Fact]
        public void Prefix_RunsOriginalWhenModelIsNull()
        {
            ExplainedNumber result = new ExplainedNumber(0f, false);

            bool runOriginal = CalculateDailyConstructionPowerPatch.Prefix(
                __instance: null,
                town: null,
                includeDescriptions: false,
                __result: ref result);

            Assert.True(runOriginal);
        }

        [Fact]
        public void WithoutBoostPrefix_SkipsOriginalAndUsesInjectedCalculator()
        {
            var model = CreateModel();
            CalculateDailyConstructionPowerWithoutBoostPatch.ConstructionPowerWithoutBoostCalculator = (_, __) => 1337;
            int result = 0;

            try
            {
                bool runOriginal = CalculateDailyConstructionPowerWithoutBoostPatch.Prefix(
                    model,
                    town: null,
                    __result: ref result);

                Assert.False(runOriginal);
                Assert.Equal(1337, result);
            }
            finally
            {
                CalculateDailyConstructionPowerWithoutBoostPatch.ResetCalculator();
            }
        }

        [Fact]
        public void WithoutBoostPrefix_RunsOriginalWhenModelIsNull()
        {
            int result = 0;

            bool runOriginal = CalculateDailyConstructionPowerWithoutBoostPatch.Prefix(
                __instance: null,
                town: null,
                __result: ref result);

            Assert.True(runOriginal);
        }

        [Fact]
        public void ResetCalculator_RestoresDefaultDelegate()
        {
            var model = CreateModel();

            CalculateDailyConstructionPowerPatch.ConstructionPowerCalculator = (_, __, ___) => new ExplainedNumber(999f, false);
            CalculateDailyConstructionPowerPatch.ResetCalculator();

            Assert.Throws<System.ArgumentNullException>(
                () => CalculateDailyConstructionPowerPatch.ConstructionPowerCalculator(model, null, false));
        }

        [Fact]
        public void ResetWithoutBoostCalculator_RestoresDefaultDelegate()
        {
            var model = CreateModel();

            CalculateDailyConstructionPowerWithoutBoostPatch.ConstructionPowerWithoutBoostCalculator = (_, __) => 999;
            CalculateDailyConstructionPowerWithoutBoostPatch.ResetCalculator();

            Assert.Throws<System.ArgumentNullException>(
                () => CalculateDailyConstructionPowerWithoutBoostPatch.ConstructionPowerWithoutBoostCalculator(model, null));
        }

        private static DefaultBuildingConstructionModel CreateModel()
        {
            return (DefaultBuildingConstructionModel)FormatterServices.GetUninitializedObject(typeof(DefaultBuildingConstructionModel));
        }
    }
}
