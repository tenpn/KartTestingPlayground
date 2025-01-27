using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class TrackPrefabValidationTestsFixture
{
    [Test]
    public void AllTrackPieces_Layer_IsTrackLayer()
    {
        var trackLayer = LayerMask.NameToLayer("Track");

        var allPiecePaths = Directory.GetFiles("Assets/Karting/Prefabs/TrackPieces", "*.prefabs", SearchOption.TopDirectoryOnly);
        foreach (var piecePath in allPiecePaths)
        {
            var piece = AssetDatabase.LoadAssetAtPath<GameObject>(piecePath);
        }
    }
}
