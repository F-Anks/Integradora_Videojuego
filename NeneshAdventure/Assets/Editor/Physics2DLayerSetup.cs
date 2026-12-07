using UnityEditor;
using UnityEngine;

namespace NeneshAdventure.Editor
{
    /// <summary>
    /// Configures Physics2D layers (6..12) in TagManager.asset and applies the clean collision matrix.
    /// </summary>
    public static class Physics2DLayerSetup
    {
        static readonly (int Index, string Name)[] Layers =
        {
            (6, "Ground"),
            (7, "OneWayPlatform"),
            (8, "Player"),
            (9, "Enemy"),
            (10, "PlayerHitbox"),
            (11, "EnemyHitbox"),
            (12, "Interactable")
        };

        [MenuItem("Nenesh/Setup Physics2D Layers & Matrix")]
        public static void ApplyLayersAndMatrix()
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (assets == null || assets.Length == 0)
            {
                Debug.LogError("[Physics2DLayerSetup] TagManager.asset not found.");
                return;
            }

            var so = new SerializedObject(assets[0]);
            var layersProp = so.FindProperty("layers");
            foreach (var (idx, name) in Layers)
            {
                var el = layersProp.GetArrayElementAtIndex(idx);
                if (el != null && el.stringValue != name)
                    el.stringValue = name;
            }
            so.ApplyModifiedProperties();

            const int ground = 6, oneWay = 7, player = 8, enemy = 9, pHit = 10, eHit = 11, inter = 12;

            // Player doesn't physically collide with Enemy bodies or PlayerHitbox
            Physics2D.IgnoreLayerCollision(player, enemy, true);
            Physics2D.IgnoreLayerCollision(player, pHit, true);
            Physics2D.IgnoreLayerCollision(player, ground, false);
            Physics2D.IgnoreLayerCollision(player, oneWay, false);
            Physics2D.IgnoreLayerCollision(player, eHit, false);
            Physics2D.IgnoreLayerCollision(player, inter, false);

            // Enemy doesn't collide with other enemies, EnemyHitbox, or Interactable
            Physics2D.IgnoreLayerCollision(enemy, enemy, true);
            Physics2D.IgnoreLayerCollision(enemy, eHit, true);
            Physics2D.IgnoreLayerCollision(enemy, inter, true);
            Physics2D.IgnoreLayerCollision(enemy, ground, false);
            Physics2D.IgnoreLayerCollision(enemy, oneWay, false);
            Physics2D.IgnoreLayerCollision(enemy, pHit, false);

            // Hitboxes ignore world geometry & interactables
            Physics2D.IgnoreLayerCollision(pHit, ground, true);
            Physics2D.IgnoreLayerCollision(pHit, oneWay, true);
            Physics2D.IgnoreLayerCollision(pHit, inter, true);
            Physics2D.IgnoreLayerCollision(pHit, eHit, true);

            Physics2D.IgnoreLayerCollision(eHit, ground, true);
            Physics2D.IgnoreLayerCollision(eHit, oneWay, true);
            Physics2D.IgnoreLayerCollision(eHit, inter, true);

            AssetDatabase.SaveAssets();
            Debug.Log("[Physics2DLayerSetup] Layers 6..12 and Physics2D collision matrix applied.");
        }
    }
}
