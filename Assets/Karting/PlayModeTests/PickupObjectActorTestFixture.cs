using NUnit.Framework;
using UnityEngine.SceneManagement;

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
    }
}