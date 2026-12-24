using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class BackToMenuTests
{
    GameObject menuButton;
    BackToMenu backToMenu;

    [SetUp]
    public void CreateBackToMenu()
    {
        menuButton = new GameObject("BackButton");
        backToMenu = menuButton.AddComponent<BackToMenu>();
    }

    [TearDown]
    public void DestroyBackToMenu()
    {
        Object.DestroyImmediate(menuButton);
    }

    [Test]
    public void MenuSceneName_Default_IsMainAppUI()
    {
        Assert.AreEqual("MainAppUI", backToMenu.menuSceneName);
    }

    [Test]
    public void GoBackToMenu_SceneNotInBuildSettings_LogsWarning()
    {
        backToMenu.menuSceneName = "SceneThatDoesNotExist";

        backToMenu.GoBackToMenu();

        LogAssert.Expect(LogType.Warning, new Regex("'SceneThatDoesNotExist' is not in the Build Settings"));
    }

    [Test]
    public void GoBackToMenu_EmptySceneName_LogsWarning()
    {
        backToMenu.menuSceneName = "";

        backToMenu.GoBackToMenu();

        LogAssert.Expect(LogType.Warning, new Regex("menuSceneName is empty"));
    }
}
