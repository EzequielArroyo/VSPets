using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using VSPets.Models;
using VSPets.Pets;
using VSPets.Services;

namespace VSPets.Test;

[TestClass]
public class CapybaraPersistenceTests
{
    // AC-12: fixed JSON values from the pre-Capybara catalog (98922b3).
    [TestMethod]
    [DataRow("""[{"Name":"Legacy","PetType":0,"Color":4,"Size":20}]""", PetType.Cat, PetColor.Orange, PetSize.Tiny)]
    [DataRow("""[{"Name":"Legacy","PetType":1,"Color":8,"Size":26}]""", PetType.Dog, PetColor.Akita, PetSize.Small)]
    [DataRow("""[{"Name":"Legacy","PetType":2,"Color":7,"Size":36}]""", PetType.Fox, PetColor.Red, PetSize.Medium)]
    [DataRow("""[{"Name":"Legacy","PetType":3,"Color":2,"Size":48}]""", PetType.Bear, PetColor.Brown, PetSize.Large)]
    [DataRow("""[{"Name":"Legacy","PetType":4,"Color":9,"Size":20}]""", PetType.Axolotl, PetColor.Pink, PetSize.Tiny)]
    [DataRow("""[{"Name":"Legacy","PetType":5,"Color":13,"Size":26}]""", PetType.Clippy, PetColor.Original, PetSize.Small)]
    [DataRow("""[{"Name":"Legacy","PetType":6,"Color":12,"Size":36}]""", PetType.RubberDuck, PetColor.Yellow, PetSize.Medium)]
    [DataRow("""[{"Name":"Legacy","PetType":7,"Color":14,"Size":48}]""", PetType.Turtle, PetColor.Green, PetSize.Large)]
    [DataRow("""[{"Name":"Legacy","PetType":8,"Color":1,"Size":20}]""", PetType.Bunny, PetColor.White, PetSize.Tiny)]
    [DataRow("""[{"Name":"Legacy","PetType":9,"Color":16,"Size":26}]""", PetType.Raccoon, PetColor.DarkGray, PetSize.Small)]
    [DataRow("""[{"Name":"Legacy","PetType":10,"Color":15,"Size":36}]""", PetType.TRex, PetColor.Purple, PetSize.Medium)]
    [DataRow("""[{"Name":"Legacy","PetType":11,"Color":3,"Size":48}]""", PetType.Wolf, PetColor.Gray, PetSize.Large)]
    [DataRow("""[{"Name":"Legacy","PetType":12,"Color":10,"Size":20}]""", PetType.Bird, PetColor.Blue, PetSize.Tiny)]
    [DataRow("""[{"Name":"Legacy","PetType":13,"Color":11,"Size":26}]""", PetType.Fish, PetColor.Gold, PetSize.Small)]
    [DataRow("""[{"Name":"Legacy","PetType":14,"Color":4,"Size":36}]""", PetType.Tiger, PetColor.Orange, PetSize.Medium)]
    [DataRow("""[{"Name":"Legacy","PetType":0,"Color":0,"Size":48}]""", PetType.Cat, PetColor.Black, PetSize.Large)]
    [DataRow("""[{"Name":"Legacy","PetType":0,"Color":5,"Size":20}]""", PetType.Cat, PetColor.LightBrown, PetSize.Tiny)]
    [DataRow("""[{"Name":"Legacy","PetType":0,"Color":6,"Size":26}]""", PetType.Cat, PetColor.Tuxedo, PetSize.Small)]
    public void LegacyJson_RestoresOriginalPet(string json, PetType type, PetColor color, PetSize size)
    {
        List<PetData>? data = JsonConvert.DeserializeObject<List<PetData>>(json);
        Assert.IsNotNull(data);
        Assert.HasCount(1, data);
        using IPet restored = Restore(data[0]);

        Assert.AreEqual(type, restored.PetType);
        Assert.AreEqual(color, restored.Color);
        Assert.AreEqual(size, restored.Size);
        Assert.AreEqual("Legacy", restored.Name);
    }

    // AC-11: compare the wire format independently of the deserializer.
    [TestMethod]
    [DataRow(PetColor.Brown, 2)]
    [DataRow(PetColor.LightBrown, 5)]
    [DataRow(PetColor.Gray, 3)]
    [DataRow(PetColor.White, 1)]
    public void MixedCollection_RoundTripsAllSizesAndNames(PetColor color, int colorCode)
    {
        using var cat = new Cat(PetColor.Orange, "Luna");
        using var capybara = new Capybara(color, "Coco");
        capybara.Name = "Río";
        (PetSize Size, int Code)[] sizes =
            [(PetSize.Tiny, 20), (PetSize.Small, 26), (PetSize.Medium, 36), (PetSize.Large, 48)];

        foreach (var (size, code) in sizes)
        {
            capybara.Size = size;
            var pets = new List<PetData> { Snapshot(cat), Snapshot(capybara) };
            string json = JsonConvert.SerializeObject(pets, Formatting.Indented);
            var expected = JArray.Parse($$"""
                [
                    {"Name":"Luna","PetType":0,"Color":4,"Size":26},
                    {"Name":"Río","PetType":15,"Color":{{colorCode}},"Size":{{code}}}
                ]
                """);
            Assert.IsTrue(JToken.DeepEquals(expected, JArray.Parse(json)), json);

            List<PetData>? saved = JsonConvert.DeserializeObject<List<PetData>>(json);
            Assert.IsNotNull(saved);
            Assert.HasCount(2, saved);
            using IPet restoredCat = Restore(saved[0]);
            using IPet restored = Restore(saved[1]);
            Assert.IsInstanceOfType<Cat>(restoredCat);
            Assert.AreEqual("Luna", restoredCat.Name);
            Assert.IsInstanceOfType<Capybara>(restored);
            Assert.AreNotEqual(capybara.Id, restored.Id);
            Assert.AreEqual("Río", restored.Name);
            Assert.AreEqual(color, restored.Color);
            Assert.AreEqual(size, restored.Size);
        }
    }

    // AC-14: only the surviving snapshot is serialized after removal.
    [TestMethod]
    public void SnapshotAfterRemoval_RestoresOnlyRemainingPet()
    {
        using var removed = new Capybara(name: "Coco");
        using var remaining = new Capybara(name: "Maple");
        var pets = new List<IPet> { removed, remaining };
        pets.RemoveAll(pet => pet.Id == removed.Id);

        string json = JsonConvert.SerializeObject(pets.ConvertAll(Snapshot), Formatting.Indented);
        List<PetData>? saved = JsonConvert.DeserializeObject<List<PetData>>(json);
        Assert.IsNotNull(saved);
        Assert.HasCount(1, saved);
        using IPet restored = Restore(saved[0]);
        Assert.IsInstanceOfType<Capybara>(restored);
        Assert.AreEqual("Maple", restored.Name);
    }

    private static PetData Snapshot(IPet pet) => new()
    {
        Name = pet.Name,
        PetType = pet.PetType,
        Color = pet.Color,
        Size = pet.Size
    };

    // Mirror the valid-data path of AddPetAsync without starting the VS host.
    private static IPet Restore(PetData data)
    {
        IPet pet = PetManager.Instance.CreatePet(data.PetType, data.Color);
        pet.Name = data.Name;
        pet.Size = data.Size;
        return pet;
    }
}
