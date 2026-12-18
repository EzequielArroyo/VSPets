using System;
using VSPets.Models;
using VSPets.Pets;
using VSPets.Services;

namespace VSPets.Test;

[TestClass]
public class CapybaraTests
{
    // Approved persisted value after Tiger (14).
    private const PetType CapybaraType = (PetType)15;

    // AC-01
    [TestMethod]
    public void PetType_Capybara_IsRegistered()
    {
        Assert.AreEqual("Capybara", Enum.GetName(typeof(PetType), CapybaraType));
    }

    // AC-02
    [TestMethod]
    [DataRow(PetColor.Brown)]
    [DataRow(PetColor.LightBrown)]
    [DataRow(PetColor.Gray)]
    [DataRow(PetColor.White)]
    public void CreatePet_Capybara_PreservesSelectedColor(PetColor color)
    {
        using IPet pet = PetManager.Instance.CreatePet(CapybaraType, color);

        Assert.AreEqual(CapybaraType, pet.PetType);
        Assert.AreEqual(color, pet.Color);
    }

    // AC-03
    [TestMethod]
    public void CreatePet_Capybara_NullColorUsesApprovedPalette()
    {
        using IPet pet = PetManager.Instance.CreatePet(CapybaraType, null);

        Assert.AreEqual(CapybaraType, pet.PetType);
        Assert.IsTrue(pet.Color is PetColor.Brown or PetColor.LightBrown or PetColor.Gray or PetColor.White);
    }

    [TestMethod]
    [DataRow(PetColor.Gray)]
    [DataRow(null)]
    public void CreatePet_ReturnsCapybaraWithApprovedName(PetColor? color)
    {
        using IPet pet = PetManager.Instance.CreatePet(PetType.Capybara, color);

        Assert.IsInstanceOfType<Capybara>(pet);
        string[] names = ["Coco", "Mocha", "Pebble", "Willow", "Rio", "Hazel", "Maple", "Puddle"];
        CollectionAssert.Contains(names, pet.Name);
    }

    [TestMethod]
    public void Constructor_UsesSpeciesDefaults()
    {
        using var pet = new Capybara();

        Assert.AreEqual(PetColor.Brown, pet.Color);
        Assert.AreEqual(PetSize.Small, pet.Size);
        Assert.AreEqual(PetSpeed.Slow, pet.NaturalSpeed);
        Assert.AreEqual("Hello!", pet.HelloMessage);
        Assert.AreEqual("🐾", pet.Emoji);
    }

    [TestMethod]
    public void GetPossibleColors_ProtectsApprovedPalette()
    {
        using var pet = new Capybara();
        PetColor[] expected = [PetColor.Brown, PetColor.LightBrown, PetColor.Gray, PetColor.White];
        PetColor[] colors = pet.GetPossibleColors();

        CollectionAssert.AreEqual(expected, colors);
        colors[0] = PetColor.Pink;
        CollectionAssert.AreEqual(expected, pet.GetPossibleColors());
    }

    [TestMethod]
    public void Rename_DoesNotAffectAnotherPetWithSameName()
    {
        using var first = new Capybara(name: "Pixel");
        using var second = new Capybara(name: "Pixel");

        Assert.AreNotEqual(first.Id, second.Id);
        Assert.AreEqual("Pixel", first.Name);
        first.Name = "Debug";
        Assert.AreEqual("Debug", first.Name);
        Assert.AreEqual("Pixel", second.Name);
    }

    [TestMethod]
    public void Size_CanBeChangedToEachSupportedSize()
    {
        using var pet = new Capybara();
        foreach (PetSize size in Enum.GetValues(typeof(PetSize)))
        {
            pet.Size = size;
            Assert.AreEqual(size, pet.Size);
        }
    }

    [TestMethod]
    [DataRow(PetState.Walking, 30.0)]
    [DataRow(PetState.Running, 80.0)]
    public void Update_AppliesSlowSpeedWithIndividualVariation(PetState state, double baseSpeed)
    {
        using var pet = new Capybara();
        pet.SetPosition(100, 0);
        pet.SetDirection(PetDirection.Right);
        pet.SetState(state);

        const double seconds = 0.1;
        pet.Update(seconds, 500);

        // The standalone test host uses the normal global speed factor.
        double distance = baseSpeed * 0.6 * seconds;
        Assert.AreEqual(100 + distance, pet.X, distance * 0.2 + 1e-9);
    }

    [TestMethod]
    public void UpdateAnimation_AdvancesEveryStateWithoutMoving()
    {
        foreach (PetState state in Enum.GetValues(typeof(PetState)))
        {
            using var pet = new Capybara();
            pet.SetState(state);
            int initialFrame = pet.CurrentFrame;

            pet.UpdateAnimation(1.0);

            Assert.AreEqual(state, pet.CurrentState);
            Assert.AreNotEqual(initialFrame, pet.CurrentFrame, state.ToString());
            Assert.AreEqual(0.0, pet.X);
        }
    }

    [TestMethod]
    public void Drag_PausesMovementAndReturnsToIdle()
    {
        using var pet = new Capybara();
        pet.SetPosition(100, 0);
        pet.SetState(PetState.Walking);
        pet.StartDrag();
        pet.Update(0.5, 500);

        Assert.AreEqual(PetState.Dragging, pet.CurrentState);
        Assert.AreEqual(100.0, pet.X);
        pet.EndDrag();
        Assert.IsFalse(pet.IsDragging);
        Assert.AreEqual(PetState.Idle, pet.CurrentState);
    }

    [TestMethod]
    [DataRow(true, PetState.Happy)]
    [DataRow(false, PetState.Idle)]
    public void ReactToBuild_ShowsSpeechAndCelebratesSuccess(bool success, PetState expected)
    {
        using var pet = new Capybara();
        string? message = null;
        pet.Speech += (_, args) => message = args.Message;

        pet.ReactToBuild(success);

        Assert.AreEqual(expected, pet.CurrentState);
        Assert.IsFalse(string.IsNullOrWhiteSpace(message));
    }

    [TestMethod]
    public void Update_RespectsDisabledIdleAnimationsAndRandomBehaviors()
    {
        bool animations = PetBehaviorSettings.EnableIdleAnimations;
        bool behaviors = PetBehaviorSettings.EnableRandomBehaviors;
        try
        {
            using var pet = new Capybara();
            int triggered = 0;
            pet.BehaviorTriggered += (_, _) => triggered++;
            PetBehaviorSettings.EnableIdleAnimations = false;
            PetBehaviorSettings.EnableRandomBehaviors = false;

            // Keep the pet idle beyond the maximum 15-second behavior interval.
            for (int i = 0; i < 160; i++)
            {
                pet.SetState(PetState.Idle);
                pet.Update(0.1, 500);
                Assert.AreEqual(1.0, pet.BreathingScale);
                Assert.AreEqual(0.0, pet.IdleBobOffset);
                Assert.AreEqual(0.0, pet.IdleTiltDegrees);
            }

            Assert.AreEqual(0, triggered);
            Assert.IsNull(pet.CurrentBehavior);
        }
        finally
        {
            PetBehaviorSettings.EnableIdleAnimations = animations;
            PetBehaviorSettings.EnableRandomBehaviors = behaviors;
        }
    }
}
