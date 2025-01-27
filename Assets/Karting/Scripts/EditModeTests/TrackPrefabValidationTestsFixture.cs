using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

[TestFixture]
public class TrackPrefabValidationTestsFixture
{
    private GameObject[] m_trackPieces;
    private static readonly int TRACK_LAYER = LayerMask.NameToLayer("Track");
    
    [SetUp]
    public void TrackPieceValidationTestsFixtureSetup()
    {
        m_trackPieces = Directory.GetFiles("Assets/Karting/Prefabs/TrackPieces", "*.prefab", SearchOption.TopDirectoryOnly)
            .Select(path => AssetDatabase.LoadAssetAtPath<GameObject>(path))
            .ToArray();
    }
    
    [Test]
    public void AllTrackPieces_Layer_IsTrackLayer()
    { 
        foreach (var piece in m_trackPieces)
        {
            Assert.That(piece.layer, Is.EqualTo(TRACK_LAYER), piece.name);
        }
    }

    [Test]
    public void AllTrackPieces_Static_IsTrue()
    {
        foreach (var piece in m_trackPieces)
        {
            Assert.That(piece.isStatic, Is.True, piece.name);
        }
    }
}
