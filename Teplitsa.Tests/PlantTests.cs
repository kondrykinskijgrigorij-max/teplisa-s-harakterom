using Teplitsa.Models;
using Xunit;

namespace Teplitsa.Tests
{
    public class PlantTests
    {
        [Fact]
        public void CheckWaterIncreasesMoistureWithoutExceedingMaximum()
        {
            var plant = CreateTestPlant(PlantType.LightLoving);
            plant.Water();
            Assert.Equal(70, plant.Moisture);
            plant.Water();
            plant.Water();
            Assert.Equal(100, plant.Moisture);
        }

        [Theory]
        [InlineData(LightMode.Sun, 45)]
        [InlineData(LightMode.Shade, 47)]
        public void CheckUpdateConsumesWater(LightMode light, int expectedMoisture)
        {
            var plant = CreateTestPlant(PlantType.LightLoving);
            plant.Update(light, 3);
            Assert.Equal(expectedMoisture, plant.Moisture);
        }

        [Theory]
        [InlineData(PlantType.LightLoving, LightMode.Sun, 2)]
        [InlineData(PlantType.LightLoving, LightMode.Shade, 0)]
        [InlineData(PlantType.ShadeLoving, LightMode.Shade, 2)]
        [InlineData(PlantType.ShadeLoving, LightMode.Sun, 0)]
        public void CheckGrowthDependsOnLight(PlantType type, LightMode light, int growth)
        {
            var plant = CreateTestPlant(type);
            plant.Update(light, 1);
            Assert.Equal(growth, plant.Growth);
        }

        [Theory]
        [InlineData(0, 43, 45, 9, 0)]
        [InlineData(1, 45, 47, 6, 0)]
        [InlineData(2, 47, 49, 3, 0)]
        [InlineData(3, 44, 46, 0, 9)]
        [InlineData(4, 46, 48, 0, 6)]
        [InlineData(5, 48, 49, 0, 3)]
        public void CheckNamedPlantsUseIndividualRates(int index,
            int sunMoisture, int shadeMoisture, int sunGrowth, int shadeGrowth)
        {
            var sunPlant = GameModel.CreatePlants()[index];
            var shadePlant = GameModel.CreatePlants()[index];
            sunPlant.Update(LightMode.Sun, 3);
            shadePlant.Update(LightMode.Shade, 3);
            Assert.Equal(sunMoisture, sunPlant.Moisture);
            Assert.Equal(shadeMoisture, shadePlant.Moisture);
            Assert.Equal(sunGrowth, sunPlant.Growth);
            Assert.Equal(shadeGrowth, shadePlant.Growth);
        }

        [Fact]
        public void CheckWaterConsumptionKeepsThreeSecondInterval()
        {
            var plant = CreateTestPlant(PlantType.LightLoving);
            plant.Update(LightMode.Sun, 2);
            Assert.Equal(50, plant.Moisture);
            plant.Water();
            plant.Update(LightMode.Sun, 1);
            Assert.Equal(65, plant.Moisture);
            plant.Update(LightMode.Shade, 2);
            Assert.Equal(65, plant.Moisture);
            plant.Update(LightMode.Shade, 1);
            Assert.Equal(62, plant.Moisture);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void CheckUncomfortableMoistureReducesHealth(bool isOverwatered)
        {
            var plant = CreateTestPlant(PlantType.LightLoving);
            if (isOverwatered)
            {
                plant.Water();
                plant.Water();
                plant.Water();
                plant.Update(LightMode.Sun, 1);
            }
            else
            {
                plant.Update(LightMode.Sun, 15);
            }
            Assert.Equal(96, plant.Health);
        }

        [Fact]
        public void CheckNormalMoistureStopsDamageWithoutRestoringHealth()
        {
            var plant = CreateTestPlant(PlantType.LightLoving);
            plant.Update(LightMode.Sun, 15);
            Assert.Equal(96, plant.Health);
            plant.Water();
            plant.Update(LightMode.Sun, 1);
            Assert.Equal(96, plant.Health);
            Assert.Equal(30, plant.Growth);
        }

        [Fact]
        public void CheckDeadPlantCannotBeRevivedOrUpdated()
        {
            var plant = CreateTestPlant(PlantType.LightLoving);
            plant.Update(LightMode.Sun, 100);
            Assert.Equal(0, plant.Health);
            var moisture = plant.Moisture;
            var growth = plant.Growth;
            plant.Water();
            plant.Update(LightMode.Shade, 10);
            Assert.Equal(0, plant.Health);
            Assert.Equal(moisture, plant.Moisture);
            Assert.Equal(growth, plant.Growth);
        }

        [Fact]
        public void CheckFullyGrownPlantNoLongerNeedsCare()
        {
            var plant = CreateTestPlant(PlantType.LightLoving);
            for (var i = 0; i < 50; i++)
            {
                if (plant.Moisture <= 40)
                    plant.Water();
                plant.Update(LightMode.Sun, 1);
            }
            Assert.Equal(100, plant.Growth);
            var moisture = plant.Moisture;
            plant.Water();
            plant.Update(LightMode.Sun, 100);
            Assert.Equal(100, plant.Health);
            Assert.Equal(100, plant.Growth);
            Assert.Equal(moisture, plant.Moisture);
        }

        private static Plant CreateTestPlant(PlantType type)
        {
            return new Plant(type, "Тестовое растение", 2, 5, 3);
        }
    }
}
