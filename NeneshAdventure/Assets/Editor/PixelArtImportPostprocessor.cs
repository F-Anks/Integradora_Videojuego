using UnityEditor;
using UnityEngine;

namespace NeneshAdventure.Editor
{
    /// <summary>
    /// Ensures crisp 8-bit pixel-art import settings (Point filtering, Uncompressed, no mipmaps,
    /// bottom-center pivot for grounded characters and props) for Assets/Art/Sprites8Bit/.
    /// </summary>
    public class PixelArtImportPostprocessor : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            string p = assetPath.Replace('\\', '/');
            if (!p.Contains("Assets/Art/Sprites8Bit/"))
                return;

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;

            var s = new TextureImporterSettings();
            importer.ReadTextureSettings(s);

            if (p.Contains("/Nenesh/") || p.Contains("/Raider/") || p.Contains("/Skeleton/"))
            {
                s.spritePixelsPerUnit = 28f;
                s.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            }
            else if (p.Contains("/WildWolf/") || p.Contains("/GreatWolf/") || p.Contains("/Fauna/"))
            {
                s.spritePixelsPerUnit = 24f;
                s.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            }
            else if (p.Contains("/Environment/"))
            {
                s.spritePixelsPerUnit = 32f;
                s.spriteAlignment = p.Contains("Prop_") ? (int)SpriteAlignment.BottomCenter : (int)SpriteAlignment.Center;
                if (p.Contains("Tile_"))
                    s.spriteMeshType = SpriteMeshType.FullRect;
            }
            else
            {
                s.spritePixelsPerUnit = 32f;
                s.spriteAlignment = (int)SpriteAlignment.Center;
            }

            importer.SetTextureSettings(s);
        }
    }
}
