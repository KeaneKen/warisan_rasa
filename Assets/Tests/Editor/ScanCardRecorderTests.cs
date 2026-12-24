using NUnit.Framework;
using UnityEngine;

public class ScanCardRecorderTests
{
    FoodDatabase database;

    [SetUp]
    public void LoadDatabase()
    {
        database = Resources.Load<FoodDatabase>(FoodDatabase.ResourceName);
    }

    [Test]
    public void FindFoodIdProblem_IdInDatabase_IsEmpty()
    {
        Assert.AreEqual(string.Empty, ScanCardRecorder.FindFoodIdProblem("coto", database));
    }

    [Test]
    public void FindFoodIdProblem_EveryDatabaseId_IsEmpty()
    {
        foreach (FoodData food in database.foods)
        {
            Assert.AreEqual(string.Empty, ScanCardRecorder.FindFoodIdProblem(food.id, database), food.id);
        }
    }

    [Test]
    public void FindFoodIdProblem_EmptyId_ReportsEmpty()
    {
        StringAssert.Contains("empty", ScanCardRecorder.FindFoodIdProblem("", database));
        StringAssert.Contains("empty", ScanCardRecorder.FindFoodIdProblem(null, database));
        StringAssert.Contains("empty", ScanCardRecorder.FindFoodIdProblem("   ", database));
    }

    [Test]
    public void FindFoodIdProblem_UnknownId_ReportsNotInDatabase()
    {
        StringAssert.Contains("not in FoodDatabase", ScanCardRecorder.FindFoodIdProblem("nasi_kuning", database));
    }

    [Test]
    public void FindFoodIdProblem_WrongCase_ReportsNotInDatabase()
    {
        StringAssert.Contains("not in FoodDatabase", ScanCardRecorder.FindFoodIdProblem("Coto", database));
    }

    [Test]
    public void FindFoodIdProblem_NoDatabase_ReportsMissingDatabase()
    {
        StringAssert.Contains("FoodDatabase was not found", ScanCardRecorder.FindFoodIdProblem("coto", null));
    }
}
