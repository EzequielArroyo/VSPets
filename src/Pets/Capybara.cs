using System;
using VSPets.Models;

namespace VSPets.Pets
{
    public class Capybara : BasePet
    {
        private static readonly string[] _names =
        [
            "Coco", "Mocha", "Pebble", "Willow", "Rio", "Hazel", "Maple", "Puddle"
        ];

        private static readonly PetColor[] _colors =
            [PetColor.Brown, PetColor.LightBrown, PetColor.Gray, PetColor.White];

        private static readonly Random _random = new();

        public Capybara(PetColor color = PetColor.Brown, string name = null)
            : base(color, name)
        {
        }

        public override PetType PetType => PetType.Capybara;
        public override string HelloMessage => "Hello!";
        public override string Emoji => "🐾";
        public override PetSpeed NaturalSpeed => PetSpeed.Slow;

        public override PetColor[] GetPossibleColors() => [.. _colors];

        protected override string GenerateDefaultName()
        {
            lock (_random)
            {
                return _names[_random.Next(_names.Length)];
            }
        }

        public static Capybara CreateRandom()
        {
            PetColor color;
            lock (_random)
            {
                color = _colors[_random.Next(_colors.Length)];
            }

            return new Capybara(color);
        }
    }
}
