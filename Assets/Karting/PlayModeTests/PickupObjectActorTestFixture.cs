using System.Collections;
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
            yield return null;
        }

        [Test]
        public void OnTriggerEnter_Player_TimeIncreases()
        {
            var time = Object.FindFirstObjectByType<TimeManager>();
            var startTime = time.TimeRemaining;

            var playerStub = GameObject.Find("StubPlayer").GetComponent<Collider>();
            var checkpoint = Object.FindFirstObjectByType<PickupObject>();

            checkpoint.SendMessage("OnTriggerEnter", playerStub);

            Assert.That(time.TimeRemaining, Is.GreaterThan(startTime));
        }
    }
}