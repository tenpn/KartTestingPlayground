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

        [UnityTest]
        public IEnumerator OnTriggerEnter_Player_TimeIncreases()
        {
            var time = Object.FindFirstObjectByType<TimeManager>();
            var startTime = time.TimeRemaining;

            var playerStub = GameObject.Find("StubPlayer").transform;
            var checkpoint = Object.FindFirstObjectByType<PickupObject>();
            playerStub.position = checkpoint.transform.position;
            yield return new WaitForFixedUpdate();

            Assert.That(time.TimeRemaining, Is.GreaterThan(startTime));
        }
    }
}