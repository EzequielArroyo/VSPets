using System;
using VSPets.Models;

namespace VSPets.Pets
{
    /// <summary>
    /// Tank pet - a small armored vehicle rolling along the status bar.
    /// </summary>
    public class Tank : BasePet
    {
        private static readonly string[] _names =
        [
            "Sherman", "Patton", "Bolt", "Rusty", "Tread", "Diesel", "Brick", "Moss"
        ];

        private static readonly PetColor[] _colors =
            [PetColor.Green, PetColor.Gray, PetColor.DarkGray, PetColor.Brown];

        private static readonly string[] _behaviors = ["look_around", "engine_rumble", "antenna_wiggle"];

        private static readonly Random _random = new();

        public Tank(PetColor color = PetColor.Green, string name = null)
            : base(color, name)
        {
        }

        public override PetType PetType => PetType.Tank;
        public override string HelloMessage => "Rolling in!";
        public override string Emoji => "🛡️";
        public override PetSpeed NaturalSpeed => PetSpeed.Slow;

        /// <summary>
        /// A rigid vehicle has no organic idle motion.
        /// </summary>
        public override double IdleBobAmplitudePixels => 0;

        public override double IdleTiltAmplitudeDegrees => 0;

        protected override double BreathingAmplitude => 0;

        public override PetColor[] GetPossibleColors() => [.. _colors];

        public override string[] GetPossibleBehaviors() => [.. _behaviors];

        protected override int GetBehaviorDuration(string behavior)
        {
            return behavior switch
            {
                "engine_rumble" => 1200,
                "antenna_wiggle" => 800,
                _ => base.GetBehaviorDuration(behavior)
            };
        }

        protected override string GetBehaviorSpeech(string behavior)
        {
            return behavior switch
            {
                "look_around" => "👀",
                "engine_rumble" => "💨",
                "antenna_wiggle" => "📡",
                _ => null
            };
        }

        protected override string GenerateDefaultName()
        {
            lock (_random)
            {
                return _names[_random.Next(_names.Length)];
            }
        }

        public static Tank CreateRandom()
        {
            PetColor color;
            lock (_random)
            {
                color = _colors[_random.Next(_colors.Length)];
            }

            return new Tank(color);
        }
    }
}
