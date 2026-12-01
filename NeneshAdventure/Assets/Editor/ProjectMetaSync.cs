using UnityEditor;
using UnityEngine;

namespace NeneshAdventure.Editor
{
    public static class ProjectMetaSync
    {
        public static void ImportAndSave()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
            AssetDatabase.SaveAssets();
            Debug.Log("[ProjectMetaSync] Assets imported and .meta files saved.");
            EditorApplication.Exit(0);
        }
    }
}
