using System;
using System.Collections;
using KartGame.KartSystems;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Karting.PlayModeTests
{
    [TestFixture]
    public class LevelSmokeTestFixture
    {
        [OneTimeSetUp]
        public void LevelSmokeTestsOneTimeSetup()
        {
            Application.logMessageReceived += OnLog;
        }

        [SetUp]
        public void SetUp()
        {
            m_isTestFailed = false;
        }

        [TearDown]
        public void TearDown()
        {
            Application.logMessageReceived -= OnLog;
            var player = Object.FindFirstObjectByType<ArcadeKart>();
            if (player != null)
            {
                player.RemoveInputSource(m_input);
            }
        }
        
        [UnityTest,Order(1)]
        public IEnumerator MainMenu_Booted_NoErrors()
        {
            SceneManager.LoadScene(0);
            yield return null;
            Assert.That(m_isTestFailed, Is.False);
        }

        [UnityTest, Order(2)]
        public IEnumerator MainMenu_LoadsLevel_NoErrors()
        {
            yield return SceneManager.LoadSceneAsync("MainScene");
            yield return null;
            Assert.That(m_isTestFailed, Is.False);
        }

        [UnityTest, Order(3)]
        public IEnumerator PlayerKart_OnStartLine_DoesNotFallThroughFloor()
        {
            var player = Object.FindFirstObjectByType<ArcadeKart>();
            var startY = player.transform.position.y;

            yield return new WaitForSeconds(1);

            var endY = player.transform.position.y;
            
            Assert.That(startY, Is.EqualTo(endY).Within(0.05f));
        }

        [UnityTest, Order(4)]
        public IEnumerator Race_Started_NoErrors()
        {
            var timeManager = Object.FindFirstObjectByType<TimeManager>();
            yield return new WaitUntil(() => timeManager.IsRaceStarted);
            yield return new WaitForSeconds(0.5f);
            Assert.That(m_isTestFailed, Is.False);
        }

        class StubInput : IInput
        {
            public InputData GenerateInput()
            {
                return new InputData
                {
                    Accelerate = true,
                };
            }
        }

        private readonly StubInput m_input = new StubInput();
            
        [UnityTest, Order(5)]
        public IEnumerator PlayerKart_DriveForwards_NoErrors()
        {
            var player = Object.FindFirstObjectByType<ArcadeKart>();
            player.AddInputSource(m_input);
            
            yield return new WaitForSeconds(3);
            
            Assert.That(m_isTestFailed, Is.False);
        }

        private static readonly LogType[] FAILING_LOG_TYPES = new[]
        {
            LogType.Assert,
            LogType.Error,
            LogType.Exception,
            LogType.Warning,
        };
        private void OnLog(string condition, string stacktrace, LogType type)
        {
            m_isTestFailed |= Array.IndexOf(FAILING_LOG_TYPES, type) >= 0;
        }

        private bool m_isTestFailed;
    }
}