using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Karting.EditModeTests
{
    [TestFixture]
    public class TrackPrefabAssetTestFixture
    {
        [Test]
        public void AllTrackPieces_Layer_IsTrackLayer()
        {
            var trackLayer = LayerMask.NameToLayer("Track");

            var allPiecePaths = Directory.GetFiles("Assets/Karting/ModularTrackKit/Prefabs", "*.prefab",
                SearchOption.TopDirectoryOnly);
            foreach (var piecePath in allPiecePaths)
            {
                var piece = AssetDatabase.LoadAssetAtPath<GameObject>(piecePath);
                Assert.That(piece.layer, Is.EqualTo(trackLayer), piece.name);
            }
        }
    }
}