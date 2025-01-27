using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EditModeTests
{
    public struct PrettyScenePath
    {
        public string ScenePath;
        public override string ToString() => System.IO.Path.GetFileNameWithoutExtension(ScenePath);
    }
    
    /// a collection of paths to track scenes 
    public class TrackSceneSource : IEnumerable<PrettyScenePath>
    {
        public IEnumerator<PrettyScenePath> GetEnumerator()
        {
            return EditorBuildSettings.scenes
                .Where(scene => scene.path.Contains("IntroMenu") == false
                                && scene.path.Contains("WinScene") == false
                                && scene.path.Contains("LoseScene") == false)
                .Select(scene => new PrettyScenePath { ScenePath = scene.path })
                .GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    [TestFixtureSource(typeof(TrackSceneSource))]
    public class SceneValidationTestsFixture
    {
        private readonly string m_scenePath;

        public SceneValidationTestsFixture(PrettyScenePath scene)
        {
            m_scenePath = scene.ScenePath;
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