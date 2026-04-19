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

        [Fact]
        public void InternalPrefix_SkipsOriginalAndUsesInjectedCalculator()
        {
            var model = CreateModel();
            ExplainedNumber explained = new ExplainedNumber(5f, false);
            int result = 0;

            CalculateDailyConstructionPowerInternalPatch.ConstructionPowerInternalCalculator =
                (_, __, current, ___) =>
                {
                    current.Add(7f);
                    return (current, 12);
                };

            try
            {
                bool runOriginal = CalculateDailyConstructionPowerInternalPatch.Prefix(
                    model,
                    town: null,
                    result: ref explained,
                    omitBoost: true,
                    __result: ref result);

                Assert.False(runOriginal);
                Assert.Equal(12, result);
                Assert.Equal(12f, explained.ResultNumber, 3);
            }
            finally
            {
                CalculateDailyConstructionPowerInternalPatch.ResetCalculator();
            }
        }

        [Fact]
        public void InternalPrefix_RunsOriginalWhenModelIsNull()
        {
            ExplainedNumber explained = new ExplainedNumber(0f, false);
            int result = 0;

            bool runOriginal = CalculateDailyConstructionPowerInternalPatch.Prefix(
                __instance: null,
                town: null,
                result: ref explained,
                omitBoost: false,
                __result: ref result);

            Assert.True(runOriginal);
        }

        [Fact]
        public void InternalResetCalculator_RestoresDefaultDelegate()
        {
            var model = CreateModel();
            ExplainedNumber explained = new ExplainedNumber(0f, false);

            CalculateDailyConstructionPowerInternalPatch.ConstructionPowerInternalCalculator =
                (_, __, current, ___) => (current, 999);
            CalculateDailyConstructionPowerInternalPatch.ResetCalculator();

            Assert.ThrowsAny<System.Exception>(
                () => CalculateDailyConstructionPowerInternalPatch.ConstructionPowerInternalCalculator(model, null, explained, true));
        }

        [Fact]
        public void LoyaltyPostfix_AddsCompensationFromInjectedCalculator()
        {
            ExplainedNumber result = new ExplainedNumber(10f, false);
            CalculateLoyaltyChangePatch.ConstructionLoyaltyCompensationCalculator = _ => 3f;

            try
            {
                CalculateLoyaltyChangePatch.Postfix(town: null, __result: ref result);

                Assert.Equal(13f, result.ResultNumber, 3);
            }
            finally
            {
                CalculateLoyaltyChangePatch.ResetCalculator();
            }
        }

        [Fact]
        public void LoyaltyPostfix_DoesNotChangeResultWhenCompensationIsZero()
        {
            ExplainedNumber result = new ExplainedNumber(10f, false);
            CalculateLoyaltyChangePatch.ConstructionLoyaltyCompensationCalculator = _ => 0f;

            try
            {
                CalculateLoyaltyChangePatch.Postfix(town: null, __result: ref result);

                Assert.Equal(10f, result.ResultNumber, 3);
            }
            finally
            {
                CalculateLoyaltyChangePatch.ResetCalculator();
            }
        }

        [Fact]
        public void LoyaltyResetCalculator_RestoresDefaultDelegate()
        {
            CalculateLoyaltyChangePatch.ConstructionLoyaltyCompensationCalculator = _ => 3f;
            CalculateLoyaltyChangePatch.ResetCalculator();

            Assert.Equal(0f, CalculateLoyaltyChangePatch.ConstructionLoyaltyCompensationCalculator(null), 3);
        }

        private static DefaultBuildingConstructionModel CreateModel()
        {
            return (DefaultBuildingConstructionModel)FormatterServices.GetUninitializedObject(typeof(DefaultBuildingConstructionModel));
        }
    }
}
