using Teplitsa.Models;
using Xunit;

namespace Teplitsa.Tests
{
    public class GameModelTests
    {
        [Fact]
        public void CheckWaterChangesOnlySelectedPlant()
        {
            var game = new GameModel();
            game.StartGame();
            game.WaterPlant(2);
            for (var i = 0; i < game.Plants.Count; i++)
            {
                if (i == 2)
                    Assert.Equal(70, game.Plants[i].Moisture);
                else
                    Assert.Equal(50, game.Plants[i].Moisture);
            }
        }

        [Fact]
        public void CheckLightSwitchChangesWhichPlantsGrow()
        {
            var game = new GameModel();
            game.StartGame();
            game.Update(3);
            Assert.Equal(9, game.Plants[0].Growth);
            Assert.Equal(0, game.Plants[3].Growth);
            game.SwitchLight();
            game.Update(3);
            Assert.Equal(9, game.Plants[0].Growth);
            Assert.Equal(9, game.Plants[3].Growth);
            Assert.Equal(38, game.Plants[0].Moisture);
        }

        [Fact]
        public void CheckRestartResetsPlantsLightAndTime()
        {
            var game = new GameModel();
            game.StartGame();
            game.WaterPlant(0);
            game.SwitchLight();
            game.Update(5);
            game.StartGame();
            Assert.Equal(6, game.Plants.Count);
            Assert.Equal(50, game.Plants[0].Moisture);
            Assert.Equal(0, game.Plants[0].Growth);
            Assert.Equal(180, game.TimeLeft);
            Assert.Equal(LightMode.Sun, game.Light);
            Assert.Equal(GameStatus.Playing, game.Status);
        }

        [Fact]
        public void CheckThreeDeadPlantsEndGameAndBlockActions()
        {
            var game = new GameModel();
            game.StartGame();
            game.Update(180);
            Assert.Equal(GameStatus.Lost, game.Status);
            Assert.Equal(GameEndReason.PlantsDied, game.EndReason);
            Assert.True(game.DeadCount >= 3);
            Assert.True(game.TimeLeft > 0);
            Assert.True(game.Plants[2].Health > 0);
            var time = game.TimeLeft;
            var moisture = game.Plants[2].Moisture;
            game.WaterPlant(2);
            game.SwitchLight();
            game.Update(10);
            Assert.Equal(time, game.TimeLeft);
            Assert.Equal(moisture, game.Plants[2].Moisture);
            Assert.Equal(LightMode.Sun, game.Light);
        }

        [Fact]
        public void CheckFourGrownPlantsWinWithinTimeLimitAndStopGame()
        {
            var game = new GameModel();
            game.StartGame();
            for (var i = 0; i < 180 && game.Status == GameStatus.Playing; i++)
            {
                WaterDryPlants(game);
                if (game.Light == LightMode.Sun
                    && game.Plants[0].Growth >= 100 && game.Plants[1].Growth >= 100)
                    game.SwitchLight();
                game.Update(1);
            }
            Assert.Equal(GameStatus.Won, game.Status);
            Assert.Equal(GameEndReason.PlantsGrown, game.EndReason);
            Assert.True(game.GrownCount >= 4);
            Assert.Equal(0, game.DeadCount);
            Assert.True(game.TimeLeft > 0);
            var time = game.TimeLeft;
            var moisture = game.Plants[2].Moisture;
            var light = game.Light;
            game.WaterPlant(2);
            game.SwitchLight();
            game.Update(10);
            Assert.Equal(time, game.TimeLeft);
            Assert.Equal(moisture, game.Plants[2].Moisture);
            Assert.Equal(light, game.Light);
        }

        [Fact]
        public void CheckGameLosesAtTimeLimitWithFewerThanFourGrownPlants()
        {
            var game = new GameModel();
            game.StartGame();
            // На солнце могут вырасти только три светолюбивых растения.
            for (var i = 0; i < 180; i++)
            {
                WaterDryPlants(game);
                game.Update(1);
            }
            Assert.Equal(GameStatus.Lost, game.Status);
            Assert.Equal(GameEndReason.TimeExpired, game.EndReason);
            Assert.Equal(0, game.TimeLeft);
            Assert.Equal(3, game.GrownCount);
            Assert.Equal(0, game.DeadCount);
        }

        private void WaterDryPlants(GameModel game)
        {
            for (var i = 0; i < game.Plants.Count; i++)
            {
                if (game.Plants[i].Moisture <= 40)
                    game.WaterPlant(i);
            }
        }
    }
}
