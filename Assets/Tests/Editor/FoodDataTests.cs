using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class FoodDataTests
{
    static readonly string[] FoodIds = { "coto", "konro", "jalangkote", "pisang_ijo", "pisang_epe" };
    // silent transition clips (02_Transisi, 00_Transisi): same rule as FoodNarration
    const string SilentClipMarker = "Transisi";

    FoodDatabase database;

    [SetUp]
    public void LoadDatabase()
    {
        database = Resources.Load<FoodDatabase>(FoodDatabase.ResourceName);
        Assert.IsNotNull(database, "FoodDatabase is not in a Resources folder.");
    }

    [Test]
    public void Database_HasFiveFoods()
    {
        Assert.AreEqual(5, database.foods.Count);
    }

    [Test]
    public void Database_HasNoEmptySlot()
    {
        foreach (FoodData food in database.foods)
        {
            Assert.IsNotNull(food, "A slot in FoodDatabase is empty or Missing.");
        }
    }

    [Test]
    public void Database_IdsAreNotEmpty()
    {
        foreach (FoodData food in database.foods)
        {
            Assert.IsFalse(string.IsNullOrWhiteSpace(food.id), $"{food.name} has no id.");
        }
    }

    [Test]
    public void Database_IdsAreUnique()
    {
        var seenIds = new HashSet<string>();

        foreach (FoodData food in database.foods)
        {
            bool isNew = seenIds.Add(food.id);
            Assert.IsTrue(isNew, $"The id '{food.id}' is used more than once.");
        }
    }

    [TestCaseSource(nameof(FoodIds))]
    public void FindById_KnownId_ReturnsThatFood(string id)
    {
        FoodData food = database.FindById(id);

        Assert.IsNotNull(food);
        Assert.AreEqual(id, food.id);
    }

    [Test]
    public void FindById_UnknownId_ReturnsNull()
    {
        Assert.IsNull(database.FindById("rendang"));
    }

    [TestCaseSource(nameof(FoodIds))]
    public void ShortDescription_IsNotEmpty(string id)
    {
        FoodData food = database.FindById(id);

        Assert.IsFalse(string.IsNullOrWhiteSpace(food.shortDescription));
    }

    [TestCaseSource(nameof(FoodIds))]
    public void Ingredients_AreNotEmpty(string id)
    {
        FoodData food = database.FindById(id);

        Assert.IsNotEmpty(food.ingredients);
        foreach (string ingredient in food.ingredients)
        {
            Assert.IsFalse(string.IsNullOrWhiteSpace(ingredient), $"{id} has an empty ingredient.");
        }
    }

    [TestCaseSource(nameof(FoodIds))]
    public void Thumbnail_IsAssigned(string id)
    {
        FoodData food = database.FindById(id);

        Assert.IsNotNull(food.thumbnail, $"{id} has no thumbnail.");
    }

    [TestCaseSource(nameof(FoodIds))]
    public void Steps_HaveCaptionExceptTransition(string id)
    {
        FoodData food = database.FindById(id);

        foreach (FoodStep step in food.steps)
        {
            if (step.clipName.Contains(SilentClipMarker))
            {
                continue;
            }

            Assert.IsFalse(string.IsNullOrWhiteSpace(step.caption), $"{id} step {step.clipName} has no caption.");
        }
    }

    [TestCaseSource(nameof(FoodIds))]
    public void View3DScene_IsEnabledInBuildSettings(string id)
    {
        FoodData food = database.FindById(id);
        bool sceneFound = false;

        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            string sceneName = Path.GetFileNameWithoutExtension(scene.path);
            if (scene.enabled && sceneName == food.view3DSceneName)
            {
                sceneFound = true;
            }
        }

        Assert.IsTrue(sceneFound, $"Scene '{food.view3DSceneName}' is not enabled in Build Settings.");
    }

    [Test]
    public void GetCaption_KonroKluwak_ReturnsKluwakCaption()
    {
        FoodData konro = database.FindById("konro");

        Assert.AreEqual("Kuah hitamnya berasal dari kluwak.", konro.GetCaption("03_Kluwak"));
    }

    [Test]
    public void GetCaption_UnknownClip_ReturnsEmptyString()
    {
        FoodData konro = database.FindById("konro");

        Assert.AreEqual(string.Empty, konro.GetCaption("99_Tidak_Ada"));
    }
}
