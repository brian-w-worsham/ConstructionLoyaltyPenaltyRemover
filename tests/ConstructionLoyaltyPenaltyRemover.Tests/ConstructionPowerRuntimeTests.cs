using System;
using System.Runtime.Serialization;
using TaleWorlds.CampaignSystem.GameComponents;
using Xunit;

namespace ConstructionLoyaltyPenaltyRemover.Tests
{
    public class ConstructionPowerRuntimeTests
    {
        [Theory]
        [InlineData(0f, 0f)]
        [InlineData(25f, 0f)]
        [InlineData(50f, 0f)]
        [InlineData(74.99f, 0f)]
        [InlineData(75f, 0f)]
        [InlineData(87.5f, 0.1f)]
        [InlineData(100f, 0.2f)]
        [InlineData(120f, 0.2f)]
        public void CalculateHighLoyaltyBonusFactor_ReturnsExpectedValues(float loyalty, float expected)
        {
            float result = ConstructionPowerRuntime.CalculateHighLoyaltyBonusFactor(loyalty);

            Assert.Equal(expected, result, 3);
        }

        [Theory]
        [InlineData(0f, false)]
        [InlineData(25f, false)]
        [InlineData(25.001f, true)]
        [InlineData(50f, true)]
        [InlineData(100f, true)]
        public void CanApplyBattanianConstructionFeat_ReturnsExpectedValue(float loyalty, bool expected)
        {
            bool result = ConstructionPowerRuntime.CanApplyBattanianConstructionFeat(loyalty);

            Assert.Equal(expected, result);
        }

        [Fact]
        public void CalculateDailyConstructionPower_ThrowsWhenModelIsNull()
        {
            Assert.Throws<ArgumentNullException>(
                () => ConstructionPowerRuntime.CalculateDailyConstructionPower(null, null, includeDescriptions: false));
        }

        [Fact]
        public void CalculateDailyConstructionPower_ThrowsWhenTownIsNull()
        {
            var model = CreateModel();

            Assert.Throws<ArgumentNullException>(
                () => ConstructionPowerRuntime.CalculateDailyConstructionPower(model, null, includeDescriptions: false));
        }

        [Fact]
        public void CalculateDailyConstructionPowerWithoutBoost_ThrowsWhenModelIsNull()
        {
            Assert.Throws<ArgumentNullException>(
                () => ConstructionPowerRuntime.CalculateDailyConstructionPowerWithoutBoost(null, null));
        }

        [Fact]
        public void CalculateDailyConstructionPowerWithoutBoost_ThrowsWhenTownIsNull()
        {
            var model = CreateModel();

            Assert.Throws<ArgumentNullException>(
                () => ConstructionPowerRuntime.CalculateDailyConstructionPowerWithoutBoost(model, null));
        }

        private static DefaultBuildingConstructionModel CreateModel()
        {
            return (DefaultBuildingConstructionModel)FormatterServices.GetUninitializedObject(typeof(DefaultBuildingConstructionModel));
        }
    }
}
