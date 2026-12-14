using Teplitsa.Models;

namespace Teplitsa.Controllers
{
    public class GameController
    {
        private GameModel model;

        public GameController(GameModel gameModel)
        {
            model = gameModel;
        }

        public void StartGame()
        {
            model.StartGame();
        }

        public void WaterPlant(int index)
        {
            model.WaterPlant(index);
        }

        public void SwitchLight()
        {
            model.SwitchLight();
        }

        public void Update(int seconds)
        {
            model.Update(seconds);
        }
    }
}
