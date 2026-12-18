using System;
using System.Collections.Generic;
using VSPets.Models;
using VSPets.Pets;
using VSPets.Services;

namespace VSPets.Test;

[TestClass]
public class TankTests
{
    // Approved persisted value after Capybara (15).
    private const PetType TankType = (PetType)16;

    private static readonly PetColor[] _palette = [PetColor.Green, PetColor.Gray, PetColor.DarkGray, PetColor.Brown];

    // CA-001
    [TestMethod]
    public void PetType_Tank_IsRegisteredWithoutRenumbering()
    {
        Assert.AreEqual("Tank", Enum.GetName(typeof(PetType), TankType));
        string[] existing =
        [
            "Cat", "Dog", "Fox", "Bear", "Axolotl", "Clippy", "RubberDuck", "Turtle",
            "Bunny", "Raccoon", "TRex", "Wolf", "Bird", "Fish", "Tiger", "Capybara"
        ];
        for (int value = 0; value < existing.Length; value++)
        {
            Assert.AreEqual(existing[value], Enum.GetName(typeof(PetType), value));
        }
    }

    // CA-002
    [TestMethod]
    [DataRow(PetColor.Green)]
    [DataRow(PetColor.Gray)]
    [DataRow(PetColor.DarkGray)]
    [DataRow(PetColor.Brown)]
    public void CreatePet_Tank_PreservesSelectedColor(PetColor color)
    {
        using IPet pet = PetManager.Instance.CreatePet(TankType, color);

        Assert.IsInstanceOfType<Tank>(pet);
        Assert.AreEqual(TankType, pet.PetType);
        Assert.AreEqual(color, pet.Color);
    }

    // CA-003
    [TestMethod]
    public void CreatePet_Tank_NullColorUsesApprovedPalette()
    {
        for (int i = 0; i < 50; i++)
        {
            using IPet pet = PetManager.Instance.CreatePet(TankType, null);

            Assert.AreEqual(TankType, pet.PetType);
            CollectionAssert.Contains(_palette, pet.Color);
        }
    }

    // CA-004, CA-007
    [TestMethod]
    public void Constructor_UsesSpeciesDefaults()
    {
        using var pet = new Tank();

        Assert.AreEqual(PetColor.Green, pet.Color);
        Assert.AreEqual(PetSize.Small, pet.Size);
        Assert.AreEqual(PetSpeed.Slow, pet.NaturalSpeed);
        Assert.AreEqual("Rolling in!", pet.HelloMessage);
        Assert.AreEqual("🛡️", pet.Emoji);
    }

    // CA-005 (palette order shown by the selector)
    [TestMethod]
    public void GetPossibleColors_ProtectsApprovedPalette()
    {
        using var pet = new Tank();
        PetColor[] colors = pet.GetPossibleColors();

        CollectionAssert.AreEqual(_palette, colors);
        colors[0] = PetColor.Pink;
        CollectionAssert.AreEqual(_palette, pet.GetPossibleColors());
    }

    // CA-006
    [TestMethod]
    public void CreatePet_Tank_UsesApprovedNames()
    {
        string[] names = ["Sherman", "Patton", "Bolt", "Rusty", "Tread", "Diesel", "Brick", "Moss"];
        for (int i = 0; i < 30; i++)
        {
            using IPet pet = PetManager.Instance.CreatePet(TankType, null);
            CollectionAssert.Contains(names, pet.Name);
        }
    }

    [TestMethod]
    public void UpdateAnimation_AdvancesEveryStateWithoutMoving()
    {
        foreach (PetState state in Enum.GetValues(typeof(PetState)))
        {
            using var pet = new Tank();
            pet.SetState(state);
            int initialFrame = pet.CurrentFrame;

            pet.UpdateAnimation(1.0);

            Assert.AreEqual(state, pet.CurrentState);
            Assert.AreNotEqual(initialFrame, pet.CurrentFrame, state.ToString());
            Assert.AreEqual(0.0, pet.X);
        }
    }

    [TestMethod]
    [DataRow(PetState.Walking, 30.0)]
    [DataRow(PetState.Running, 80.0)]
    public void Update_AppliesSlowSpeedWithIndividualVariation(PetState state, double baseSpeed)
    {
        using var pet = new Tank();
        pet.SetPosition(100, 0);
        pet.SetDirection(PetDirection.Right);
        pet.SetState(state);

        const double seconds = 0.1;
        pet.Update(seconds, 500);

        double distance = baseSpeed * 0.6 * seconds;
        Assert.AreEqual(100 + distance, pet.X, distance * 0.2 + 1e-9);
    }

