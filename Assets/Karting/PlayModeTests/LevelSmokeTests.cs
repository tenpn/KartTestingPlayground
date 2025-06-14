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
using Vector3 = UnityEngine.Vector3;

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
        /* this takes over 700ms a frame on my machine:
        var waitForRaceStart = 
            m_client.WaitForObjectValue("//*[contains(.,type('TimeManager'))]/fn:component('TimeManager')", 
                "IsRaceStarted", 
                true);
        yield return waitForRaceStart;
        Assert.That(waitForRaceStart.Current, "time manager checked");
        */
        var timeManager = Object.FindAnyObjectByType<TimeManager>();
        yield return new WaitUntil(() => timeManager.IsRaceStarted);
        
        Assert.IsTrue(m_isLogClean);
    }

    [UnityTest, Order(040)]
    public IEnumerator T040_PauseButtonOpensPauseMenu()
    {
        var menuManager = Object.FindAnyObjectByType<InGameMenuManager>();
        Assert.That(menuManager, Is.Not.Null);

        // fails with "could not resolve type"
        // m_client.GetObjectFieldValue<bool>("//*[@name='InGameMenu']/@activeInHierarchy")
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
        // functional, but inconsistent:
        yield return m_client.ButtonPress(buttonId:"Accelerate", numberOfFrames:2000);
        Debug.Log("accelerate done!");
        yield return m_client.Wait(2.788f);
        yield return m_client.AxisPress("Horizontal", -1, 39);
        Debug.Log("left!");
        yield return m_client.Wait(0.949f);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:28);
        yield return m_client.Wait(0.468f);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:18);
        yield return m_client.Wait(0.378f);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:44);
        yield return m_client.Wait(0.747f);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:11);
        yield return m_client.Wait(0.942f);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:19);
        yield return m_client.Wait(0.397f);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:58);
        yield return m_client.Wait(1.015f);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:27);
        yield return m_client.Wait(0.559f);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:18);
        yield return m_client.Wait(0.838f);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:16);
        yield return m_client.Wait(0.410f);
        yield return m_client.AxisPress("Horizontal", 1, numberOfFrames:21);
        yield return m_client.Wait(0.439f);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:16);
        yield return m_client.Wait(1.576f);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:18);
        yield return m_client.Wait(0.844f);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:33);
        yield return m_client.Wait(0.634f);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:59);
        yield return m_client.Wait(1.126f);
        yield return m_client.AxisPress("Horizontal", 1, numberOfFrames:21);
        yield return m_client.Wait(0.320f);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:21);
        yield return m_client.Wait(0.730f);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:54);
        yield return m_client.Wait(1.167f);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:51);
        yield return m_client.Wait(0.839f);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:28);
        yield return m_client.Wait(0.700f);
        yield return m_client.AxisPress("Horizontal", 1, numberOfFrames:15);
        yield return m_client.Wait(2.462f);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:24);
        yield return m_client.Wait(0.725f);
        yield return m_client.AxisPress("Horizontal", 1, numberOfFrames:12);
        yield return m_client.Wait(0.348f);
        yield return m_client.AxisPress("Horizontal", -1, numberOfFrames:22);
        yield return m_client.Wait(7.120f);
        //*/

        var timeManager = Object.FindAnyObjectByType<TimeManager>();
        Assert.IsTrue(timeManager.IsOver);
        Assert.IsTrue(m_isLogClean);
    }

    [UnityTest, Order(050)]
    public IEnumerator T050_TeleportCheckpointsToEndRace()
    {
        /* fails with "multiple search results in the hierarchy" warning, then a error about "could not resolved type with token"
        var allCheckpointsGetter =m_client.GetObjectFieldValue<Vector3[]>(
            "//*[contains(@name,'Checkpoint') and contains(.,fn:type('PickupObject'))]/@transform/@position");
        yield return allCheckpointsGetter;
        */
        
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
