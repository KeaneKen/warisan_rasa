using System.Collections.Generic;
using UnityEngine;

public static class PassportStorage
{
    const string KeyPrefix = "paspor.";
    const int Eaten = 1;

    public static bool HasEaten(string id)
    {
        return PlayerPrefs.GetInt(KeyPrefix + id, 0) == Eaten;
    }

    public static void MarkAsEaten(string id)
    {
        PlayerPrefs.SetInt(KeyPrefix + id, Eaten);
        PlayerPrefs.Save();
    }

    // Deletes only passport keys. PlayerPrefs.DeleteAll would also delete settings that are not part of the passport.
    public static void ResetAll()
    {
        FoodDatabase database = Resources.Load<FoodDatabase>(FoodDatabase.ResourceName);

        foreach (FoodData food in database.foods)
        {
            PlayerPrefs.DeleteKey(KeyPrefix + food.id);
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
