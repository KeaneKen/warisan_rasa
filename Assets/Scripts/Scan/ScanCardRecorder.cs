using UnityEngine;
using Vuforia;

// Put this on a Vuforia ImageTarget. It saves the scan history when the camera detects the card.
// It does not replace DefaultObserverEventHandler, which still calls FoodPlayer.Play and FoodPlayer.Pause.
public class ScanCardRecorder : MonoBehaviour
{
    [Tooltip("Same id as in FoodData, for example coto, konro, jalangkote, pisang_ijo, pisang_epe.")]
    public string foodId;

    ObserverBehaviour observer;
    bool canRecord;

    void Awake()
    {
        observer = GetComponent<ObserverBehaviour>();

        if (observer == null)
        {
            Debug.LogWarning($"ScanCardRecorder on '{name}' needs a Vuforia ImageTarget on the same GameObject. Scans are not saved.", this);
            return;
        }

        FoodDatabase database = Resources.Load<FoodDatabase>(FoodDatabase.ResourceName);
        string foodIdProblem = FindFoodIdProblem(foodId, database);

        if (foodIdProblem != string.Empty)
        {
            Debug.LogWarning($"ScanCardRecorder on '{name}': {foodIdProblem} Scans are not saved.", this);
            return;
        }

        canRecord = true;
    }

    void OnEnable()
    {
        if (!canRecord)
        {
            return;
        }

        observer.OnTargetStatusChanged += HandleTargetStatusChanged;

        // The event fires only when the status changes, so check the status that the target has now.
        HandleTargetStatusChanged(observer, observer.TargetStatus);
    }

    void OnDisable()
    {
        if (!canRecord || observer == null)
        {
            return;
        }

        observer.OnTargetStatusChanged -= HandleTargetStatusChanged;
    }

    void HandleTargetStatusChanged(ObserverBehaviour changedObserver, TargetStatus targetStatus)
    {
        if (!IsDetected(targetStatus.Status))
        {
            return;
        }

        if (PassportStorage.HasScanned(foodId))
        {
            return;
        }

        PassportStorage.MarkAsScanned(foodId);
    }

    // Same rule as StatusFilter "Tracked_ExtendedTracked" on the ImageTargets in ARScan.unity.
    static bool IsDetected(Status status)
    {
        return status == Status.TRACKED || status == Status.EXTENDED_TRACKED;
    }

    // Returns an empty string when the id is valid. Otherwise returns the reason.
    public static string FindFoodIdProblem(string foodId, FoodDatabase database)
    {
        if (string.IsNullOrWhiteSpace(foodId))
        {
            return "foodId is empty. Fill it in the Inspector.";
        }

        if (database == null)
        {
            return $"FoodDatabase was not found in Resources/{FoodDatabase.ResourceName}.";
        }

        if (database.FindById(foodId) == null)
        {
            return $"foodId '{foodId}' is not in FoodDatabase.";
        }

        return string.Empty;
    }
}
