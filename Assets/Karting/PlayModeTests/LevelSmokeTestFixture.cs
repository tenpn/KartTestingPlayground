using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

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
        }
        
        [UnityTest,Order(1)]
        public IEnumerator MainMenu_Booted_NoErrors()
        {
            SceneManager.LoadScene(0);
            yield return null;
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