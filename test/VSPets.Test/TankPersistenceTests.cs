using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using VSPets.Models;
using VSPets.Pets;
using VSPets.Services;

namespace VSPets.Test;

[TestClass]
public class TankPersistenceTests
{
    // CA-012 / RNF-001: a collection saved before Tank existed (catalog 0-15).
    [TestMethod]
    public void PreTankJson_RestoresOriginalPets()
    {
        const string json = """
            [
                {"Name":"Luna","PetType":0,"Color":4,"Size":26},
                {"Name":"Shelly","PetType":7,"Color":14,"Size":36},
                {"Name":"Rex","PetType":14,"Color":4,"Size":48},
                {"Name":"Coco","PetType":15,"Color":1,"Size":20}
            ]
            """;
        (PetType Type, PetColor Color, PetSize Size, string Name)[] expected =
        [
            (PetType.Cat, PetColor.Orange, PetSize.Small, "Luna"),
            (PetType.Turtle, PetColor.Green, PetSize.Medium, "Shelly"),
            (PetType.Tiger, PetColor.Orange, PetSize.Large, "Rex"),
            (PetType.Capybara, PetColor.White, PetSize.Tiny, "Coco")
        ];

        List<PetData>? data = JsonConvert.DeserializeObject<List<PetData>>(json);
        Assert.IsNotNull(data);
        Assert.HasCount(expected.Length, data);
        for (int i = 0; i < expected.Length; i++)
        {
            using IPet restored = Restore(data[i]);
            Assert.AreEqual(expected[i].Type, restored.PetType);
            Assert.AreEqual(expected[i].Color, restored.Color);
            Assert.AreEqual(expected[i].Size, restored.Size);
            Assert.AreEqual(expected[i].Name, restored.Name);
        }
    }

    // CA-012: wire format and round trip for every Tank color and size.
    [TestMethod]
    [DataRow(PetColor.Green, 14)]
    [DataRow(PetColor.Gray, 3)]
    [DataRow(PetColor.DarkGray, 16)]
    [DataRow(PetColor.Brown, 2)]
    public void MixedCollection_RoundTripsTankAllSizesAndNames(PetColor color, int colorCode)
    {
        using var capybara = new Capybara(PetColor.Gray, "Maple");
        using var tank = new Tank(color, "Sherman");
        tank.Name = "Bolt";
        (PetSize Size, int Code)[] sizes =
            [(PetSize.Tiny, 20), (PetSize.Small, 26), (PetSize.Medium, 36), (PetSize.Large, 48)];

        foreach (var (size, code) in sizes)
        {
            tank.Size = size;
            var pets = new List<PetData> { Snapshot(capybara), Snapshot(tank) };
            string json = JsonConvert.SerializeObject(pets, Formatting.Indented);
            var expected = JArray.Parse($$"""
                [
                    {"Name":"Maple","PetType":15,"Color":3,"Size":26},
                    {"Name":"Bolt","PetType":16,"Color":{{colorCode}},"Size":{{code}}}
                ]
                """);
            Assert.IsTrue(JToken.DeepEquals(expected, JArray.Parse(json)), json);

            List<PetData>? saved = JsonConvert.DeserializeObject<List<PetData>>(json);
            Assert.IsNotNull(saved);
            Assert.HasCount(2, saved);
            using IPet restoredCapybara = Restore(saved[0]);
            using IPet restored = Restore(saved[1]);
            Assert.IsInstanceOfType<Capybara>(restoredCapybara);
            Assert.AreEqual("Maple", restoredCapybara.Name);
            Assert.IsInstanceOfType<Tank>(restored);
            Assert.AreNotEqual(tank.Id, restored.Id);
            Assert.AreEqual("Bolt", restored.Name);
            Assert.AreEqual(color, restored.Color);
            Assert.AreEqual(size, restored.Size);
        }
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
