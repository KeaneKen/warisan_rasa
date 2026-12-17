using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Warisan Rasa/Food Data")]
public class FoodData : ScriptableObject
{
    public string id;
    public string displayName;
    public string shortDescription;
    public Sprite thumbnail;
    public List<string> ingredients = new List<string>();
    public List<FoodStep> steps = new List<FoodStep>();
    public string view3DSceneName;

    public string GetCaption(string clipName)
    {
        foreach (FoodStep step in steps)
        {
            if (step.clipName == clipName)
            {
                return step.caption;
            }
        }

        return string.Empty;
    }
}
