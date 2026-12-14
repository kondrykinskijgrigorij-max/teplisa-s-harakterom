using Teplitsa.Models;
using Xunit;

namespace Teplitsa.Tests
{
    public class PlantTests
    {
        [Fact]
        public void CheckWaterLimit()
        {
            var plant = new Plant(PlantType.LightLoving, "Торопыга", 3, 7, 5);
            plant.Water();
            Assert.Equal(70, plant.Moisture);

            plant.Water();
            plant.Water();
            Assert.Equal(100, plant.Moisture);
        }

        [Fact]
        public void CheckWaterUseEveryThreeSeconds()
        {
            var plant = new Plant(PlantType.ShadeLoving, "Спокойный", 2, 4, 2);
            plant.Update(LightMode.Shade, 2);
            Assert.Equal(50, plant.Moisture);

            plant.Update(LightMode.Shade, 1);
            Assert.Equal(48, plant.Moisture);
        }

        [Fact]
        public void CheckDifferentGrowthRates()
        {
            var plants = GameModel.CreatePlants();
            var fastPlant = plants[0];
            var slowPlant = plants[2];

            fastPlant.Update(LightMode.Sun, 3);
            slowPlant.Update(LightMode.Sun, 3);

            Assert.Equal(9, fastPlant.Growth);
            Assert.Equal(3, slowPlant.Growth);
        }

        [Fact]
        public void CheckDryPlantLosesHealth()
        {
            var plant = new Plant(PlantType.LightLoving, "Торопыга", 3, 7, 5);
            plant.Update(LightMode.Sun, 9);

            Assert.Equal(29, plant.Moisture);
            Assert.Equal(96, plant.Health);
        }

        [Fact]
        public void CheckOverwateredPlantStopsGrowing()
        {
            var plant = new Plant(PlantType.LightLoving, "Торопыга", 3, 7, 5);
            plant.Water();
            plant.Water();
            plant.Update(LightMode.Sun, 1);

            Assert.Equal(90, plant.Moisture);
            Assert.Equal(96, plant.Health);
            Assert.Equal(0, plant.Growth);
        }
    }
}
