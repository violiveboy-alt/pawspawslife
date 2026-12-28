#nullable enable
using System;
using UnityEngine;

namespace AnimaLife.Presentation
{
    [Serializable]
    public sealed class CritterProfile
    {
        public string Name = "Milo";
        public string Species = "Cat";
        [Range(0, 100)] public float Energy = 75f;
        [Range(0, 100)] public float Hunger = 25f;
        [Range(0, 100)] public float Social = 65f;
        [Range(0, 100)] public float Happiness = 70f;
        public Color FurColor = new Color(0.82f, 0.62f, 0.43f);

        public static CritterProfile CreateRandom(System.Random random, int index)
        {
            string[] names = { "Мило", "Луна", "Оскар", "Плюша", "Руни", "Тиша", "Феликс", "Ирис" };
            Color[] colors = {
                new Color(.82f,.62f,.43f), new Color(.45f,.48f,.55f),
                new Color(.92f,.86f,.72f), new Color(.48f,.34f,.27f),
                new Color(.78f,.72f,.62f), new Color(.35f,.48f,.38f)
            };
            return new CritterProfile {
                Name = names[random.Next(names.Length)] + (index > 0 ? " " + (index + 1) : ""),
                Species = random.Next(3) == 0 ? "Fox" : "Cat",
                Energy = random.Next(45, 96),
                Hunger = random.Next(5, 65),
                Social = random.Next(35, 96),
                Happiness = random.Next(45, 91),
                FurColor = colors[random.Next(colors.Length)]
            };
        }
    }
}
