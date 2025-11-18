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
    public class PickupObjectActorTestFixture
    {
        [OneTimeSetUp]
        public void LoadPickupScene()
        {
            SceneManager.LoadScene("ActorTestPlayground");
        }

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return null;
            var player = Object.FindFirstObjectByType<ArcadeKart>();
            player.AddInputSource(m_input);
        }

        [TearDown]
        public void TearDown()
        {
            var player = Object.FindFirstObjectByType<ArcadeKart>();
            if (player != null)
            {
                player.RemoveInputSource(m_input);
            }
        }

        [UnityTest]
        public IEnumerator OnTriggerEnter_Player_TimeIncreases()
        {
            var time = Object.FindFirstObjectByType<TimeManager>();
            var startTime = time.TimeRemaining;

            yield return new WaitUntil(() => time.IsRaceStarted);

            yield return new WaitForSeconds(3);

            Assert.That(time.TimeRemaining, Is.GreaterThan(startTime));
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
    }
}