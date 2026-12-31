using System.IO;
using UnityEditor;
using UnityEngine;

public static class IconGenerator
{
    [MenuItem("Tools/Generate Icons")]
    private static void Generate()
    {
        GameObject prefab = Selection.activeGameObject;
        if (prefab == null) return;

        Texture2D preview = AssetPreview.GetAssetPreview(prefab);
        if (preview == null)
        {
            return;
        }

        Directory.CreateDirectory("Assets/Icons");
        File.WriteAllBytes($"Assets/Icons/{prefab.name}.png", preview.EncodeToPNG());
        AssetDatabase.Refresh();
    }
}