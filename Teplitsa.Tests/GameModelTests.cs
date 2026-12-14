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
        }

        [Fact]
        public void CheckRestartResetsGame()
        {
            var game = new GameModel();
            game.StartGame();
            game.WaterPlant(0);
            game.Update(3);
            game.SwitchLight();

            game.StartGame();

            Assert.Equal(6, game.Plants.Count);
            Assert.Equal(50, game.Plants[0].Moisture);
            Assert.Equal(0, game.Plants[0].Growth);
            Assert.Equal(180, game.TimeLeft);
            Assert.Equal(LightMode.Sun, game.Light);
        }

        [Fact]
        public void CheckThreeDeadPlantsEndGame()
        {
            var game = new GameModel();
            game.StartGame();
            game.Update(180);

            Assert.Equal(3, game.DeadCount);
            Assert.Equal(GameStatus.Lost, game.Status);
            Assert.Equal(GameEndReason.PlantsDied, game.EndReason);
            Assert.True(game.TimeLeft > 0);
        }

        [Fact]
        public void CheckFourGrownPlantsWin()
        {
            var game = new GameModel();
            game.StartGame();
            PlayWithWatering(game, 50);
            game.SwitchLight();
            PlayWithWatering(game, 50);

            Assert.Equal(4, game.GrownCount);
            Assert.Equal(GameStatus.Won, game.Status);
            Assert.Equal(GameEndReason.PlantsGrown, game.EndReason);
        }

        [Fact]
        public void CheckTimeRunsOutWithoutShade()
        {
            var game = new GameModel();
            game.StartGame();
            PlayWithWatering(game, 180);

            Assert.Equal(3, game.GrownCount);
            Assert.Equal(0, game.DeadCount);
            Assert.Equal(0, game.TimeLeft);
            Assert.Equal(GameStatus.Lost, game.Status);
            Assert.Equal(GameEndReason.TimeExpired, game.EndReason);
        }

        private static void PlayWithWatering(GameModel game, int seconds)
        {
            for (var second = 0; second < seconds; second++)
            {
                for (var i = 0; i < game.Plants.Count; i++)
                {
                    if (game.Plants[i].Moisture <= 40)
                        game.WaterPlant(i);
                }
                game.Update(1);
            }
        }
    }
}
