using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Karting.EditModeTests
{
    [TestFixture]
    public class TrackPrefabAssetTestFixture
    {
        private GameObject[] m_trackPieces;
        
        [SetUp]
        public void Setup()
        {
            m_trackPieces = Directory.GetFiles("Assets/Karting/ModularTrackKit/Prefabs", "*.prefab", SearchOption.TopDirectoryOnly)
                .Select(path => AssetDatabase.LoadAssetAtPath<GameObject>(path))
                .ToArray();
        }
        
        [Test]
        public void AllTrackPieces_Layer_IsTrackLayer()
        {
            var trackLayer = LayerMask.NameToLayer("Track");
            foreach (var trackPiece in m_trackPieces)
            {
                Assert.That(trackPiece.layer, Is.EqualTo(trackLayer), trackPiece.name);
            }
        }
        
        [Test]
        public void AllTrackPieces_IsStatic_True()
        {
            var trackLayer = LayerMask.NameToLayer("Track");
            foreach (var trackPiece in m_trackPieces)
            {
                Assert.That(trackPiece.isStatic, trackPiece.name);
            }
        }
    }
}