using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;
using System.Threading;
using System;
using gdio.common.objects;
using gdio.unity_utr_api;
using UnityEditor.PackageManager;
using UnityEngine;
using LogLevel = gdio.common.objects.LogLevel;
using LogType = UnityEngine.LogType;
using Object = UnityEngine.Object;

[TestFixture]
public class LevelSmokeTests
{
    private CoApiClient m_client;
    private bool m_isLogClean;
    
    [OneTimeSetUp]
    public void OneTimeSetup()
    {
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
}
