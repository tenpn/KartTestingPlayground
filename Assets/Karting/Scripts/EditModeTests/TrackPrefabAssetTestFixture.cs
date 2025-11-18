using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Karting.EditModeTests
{
    public class TrackPrefabsSource : IEnumerable<GameObject>
    {
        public IEnumerator<GameObject> GetEnumerator()
            => Directory.GetFiles("Assets/Karting/ModularTrackKit/Prefabs", "*.prefab", SearchOption.TopDirectoryOnly)
                .Distinct()
                .Select(AssetDatabase.LoadAssetAtPath<GameObject>)
                .GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
    
    [TestFixtureSource(typeof(TrackPrefabsSource))]
    public class TrackPrefabAssetTestFixture
    {
        private GameObject m_trackPiece;

        public TrackPrefabAssetTestFixture(GameObject trackPiece)
        {
            m_trackPiece = trackPiece;
        }
        
        [Test]
        public void Layer__IsTrackLayer()
        {
            var trackLayer = LayerMask.NameToLayer("Track");
            Assert.That(m_trackPiece.layer, Is.EqualTo(trackLayer));
        }
        
        [Test]
        public void IsStatic__True()
        {
            Assert.That(m_trackPiece.isStatic);
        }
    }
}