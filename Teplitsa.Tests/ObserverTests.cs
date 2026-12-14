using Teplitsa.Models;
using Xunit;

namespace Teplitsa.Tests
{
    public class ObserverTests
    {
        private readonly GameModel game = new GameModel();
        private int moisture;

        [Fact]
        public void CheckObserverSeesUpdatedValues()
        {
            game.StartGame();
            game.Update(9);
            Assert.Equal(29, game.Plants[0].Moisture);

            game.StateChanged += ReadMoisture;
            game.WaterPlant(0);

            Assert.Equal(49, moisture);
        }

        private void ReadMoisture()
        {
            moisture = game.Plants[0].Moisture;
        }
    }
}
