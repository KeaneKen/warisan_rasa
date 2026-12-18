using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class PassportStorageTests
{
    const string KeyPrefix = "paspor.";

    FoodDatabase database;
    readonly Dictionary<string, int> savedValues = new Dictionary<string, int>();

    [SetUp]
    public void SaveAndClearPassport()
    {
        database = Resources.Load<FoodDatabase>(FoodDatabase.ResourceName);
        savedValues.Clear();

        foreach (FoodData food in database.foods)
        {
            string key = KeyPrefix + food.id;
            if (PlayerPrefs.HasKey(key))
            {
                savedValues[key] = PlayerPrefs.GetInt(key);
            }
            PlayerPrefs.DeleteKey(key);
        }
    }

    [TearDown]
    public void RestorePassport()
    {
        foreach (FoodData food in database.foods)
        {
            string key = KeyPrefix + food.id;
            PlayerPrefs.DeleteKey(key);
            if (savedValues.TryGetValue(key, out int savedValue))
            {
                PlayerPrefs.SetInt(key, savedValue);
            }
        }

        PlayerPrefs.Save();
    }

    [Test]
    public void HasEaten_BeforeMarking_IsFalse()
    {
        Assert.IsFalse(PassportStorage.HasEaten("coto"));
    }

    [Test]
    public void MarkAsEaten_ThenHasEaten_IsTrue()
    {
        PassportStorage.MarkAsEaten("coto");

        Assert.IsTrue(PassportStorage.HasEaten("coto"));
    }

    [Test]
    public void CountEaten_CountsOnlyMarkedFoods()
    {
        PassportStorage.MarkAsEaten("coto");
        PassportStorage.MarkAsEaten("konro");

        Assert.AreEqual(2, PassportStorage.CountEaten(database));
    }

    [Test]
    public void GetEatenFoods_NothingEaten_IsEmpty()
    {
        List<FoodData> eatenFoods = PassportStorage.GetEatenFoods(database);

        Assert.AreEqual(0, eatenFoods.Count);
    }

    [Test]
    public void GetEatenFoods_SomeEaten_ReturnsOnlyThoseFoods()
    {
        PassportStorage.MarkAsEaten("coto");
        PassportStorage.MarkAsEaten("pisang_ijo");

        List<FoodData> eatenFoods = PassportStorage.GetEatenFoods(database);

        Assert.AreEqual(2, eatenFoods.Count);
        Assert.AreEqual("coto", eatenFoods[0].id);
        Assert.AreEqual("pisang_ijo", eatenFoods[1].id);
    }

    [Test]
    public void GetEatenFoods_AllEaten_ReturnsEveryFood()
    {
        foreach (FoodData food in database.foods)
        {
            PassportStorage.MarkAsEaten(food.id);
        }

        List<FoodData> eatenFoods = PassportStorage.GetEatenFoods(database);

        Assert.AreEqual(database.foods.Count, eatenFoods.Count);
    }

    [Test]
    public void GetEatenFoods_FollowsDatabaseOrder_NotMarkingOrder()
    {
        for (int index = database.foods.Count - 1; index >= 0; index--)
        {
            PassportStorage.MarkAsEaten(database.foods[index].id);
        }

        List<FoodData> eatenFoods = PassportStorage.GetEatenFoods(database);

        CollectionAssert.AreEqual(database.foods, eatenFoods);
    }

    [Test]
    public void ResetAll_MakesEveryFoodNotEaten()
    {
        foreach (FoodData food in database.foods)
        {
            PassportStorage.MarkAsEaten(food.id);
        }

        PassportStorage.ResetAll();

        foreach (FoodData food in database.foods)
        {
            Assert.IsFalse(PassportStorage.HasEaten(food.id), $"{food.id} is still marked as eaten.");
        }
    }
}