    // CA-011 (model part)
    [TestMethod]
    [DataRow(true, PetState.Happy)]
    [DataRow(false, PetState.Idle)]
    public void ReactToBuild_ShowsSpeechAndCelebratesSuccess(bool success, PetState expected)
    {
        using var pet = new Tank();
        string? message = null;
        pet.Speech += (_, args) => message = args.Message;

        pet.ReactToBuild(success);

        Assert.AreEqual(expected, pet.CurrentState);
        Assert.IsFalse(string.IsNullOrWhiteSpace(message));
    }

    // CA-011 (model part)
    [TestMethod]
    public void Drag_PausesMovementAndReturnsToIdle()
    {
        using var pet = new Tank();
        pet.SetPosition(100, 0);
        pet.SetState(PetState.Walking);
        pet.StartDrag();
        pet.Update(0.5, 500);

        Assert.AreEqual(PetState.Dragging, pet.CurrentState);
        Assert.AreEqual(100.0, pet.X);
        pet.EndDrag();
        Assert.AreEqual(PetState.Idle, pet.CurrentState);
    }

    // CA-013
    [TestMethod]
    public void Update_IdleTankHasNoOrganicMotion()
    {
        bool animations = PetBehaviorSettings.EnableIdleAnimations;
        try
        {
            PetBehaviorSettings.EnableIdleAnimations = true;
            using var pet = new Tank();

            for (int i = 0; i < 100; i++)
            {
                pet.SetState(i % 2 == 0 ? PetState.Idle : PetState.Sleeping);
                pet.Update(0.05, 500);
                Assert.AreEqual(1.0, pet.BreathingScale);
                Assert.AreEqual(0.0, pet.IdleBobOffset);
                Assert.AreEqual(0.0, pet.IdleTiltDegrees);
            }
        }
        finally
        {
            PetBehaviorSettings.EnableIdleAnimations = animations;
        }
    }

    // Shared BasePet change keeps the previous breathing for other species.
    [TestMethod]
    public void Update_OtherSpeciesStillBreathe()
    {
        bool animations = PetBehaviorSettings.EnableIdleAnimations;
        try
        {
            PetBehaviorSettings.EnableIdleAnimations = true;
            using var pet = new Capybara();
            double maxDeviation = 0;

            for (int i = 0; i < 100; i++)
            {
                pet.SetState(PetState.Idle);
                pet.Update(0.05, 500);
                maxDeviation = Math.Max(maxDeviation, Math.Abs(pet.BreathingScale - 1.0));
            }

            Assert.IsGreaterThan(0.02, maxDeviation);
            Assert.IsLessThanOrEqualTo(0.03 + 1e-9, maxDeviation);
        }
        finally
        {
            PetBehaviorSettings.EnableIdleAnimations = animations;
        }
    }

    // CA-013
    [TestMethod]
    public void RandomBehaviors_UseVehicleBehaviorsAndSpeech()
    {
        bool animations = PetBehaviorSettings.EnableIdleAnimations;
        bool behaviors = PetBehaviorSettings.EnableRandomBehaviors;
        try
        {
            PetBehaviorSettings.EnableIdleAnimations = true;
            PetBehaviorSettings.EnableRandomBehaviors = true;
            using var pet = new Tank();
            CollectionAssert.AreEquivalent(
                new[] { "look_around", "engine_rumble", "antenna_wiggle" },
                pet.GetPossibleBehaviors());

            var triggered = new List<string>();
            var speech = new List<string>();
            pet.BehaviorTriggered += (_, args) => triggered.Add(args.Behavior);
            pet.Speech += (_, args) => speech.Add(args.Message);

            // Cover several maximum behavior intervals (15 s each).
            for (int i = 0; i < 1200; i++)
            {
                pet.SetState(PetState.Idle);
                pet.Update(0.1, 500);
            }

            Assert.IsNotEmpty(triggered, "No random behavior was triggered.");
            string[] allowed = ["👀", "💨", "📡"];
            foreach (string message in speech)
            {
                CollectionAssert.Contains(allowed, message);
            }
        }
        finally
        {
            PetBehaviorSettings.EnableIdleAnimations = animations;
            PetBehaviorSettings.EnableRandomBehaviors = behaviors;
        }
    }
}
