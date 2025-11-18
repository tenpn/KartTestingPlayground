using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Karting.EditModeTests
{
    /// a collection of paths to track scenes 
    public class TrackSceneSource : IEnumerable<EditorBuildSettingsScene>
    {
        public IEnumerator<EditorBuildSettingsScene> GetEnumerator()
        {
            return EditorBuildSettings.scenes
                .Where(scene => scene.path.Contains("IntroMenu") == false
                                && scene.path.Contains("WinScene") == false
                                && scene.path.Contains("LoseScene") == false)
                .GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    [TestFixtureSource(typeof(TrackSceneSource))]
    public class ScenesAssetTestFixture
    {
        private readonly string m_scenePath;

        public ScenesAssetTestFixture(EditorBuildSettingsScene scene)
        {
            m_scenePath = scene.path;
        }

        [OneTimeSetUp]
        public void SceneValidationTestsFixtureOneTimeSetUp()
        {
            EditorSceneManager.OpenScene(m_scenePath, OpenSceneMode.Single);
        }

        [Test]
        public void GameManager_Exactly1()
        {
            var gameManagers = Object.FindObjectsByType<GameFlowManager>(FindObjectsSortMode.None);
            Assert.That(gameManagers.Length, Is.EqualTo(1));
        }
    }
}