using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class PassportStorageTests
{
    const string KeyPrefix = "paspor.";
    const string ScanKeyPrefix = "scan.";
    const string DateKeySuffix = ".tanggal";

    FoodDatabase database;
    readonly Dictionary<string, int> savedValues = new Dictionary<string, int>();
    readonly Dictionary<string, string> savedDates = new Dictionary<string, string>();

    static string DateKey(string id)
    {
        return KeyPrefix + id + DateKeySuffix;
    }

    static string ScanKey(string id)
    {
        return ScanKeyPrefix + id;
    }

    static string ScanDateKey(string id)
    {
        return ScanKeyPrefix + id + DateKeySuffix;
    }

    static string[] StatusKeysOf(string id)
    {
        return new[] { KeyPrefix + id, ScanKey(id) };
    }

    static string[] DateKeysOf(string id)
    {
        return new[] { DateKey(id), ScanDateKey(id) };
    }

    [SetUp]
    public void SaveAndClearPassport()
    {
        database = Resources.Load<FoodDatabase>(FoodDatabase.ResourceName);
        savedValues.Clear();
        savedDates.Clear();

        foreach (FoodData food in database.foods)
        {
            foreach (string key in StatusKeysOf(food.id))
            {
                if (PlayerPrefs.HasKey(key))
                {
                    savedValues[key] = PlayerPrefs.GetInt(key);
                }
                PlayerPrefs.DeleteKey(key);
            }

            foreach (string dateKey in DateKeysOf(food.id))
            {
                if (PlayerPrefs.HasKey(dateKey))
                {
                    savedDates[dateKey] = PlayerPrefs.GetString(dateKey);
                }
                PlayerPrefs.DeleteKey(dateKey);
            }
        }
    }

    [TearDown]
    public void RestorePassport()
    {
        foreach (FoodData food in database.foods)
        {
            foreach (string key in StatusKeysOf(food.id))
            {
                PlayerPrefs.DeleteKey(key);
                if (savedValues.TryGetValue(key, out int savedValue))
                {
                    PlayerPrefs.SetInt(key, savedValue);
                }
            }

            foreach (string dateKey in DateKeysOf(food.id))
            {
                PlayerPrefs.DeleteKey(dateKey);
                if (savedDates.TryGetValue(dateKey, out string savedDate))
                {
                    PlayerPrefs.SetString(dateKey, savedDate);
                }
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

    [Test]
    public void MarkAsEaten_SavesTodayAsEatenDate()
    {
        PassportStorage.MarkAsEaten("coto");

        Assert.AreEqual(DateTime.Today.ToString("yyyy-MM-dd"), PlayerPrefs.GetString(DateKey("coto")));
        Assert.AreEqual(DateTime.Today, PassportStorage.GetEatenDate("coto"));
    }

    [Test]
    public void MarkAsEaten_CalledAgain_KeepsFirstDate()
    {
        PassportStorage.MarkAsEaten("coto");
        PlayerPrefs.SetString(DateKey("coto"), "2026-08-17");

        PassportStorage.MarkAsEaten("coto");

        Assert.AreEqual(new DateTime(2026, 8, 17), PassportStorage.GetEatenDate("coto"));
    }

    [Test]
    public void GetEatenDate_NotEaten_IsNull()
    {
        Assert.IsNull(PassportStorage.GetEatenDate("coto"));
        Assert.AreEqual(string.Empty, PassportStorage.GetEatenDateText("coto"));
    }

    [Test]
    public void GetEatenDate_OldDataWithoutDate_IsNull()
    {
        PlayerPrefs.SetInt(KeyPrefix + "coto", 1);

        Assert.IsTrue(PassportStorage.HasEaten("coto"));
        Assert.IsNull(PassportStorage.GetEatenDate("coto"));
        Assert.AreEqual(string.Empty, PassportStorage.GetEatenDateText("coto"));
    }

    [Test]
    public void GetEatenDateText_UsesIndonesianMonthName()
    {
        PlayerPrefs.SetInt(KeyPrefix + "coto", 1);
        PlayerPrefs.SetString(DateKey("coto"), "2026-12-17");

        Assert.AreEqual("17 Desember 2026", PassportStorage.GetEatenDateText("coto"));
    }

    [Test]
    public void GetEatenDateText_January_HasNoLeadingZero()
    {
        PlayerPrefs.SetInt(KeyPrefix + "coto", 1);
        PlayerPrefs.SetString(DateKey("coto"), "2027-01-05");

        Assert.AreEqual("5 Januari 2027", PassportStorage.GetEatenDateText("coto"));
    }

    [Test]
    public void UnmarkAsEaten_RemovesStatusAndDate()
    {
        PassportStorage.MarkAsEaten("coto");
        PassportStorage.MarkAsEaten("konro");

        PassportStorage.UnmarkAsEaten("coto");

        Assert.IsFalse(PassportStorage.HasEaten("coto"));
        Assert.IsNull(PassportStorage.GetEatenDate("coto"));
        Assert.IsFalse(PlayerPrefs.HasKey(DateKey("coto")));
        Assert.AreEqual(1, PassportStorage.CountEaten(database));
    }

    [Test]
    public void UnmarkAsEaten_ThenMarkAgain_SavesTodayAsNewDate()
    {
        PassportStorage.MarkAsEaten("coto");
        PlayerPrefs.SetString(DateKey("coto"), "2026-08-17");

        PassportStorage.UnmarkAsEaten("coto");
        PassportStorage.MarkAsEaten("coto");

        Assert.AreEqual(DateTime.Today, PassportStorage.GetEatenDate("coto"));
    }

    [Test]
    public void ResetAll_DeletesEatenDates()
    {
        foreach (FoodData food in database.foods)
        {
            PassportStorage.MarkAsEaten(food.id);
        }

        PassportStorage.ResetAll();

        foreach (FoodData food in database.foods)
        {
            Assert.IsFalse(PlayerPrefs.HasKey(DateKey(food.id)), $"{food.id} still has an eaten date.");
            Assert.IsNull(PassportStorage.GetEatenDate(food.id));
        }
    }

    [Test]
    public void HasScanned_BeforeMarking_IsFalse()
    {
        Assert.IsFalse(PassportStorage.HasScanned("coto"));
    }

    [Test]
    public void MarkAsScanned_ThenHasScanned_IsTrue()
    {
        PassportStorage.MarkAsScanned("coto");

        Assert.IsTrue(PassportStorage.HasScanned("coto"));
    }

    [Test]
    public void MarkAsScanned_DoesNotMarkAsEaten()
    {
        PassportStorage.MarkAsScanned("coto");

        Assert.IsFalse(PassportStorage.HasEaten("coto"));
        Assert.IsFalse(PlayerPrefs.HasKey(KeyPrefix + "coto"));
        Assert.IsFalse(PlayerPrefs.HasKey(DateKey("coto")));
    }

    [Test]
    public void MarkAsEaten_DoesNotMarkAsScanned()
    {
        PassportStorage.MarkAsEaten("coto");

        Assert.IsFalse(PassportStorage.HasScanned("coto"));
    }

    [Test]
    public void MarkAsScanned_SavesTodayAsScanDate()
    {
        PassportStorage.MarkAsScanned("coto");

        Assert.AreEqual(DateTime.Today.ToString("yyyy-MM-dd"), PlayerPrefs.GetString(ScanDateKey("coto")));
    }

    [Test]
    public void MarkAsScanned_CalledAgain_KeepsFirstDate()
    {
        PassportStorage.MarkAsScanned("coto");
        PlayerPrefs.SetString(ScanDateKey("coto"), "2026-08-17");

        PassportStorage.MarkAsScanned("coto");

        Assert.AreEqual("2026-08-17", PlayerPrefs.GetString(ScanDateKey("coto")));
    }

    [Test]
    public void CountScanned_CountsOnlyScannedFoods()
    {
        PassportStorage.MarkAsScanned("coto");
        PassportStorage.MarkAsScanned("konro");
        PassportStorage.MarkAsEaten("jalangkote");

        Assert.AreEqual(2, PassportStorage.CountScanned(database));
    }

    [Test]
    public void GetScannedFoods_NothingScanned_IsEmpty()
    {
        List<FoodData> scannedFoods = PassportStorage.GetScannedFoods(database);

        Assert.AreEqual(0, scannedFoods.Count);
    }

    [Test]
    public void GetScannedFoods_FollowsDatabaseOrder_NotScanOrder()
    {
        for (int index = database.foods.Count - 1; index >= 0; index--)
        {
            PassportStorage.MarkAsScanned(database.foods[index].id);
        }

        List<FoodData> scannedFoods = PassportStorage.GetScannedFoods(database);

        CollectionAssert.AreEqual(database.foods, scannedFoods);
    }

    [Test]
    public void ResetAll_DeletesScanStatusAndDates()
    {
        foreach (FoodData food in database.foods)
        {
            PassportStorage.MarkAsScanned(food.id);
        }

        PassportStorage.ResetAll();

        foreach (FoodData food in database.foods)
        {
            Assert.IsFalse(PassportStorage.HasScanned(food.id), $"{food.id} is still marked as scanned.");
            Assert.IsFalse(PlayerPrefs.HasKey(ScanDateKey(food.id)), $"{food.id} still has a scan date.");
        }
    }
}
