using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NeneshAdventure.Editor
{
    /// <summary>
    /// One-click tools:
    ///  • Nenesh/Reimport Pixel Art (fix blurry sprites) — forces every sprite in Assets/Art through
    ///    PixelArtImportPostprocessor again (Point filter + Uncompressed for 8-bit, Uncompressed for HD art).
    ///  • Nenesh/Build ALL Levels (Catalog + L1 + L2 + L3 + MainMenu) — rebuilds the whole campaign in order.
    /// </summary>
    public static class NeneshBuildAllMenu
    {
        [MenuItem("Nenesh/Reimport Pixel Art (fix blurry sprites)", false, 0)]
        public static void ReimportAllArt()
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art" });
            try
            {
                AssetDatabase.StartAssetEditing();
                for (int i = 0; i < guids.Length; i++)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                    if (i % 20 == 0)
                        EditorUtility.DisplayProgressBar("Nenesh", "Reimportando sprites: " + path, i / (float)guids.Length);
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
                EditorUtility.ClearProgressBar();
            }
            SpriteCatalogBuilder.BuildCatalog();
            Debug.Log($"[Nenesh] Reimported {guids.Length} textures with crisp pixel-art settings.");
        }

        [MenuItem("Nenesh/Build ALL Levels (Catalog + L1-L5 + MainMenu)", false, 1)]
        public static void BuildAll()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            ReimportAllArt();
            L1BosqueSceneBuilder.BuildL1BosqueScene();
            L2PantanoSceneBuilder.BuildL2PantanoScene();
            L3DesiertoSceneBuilder.BuildL3DesiertoScene();
            L4MontanaSceneBuilder.BuildL4MontanaScene();
            L5CalderaSceneBuilder.BuildL5CalderaScene();
            MainMenuSceneBuilder.BuildMainMenuScene();
            Debug.Log("[Nenesh] Campaign rebuilt: L1_Bosque, L2_Pantano, L3_Desierto, L4_Montana, L5_Caldera and MainMenu.");
        }
    }
}
