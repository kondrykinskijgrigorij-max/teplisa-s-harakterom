using System;
using System.Collections.Generic;

namespace Teplitsa.Models
{
    public class GameModel
    {
        private readonly List<Plant> plants;

        public event Action StateChanged;

        // Список можно читать снаружи, но нельзя менять через это свойство.
        public IReadOnlyList<Plant> Plants => plants.AsReadOnly();

        public LightMode Light { get; private set; }
        public GameStatus Status { get; private set; }
        public int TimeLeft { get; private set; }
        public int GrownCount { get; private set; }
        public int DeadCount { get; private set; }
        public GameEndReason EndReason { get; private set; }

        public GameModel()
        {
            plants = new List<Plant>();
            Light = LightMode.Sun;
            Status = GameStatus.NotStarted;
            TimeLeft = 180;
            EndReason = GameEndReason.None;
        }

        public void StartGame()
        {
            // Убираем растения из предыдущей партии.
            plants.Clear();

            foreach (var plant in CreatePlants())
            {
                plants.Add(plant);
            }

            Light = LightMode.Sun;
            TimeLeft = 180;
            Status = GameStatus.Playing;
            GrownCount = 0;
            DeadCount = 0;
            EndReason = GameEndReason.None;
            StateChanged?.Invoke();
        }

        // Один набор характеристик для партии, карточек и окна правил.
        public static List<Plant> CreatePlants()
        {
            var plants = new List<Plant>();
            plants.Add(new Plant(PlantType.LightLoving, "Торопыга", 3, 7, 5));
            plants.Add(new Plant(PlantType.LightLoving, "Уравновешенный", 2, 5, 3));
            plants.Add(new Plant(PlantType.LightLoving, "Терпеливый", 1, 3, 1));
            plants.Add(new Plant(PlantType.ShadeLoving, "Неженка", 3, 6, 4));
            plants.Add(new Plant(PlantType.ShadeLoving, "Спокойный", 2, 4, 2));
            plants.Add(new Plant(PlantType.ShadeLoving, "Запасливый", 1, 2, 1));
            return plants;
        }

        public void WaterPlant(int index)
        {
            if (Status != GameStatus.Playing)
                return;
            if (index < 0 || index >= plants.Count)
                return;
            var plant = plants[index];
            var previousMoisture = plant.Moisture;
            plant.Water();
            if (plant.Moisture != previousMoisture)
                StateChanged?.Invoke();
        }

        public void SwitchLight()
        {
            if (Status != GameStatus.Playing)
                return;
            if (Light == LightMode.Sun)
                Light = LightMode.Shade;
            else
                Light = LightMode.Sun;
            StateChanged?.Invoke();
        }

        public void Update(int seconds)
        {
            if (Status != GameStatus.Playing || seconds <= 0)
                return;
            // Не обновляем растения за пределами оставшегося времени.
            if (seconds > TimeLeft)
                seconds = TimeLeft;

            // Проверяем результат после каждой секунды, чтобы остановиться
            // сразу при победе или поражении даже при большом шаге.
            for (var i = 0; i < seconds; i++)
            {
                foreach (var plant in plants)
                {
                    plant.Update(Light, 1);
                }

                TimeLeft = TimeLeft - 1;
                CheckGameStatus();

                if (Status != GameStatus.Playing)
                    break;
            }
            StateChanged?.Invoke();
        }

        private void CheckGameStatus()
        {
            GrownCount = 0;
            DeadCount = 0;

            foreach (var plant in plants)
            {
                if (plant.Growth >= 100)
                    GrownCount = GrownCount + 1;

                if (plant.Health <= 0)
                    DeadCount = DeadCount + 1;
            }

            if (GrownCount >= 4)
            {
                Status = GameStatus.Won;
                EndReason = GameEndReason.PlantsGrown;
            }
            else if (DeadCount >= 3)
            {
                Status = GameStatus.Lost;
                EndReason = GameEndReason.PlantsDied;
            }
            else if (TimeLeft <= 0)
            {
                TimeLeft = 0;
                Status = GameStatus.Lost;
                EndReason = GameEndReason.TimeExpired;
            }
        }
    }
}
