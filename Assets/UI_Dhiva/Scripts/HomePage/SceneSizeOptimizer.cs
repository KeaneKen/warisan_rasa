#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class SceneSizeOptimizer : EditorWindow
{
    [MenuItem("Warisan Rasa/6. Perkecil Ukuran Scene (Ekstrak Sprite ke PNG)")]
    public static void ExtractEmbeddedSpritesToPng()
    {
        string folder = "Assets/UI_Dhiva/Sprites/UI_Generated";
        if (!AssetDatabase.IsValidFolder(folder))
            AssetDatabase.CreateFolder("Assets/UI_Dhiva/Sprites", "UI_Generated");

        // Unity 6: tidak lagi memakai parameter FindObjectsSortMode
        Image[] allImages = Object.FindObjectsByType<Image>(FindObjectsInactive.Include);
        int replacedCount = 0;

        foreach (Image img in allImages)
        {
            if (img.sprite == null) continue;

            // Cek apakah sprite ini tertanam di dalam scene (bukan file aset di folder Assets)
            string assetPath = AssetDatabase.GetAssetPath(img.sprite);
            if (!string.IsNullOrEmpty(assetPath)) continue;

            Texture2D tex = img.sprite.texture;
            if (tex == null) continue;

            string safeName = $"Extracted_{img.gameObject.name}_{tex.width}x{tex.height}.png";
            string pngPath = Path.Combine(folder, safeName).Replace("\\", "/");

            if (!File.Exists(pngPath))
            {
                Texture2D readable = CopyReadableTexture(tex);
                File.WriteAllBytes(pngPath, readable.EncodeToPNG());
                Object.DestroyImmediate(readable);
                AssetDatabase.ImportAsset(pngPath);

                TextureImporter importer = AssetImporter.GetAtPath(pngPath) as TextureImporter;
                if (importer != null)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteBorder = img.sprite.border;
                    importer.SaveAndReimport();
                }
            }

            Sprite pngSprite = AssetDatabase.LoadAssetAtPath<Sprite>(pngPath);
            if (pngSprite != null)
            {
                Undo.RecordObject(img, "Replace Embedded Sprite with PNG");
                img.sprite = pngSprite;
                EditorUtility.SetDirty(img);
                replacedCount++;
            }
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log($"Selesai! {replacedCount} sprite tertanam berhasil dipindah ke PNG di {folder}. Scene sudah di-save.");
    }

    private static Texture2D CopyReadableTexture(Texture2D source)
    {
        RenderTexture rt = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32);
        Graphics.Blit(source, rt);
        RenderTexture prev = RenderTexture.active;
        RenderTexture.active = rt;

        Texture2D copy = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
        copy.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
        copy.Apply();

        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);
        return copy;
    }
}
#endif