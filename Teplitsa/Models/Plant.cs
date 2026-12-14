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
            Growth = 0;
            moistureSeconds = 0;
        }

        public void Water()
        {
            if (Growth >= 100 || Health <= 0)
                return;
            Moisture = Moisture + 20;
            if (Moisture > 100)
                Moisture = 100;
        }

        public void Update(LightMode light, int seconds)
        {
            // Считаем по одной секунде, чтобы большой шаг работал так же,
            // как несколько последовательных вызовов Update(light, 1).
            for (var i = 0; i < seconds; i++)
            {
                if (Growth >= 100 || Health <= 0)
                    return;
                moistureSeconds = moistureSeconds + 1;
                if (moistureSeconds >= 3)
                {
                    if (light == LightMode.Sun)
                        Moisture = Moisture - WaterUseSun;
                    else
                        Moisture = Moisture - WaterUseShade;

                    if (Moisture < 0)
                        Moisture = 0;

                    moistureSeconds = 0;
                }

                // Здоровье проверяем каждую секунду, а не только при расходе воды.
                if (Moisture < 30 || Moisture > 70)
                {
                    Health = Health - 4;
                    if (Health < 0)
                        Health = 0;
                }

                var hasSuitableLight =
                    (Type == PlantType.LightLoving && light == LightMode.Sun)
                    || (Type == PlantType.ShadeLoving && light == LightMode.Shade);

                if (Health > 0 && hasSuitableLight && Moisture >= 30 && Moisture <= 70)
                {
                    Growth = Growth + GrowthPerSecond;
                    if (Growth > 100)
                        Growth = 100;
                }
            }
        }
    }
}
