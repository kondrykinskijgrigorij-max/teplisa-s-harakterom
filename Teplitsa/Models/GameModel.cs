using System;
using System.Collections.Generic;

namespace Teplitsa.Models
{
    public class GameModel
    {
        private const int GameDuration = 180;

        private readonly List<Plant> plants = new List<Plant>();

        public event Action StateChanged;

        public IReadOnlyList<Plant> Plants { get; }
        public LightMode Light { get; private set; }
        public GameStatus Status { get; private set; }
        public int TimeLeft { get; private set; }
        public int GrownCount { get; private set; }
        public int DeadCount { get; private set; }
        public GameEndReason EndReason { get; private set; }

        public GameModel()
        {
            Plants = plants.AsReadOnly();
            Light = LightMode.Sun;
            Status = GameStatus.NotStarted;
            TimeLeft = GameDuration;
            EndReason = GameEndReason.None;
        }

        public void StartGame()
        {
            plants.Clear();
            plants.AddRange(CreatePlants());
            Light = LightMode.Sun;
            TimeLeft = GameDuration;
            Status = GameStatus.Playing;
            GrownCount = 0;
            DeadCount = 0;
            EndReason = GameEndReason.None;
            StateChanged?.Invoke();
        }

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
            if (index < 0 || index >= Plants.Count)
                return;
            var plant = Plants[index];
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

            for (var i = 0; i < seconds; i++)
            {
                foreach (var plant in Plants)
                {
                    plant.Update(Light, 1);
                }

                TimeLeft--;
                CheckGameStatus();

                if (Status != GameStatus.Playing)
                    break;
            }
            StateChanged?.Invoke();
        }

        public int UpdatePlantHint()
        {
            var lowestHealth = 100;
            var lowestMoisture = 100;
            var weakestIndex = -1;
            var thirstiestIndex = -1;
            for (var i = 0; i < Plants.Count; i++)
            {
                var plant = Plants[i];
                if (!plant.IsActive)
                    continue;

                if (plant.HasLowHealth && plant.Health < lowestHealth)
                {
                    lowestHealth = plant.Health;
                    weakestIndex = i;
                }
                if (plant.IsDry && plant.Moisture < lowestMoisture)
                {
                    lowestMoisture = plant.Moisture;
                    thirstiestIndex = i;
                }
            }
            if (weakestIndex != -1)
                return weakestIndex;
            return thirstiestIndex;
        }

        private void CheckGameStatus()
        {
            GrownCount = 0;
            DeadCount = 0;

            foreach (var plant in Plants)
            {
                if (plant.IsGrown)
                    GrownCount++;

                if (plant.IsDead)
                    DeadCount++;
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
