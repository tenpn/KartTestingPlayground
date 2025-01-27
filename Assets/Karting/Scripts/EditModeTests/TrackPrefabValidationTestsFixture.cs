using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace EditModeTests
{
    public struct PrefabTestData
    {
        public GameObject Prefab;
        public override string ToString() => Prefab.name;
    }
    
    public class TrackPrefabsSource : IEnumerable<PrefabTestData>
    {
        public IEnumerator<PrefabTestData> GetEnumerator()
            => Directory.GetFiles("Assets/Karting/Prefabs/TrackPieces", "*.prefab", SearchOption.TopDirectoryOnly)
                .Distinct()
                .Select(AssetDatabase.LoadAssetAtPath<GameObject>)
                .Select(prefab => new PrefabTestData { Prefab = prefab })
                .GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    [TestFixtureSource(typeof(TrackPrefabsSource))]
    public class TrackPrefabValidationTestsFixture
    {
        private static readonly int TRACK_LAYER = LayerMask.NameToLayer("Track");
        private readonly GameObject m_toTest;

        public TrackPrefabValidationTestsFixture(PrefabTestData toTest)
        {
            m_toTest = toTest.Prefab;
        }

        [Test]
        public void Layer_IsTrackLayer()
        {
            Assert.That(m_toTest.layer, Is.EqualTo(TRACK_LAYER), m_toTest.name);
        }

        [Test]
        public void Static_IsTrue()
        {
            Assert.That(m_toTest.isStatic, Is.True, m_toTest.name);
        }
    }

}