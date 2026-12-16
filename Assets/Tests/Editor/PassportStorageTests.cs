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
