using Teplitsa.Models;
using Xunit;

namespace Teplitsa.Tests
{
    public class ObserverTests
    {
        private readonly GameModel game = new GameModel();
        private int notifications;
        private int moisture;
        private LightMode light;
        private GameEndReason reason;

        [Fact]
        public void CheckObserverSeesUpdatedValues()
        {
            game.StateChanged += ReadState;
            game.StartGame();
            Assert.Equal(50, moisture);
            game.Update(9);
            Assert.Equal(29, moisture);
            game.WaterPlant(0);
            Assert.Equal(49, moisture);
            game.SwitchLight();
            Assert.Equal(LightMode.Shade, light);
            Assert.Equal(4, notifications);
        }

        [Fact]
        public void CheckUnchangedStateDoesNotNotify()
        {
            game.StartGame();
            game.WaterPlant(0);
            game.WaterPlant(0);
            game.WaterPlant(0);
            game.StateChanged += ReadState;
            game.WaterPlant(0);
            game.WaterPlant(-1);
            game.Update(0);
            Assert.Equal(0, notifications);
        }

        [Fact]
        public void CheckFinalNotificationBeforeGameStops()
        {
            game.StartGame();
            game.StateChanged += ReadState;
            game.Update(180);
            Assert.Equal(GameEndReason.PlantsDied, reason);
            Assert.Equal(1, notifications);
            game.SwitchLight();
            game.WaterPlant(2);
            game.Update(1);
            Assert.Equal(1, notifications);
            game.StateChanged -= ReadState;
            game.StartGame();
            Assert.Equal(1, notifications);
        }

        private void ReadState()
        {
            notifications++;
            moisture = game.Plants[0].Moisture;
            light = game.Light;
            reason = game.EndReason;
        }
    }
}
