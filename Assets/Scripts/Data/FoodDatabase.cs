using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Warisan Rasa/Food Database")]
public class FoodDatabase : ScriptableObject
{
    public const string ResourceName = "FoodDatabase";

    public List<FoodData> foods = new List<FoodData>();

    public FoodData FindById(string id)
    {
        foreach (FoodData food in foods)
        {
            if (food.id == id)
            {
                return food;
            }
        }

        return null;
    }
}
