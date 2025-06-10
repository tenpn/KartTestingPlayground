using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;
using System;
using System.Linq;
using gdio.common.objects;
using gdio.unity_utr_api;
using KartGame.KartSystems;
using UnityEngine;
using LogLevel = gdio.common.objects.LogLevel;
using LogType = UnityEngine.LogType;
using Object = UnityEngine.Object;
using Quaternion = UnityEngine.Quaternion;

[TestFixture]
public class LevelSmokeTests
{
    private CoApiClient m_client;
    private bool m_isLogClean;
    
    [OneTimeSetUp]
    public void OneTimeSetup()
    {
        Time.captureFramerate = 60;
        m_client = new CoApiClient();
        m_client.LoggedMessage += (obj, logEvent) =>
        {
            var unityObj = obj as UnityEngine.Object;
            switch (logEvent.Level)
            {
                case LogLevel.ERROR:
                    Debug.LogError(logEvent.Message, unityObj);
                    break;
                case LogLevel.WARN:
                    Debug.LogWarning(logEvent.Message, unityObj);
                    break;
                case LogLevel.INFO:
                case LogLevel.DEBUG:
                case LogLevel.TRACE:
                    //Debug.Log(logEvent.Message, unityObj);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        };
        Application.logMessageReceived += ApplicationOnlogMessageReceived;
    }

    [SetUp]
    public void Setup()
    {
        m_isLogClean = true;
    }

    [OneTimeTearDown]
    public void OneTimeTeardown()
    {
        Application.logMessageReceived -= ApplicationOnlogMessageReceived;
    }

    private void ApplicationOnlogMessageReceived(string condition, string stacktrace, LogType type)
    {
        if (type is LogType.Warning && condition.StartsWith("Unable to retrieve VisualElement for UIToolkit"))
        {
            return;
        }
        m_isLogClean &= type is not LogType.Assert and not LogType.Error and not LogType.Exception and not LogType.Warning;
    }

    [UnityTest,Order(010)]
    public IEnumerator T010_LoadToMainMenu()
    {
        yield return SceneManager.LoadSceneAsync("IntroMenu", LoadSceneMode.Single);
        
        // gamedriver admin
        IEnumerator<bool> connectResult;
        yield return connectResult = m_client.Connect();
        Assert.IsTrue(connectResult.Current, "expected connection to game");
        
        IEnumerator<bool> hookResult;
        yield return hookResult = m_client.EnableHooks(HookingObject.ALL);
        Assert.IsTrue(hookResult.Current, "expected hooks to be enabled");
        
        Assert.IsTrue(m_isLogClean);
    }

    [UnityTest, Order(020)]
    public IEnumerator T020_LoadLevel()
    {
        IEnumerator<bool> startClick;
        yield return startClick = m_client.ClickObject(MouseButtons.LEFT, @"/*[@name='Canvas']/*[@name='StartButton']", frameCount:1);
        Assert.IsTrue(startClick.Current, "clicked start button");

        IEnumerator<bool> levelLoaded;
        yield return levelLoaded = m_client.WaitForObject(@"/*[@name='GameManager']/fn:component('GameFlowManager')", timeout:5);
        Assert.IsTrue(levelLoaded.Current, "level loaded");
        
        Assert.IsTrue(m_isLogClean);
    }

    [UnityTest, Order(030)]
    public IEnumerator T030_RaceStarts()
    {
        var timeManager = Object.FindAnyObjectByType<TimeManager>();
        yield return new WaitUntil(() => timeManager.IsRaceStarted);
        
        Assert.IsTrue(m_isLogClean);
    }

    [UnityTest, Order(040)]
    public IEnumerator T040_PauseButtonOpensPauseMenu()
    {
        var menuManager = Object.FindAnyObjectByType<InGameMenuManager>();
        Assert.That(menuManager, Is.Not.Null);

        Assert.IsFalse(menuManager.menuRoot.activeInHierarchy, "pause menu not shown at start");

        yield return m_client.ButtonPress(buttonId:"Pause Menu", numberOfFrames:1);

        Assert.IsTrue(menuManager.menuRoot.activeInHierarchy, "pause button opens pause menu");

        yield return m_client.ButtonPress(buttonId:"Pause Menu", numberOfFrames:1);

        Assert.IsFalse(menuManager.menuRoot.activeInHierarchy, "pause button closes pause menu again");
        
        Assert.IsTrue(m_isLogClean);
    }
    
    //[UnityTest, Order(040)]
    public IEnumerator T040_DriveTrack()
    {
        yield return m_client.ButtonPress(buttonId:"Accelerate", numberOfFrames:2000);
        yield return m_client.Wait(2000/(float)Time.captureFramerate);
        /*
        const float assumedFramerate = 100;
        yield return m_client.ButtonPress(buttonId:"Accelerate", numberOfFrames:2000);
        Debug.Log("accelerate done!");
        yield return m_client.Wait(2788/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", -1, 39);
        Debug.Log("left!");
        yield return m_client.Wait(949/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:28);
        yield return m_client.Wait(468/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:18);
        yield return m_client.Wait(378/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:44);
        yield return m_client.Wait(747/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:11);
        yield return m_client.Wait(942/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:19);
        yield return m_client.Wait(397/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:58);
        yield return m_client.Wait(1015/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:27);
        yield return m_client.Wait(559/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:18);
        yield return m_client.Wait(838/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:16);
        yield return m_client.Wait(410/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", 1, numberOfFrames:21);
        yield return m_client.Wait(439/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:16);
        yield return m_client.Wait(1576/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:18);
        yield return m_client.Wait(844/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:33);
        yield return m_client.Wait(634/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:59);
        yield return m_client.Wait(1126/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", 1, numberOfFrames:21);
        yield return m_client.Wait(320/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:21);
        yield return m_client.Wait(730/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:54);
        yield return m_client.Wait(1167/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:51);
        yield return m_client.Wait(839/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:28);
        yield return m_client.Wait(700/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", 1, numberOfFrames:15);
        yield return m_client.Wait(2462/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:24);
        yield return m_client.Wait(725/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", 1, numberOfFrames:12);
        yield return m_client.Wait(348/assumedFramerate);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:22);
        yield return m_client.Wait(7120/assumedFramerate);
        */

        var timeManager = Object.FindAnyObjectByType<TimeManager>();
        Assert.IsTrue(timeManager.IsOver);
        Assert.IsTrue(m_isLogClean);
    }

    [UnityTest, Order(050)]
    public IEnumerator T050_TeleportCheckpointsToEndRace()
    {
        var allCheckpoints =
            Object.FindObjectsByType<PickupObject>(FindObjectsSortMode.None)
                .Where(pickup => pickup.gameObject.name.Contains("Checkpoint"))
                .ToArray();

        var kart = Object.FindAnyObjectByType<ArcadeKart>();
        Assert.That(kart, Is.Not.Null);

        foreach (var checkpoint in allCheckpoints)
        {
            yield return new WaitForFixedUpdate();
            Debug.Log("moving to checkpoint " + checkpoint.gameObject.name, checkpoint);
            kart.transform.SetPositionAndRotation(checkpoint.transform.position, Quaternion.identity);
        }

        // one last pickup
        yield return new WaitForFixedUpdate();
        // and then GameFlowManager has to update
        yield return new WaitForEndOfFrame();
        
        var timeManager = Object.FindAnyObjectByType<TimeManager>();
        Assert.That(timeManager.IsRaceStarted, Is.False);
        
        Assert.IsTrue(m_isLogClean);
    }

    [UnityTest, Order(055)]
    public IEnumerator T055_PostGameWinScene()
    {
        var mainMenuLoaded = m_client.WaitForObject(@"//*[@name='MenuButton']", timeout:20);
        yield return mainMenuLoaded;
        
        Assert.IsTrue(m_isLogClean);
    }

    [UnityTest, Order(060)]
    public IEnumerator T060_ReturnToMainMenu()
    {
        var startClick = m_client.ClickObject(MouseButtons.LEFT, @"//*[@name='MenuButton']", frameCount:1);
        yield return startClick;

        // best guess at a menu menu marker
        var mainMenuLoaded = m_client.WaitForObject(@"//*[@name='StartButton']", timeout:5);
        yield return mainMenuLoaded;
        
        Assert.IsTrue(m_isLogClean);
    }
}
