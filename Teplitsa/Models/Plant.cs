using System;

namespace Teplitsa.Models
{
    public class Plant
    {
        private int moistureSeconds;

        public PlantType Type { get; private set; }
        public string Name { get; private set; }
        public int GrowthPerSecond { get; private set; }
        public int WaterUseSun { get; private set; }
        public int WaterUseShade { get; private set; }
        public int Moisture { get; private set; }
        public int Health { get; private set; }
        public int Growth { get; private set; }

        public bool IsGrown => Growth >= 100;
        public bool IsDead => Health <= 0;
        public bool IsActive => !IsDead && !IsGrown;
        public bool IsDry => Moisture < 30;
        public bool IsOverwatered => Moisture > 70;
        public bool HasLowHealth => Health <= 30;

        public Plant(PlantType type, string name, int growthPerSecond,
            int waterUseSun, int waterUseShade)
        {
            Type = type;
            Name = name;
            GrowthPerSecond = growthPerSecond;
            WaterUseSun = waterUseSun;
            WaterUseShade = waterUseShade;
            Moisture = 50;
            Health = 100;
        }

        public void Water()
        {
            if (IsActive)
                Moisture = Math.Min(100, Moisture + 20);
        }

        public void Update(LightMode light, int seconds)
        {
            for (var i = 0; i < seconds; i++)
            {
                if (!IsActive)
                    return;

                UseWater(light);
                if (IsDry || IsOverwatered)
                    Health = Math.Max(0, Health - 4);
                else if (HasSuitableLight(light))
                    Growth = Math.Min(100, Growth + GrowthPerSecond);
            }
        }

        private void UseWater(LightMode light)
        {
            moistureSeconds++;
            if (moistureSeconds < 3)
                return;

            moistureSeconds = 0;
            if (light == LightMode.Sun)
                Moisture -= WaterUseSun;
            else
                Moisture -= WaterUseShade;
            Moisture = Math.Max(0, Moisture);
        }

        private bool HasSuitableLight(LightMode light)
        {
            if (Type == PlantType.LightLoving)
                return light == LightMode.Sun;
            return light == LightMode.Shade;
        }
    }
}
