using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public static class PassportStorage
{
    const string KeyPrefix = "paspor.";
    const string DateKeySuffix = ".tanggal";
    const string StoredDateFormat = "yyyy-MM-dd";
    const int Eaten = 1;

    // CultureInfo("id-ID") is not used. Android IL2CPP builds may not have every culture.
    static readonly string[] IndonesianMonthNames =
    {
        "Januari", "Februari", "Maret", "April", "Mei", "Juni",
        "Juli", "Agustus", "September", "Oktober", "November", "Desember"
    };

    static string StatusKey(string id)
    {
        return KeyPrefix + id;
    }

    static string DateKey(string id)
    {
        return KeyPrefix + id + DateKeySuffix;
    }

    public static bool HasEaten(string id)
    {
        return PlayerPrefs.GetInt(StatusKey(id), 0) == Eaten;
    }

    // The first date stays. Calling this again on a later day does not change it.
    public static void MarkAsEaten(string id)
    {
        PlayerPrefs.SetInt(StatusKey(id), Eaten);

        if (!PlayerPrefs.HasKey(DateKey(id)))
        {
            string today = DateTime.Today.ToString(StoredDateFormat, CultureInfo.InvariantCulture);
            PlayerPrefs.SetString(DateKey(id), today);
        }

        PlayerPrefs.Save();
    }

    // Deletes the date too, so the next MarkAsEaten saves a new date.
    public static void UnmarkAsEaten(string id)
    {
        PlayerPrefs.DeleteKey(StatusKey(id));
        PlayerPrefs.DeleteKey(DateKey(id));
        PlayerPrefs.Save();
    }

    // Returns null for a food that is not eaten, and for old data that has no date.
    public static DateTime? GetEatenDate(string id)
    {
        if (!HasEaten(id))
        {
            return null;
        }

        string storedDate = PlayerPrefs.GetString(DateKey(id), string.Empty);
        bool isValidDate = DateTime.TryParseExact(
            storedDate, StoredDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime eatenDate);

        if (!isValidDate)
        {
            return null;
        }

        return eatenDate;
    }

    // Example: "17 Desember 2026". Returns an empty string when there is no date.
    public static string GetEatenDateText(string id)
    {
        DateTime? eatenDate = GetEatenDate(id);

        if (eatenDate == null)
        {
            return string.Empty;
        }

        DateTime date = eatenDate.Value;
        string monthName = IndonesianMonthNames[date.Month - 1];
        return $"{date.Day} {monthName} {date.Year}";
    }

    // Deletes only passport keys. PlayerPrefs.DeleteAll would also delete settings that are not part of the passport.
    public static void ResetAll()
    {
        FoodDatabase database = Resources.Load<FoodDatabase>(FoodDatabase.ResourceName);

        foreach (FoodData food in database.foods)
        {
            PlayerPrefs.DeleteKey(StatusKey(food.id));
            PlayerPrefs.DeleteKey(DateKey(food.id));
        }

        PlayerPrefs.Save();
    }

    public static int CountEaten(FoodDatabase database)
    {
        int count = 0;

        foreach (FoodData food in database.foods)
        {
            if (HasEaten(food.id))
            {
                count++;
            }
        }

        return count;
    }

    public static List<FoodData> GetEatenFoods(FoodDatabase database)
    {
        List<FoodData> eatenFoods = new List<FoodData>();

        foreach (FoodData food in database.foods)
        {
            if (HasEaten(food.id))
            {
                eatenFoods.Add(food);
            }
        }

        return eatenFoods;
    }
}
