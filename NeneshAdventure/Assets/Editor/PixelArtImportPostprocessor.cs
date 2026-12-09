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
            if (p.Contains("Assets/Art/Cutouts/") || p.Contains("Assets/Art/Sprites2D/") || p.Contains("Assets/Art/Faces/"))
            {
                // HD hand-painted cutscene art: smooth (Bilinear) but UNCOMPRESSED so it stays sharp
                var hd = (TextureImporter)assetImporter;
                hd.textureCompression = TextureImporterCompression.Uncompressed;
                hd.filterMode = FilterMode.Bilinear;
                hd.maxTextureSize = 4096;
                return;
            }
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

            if (p.Contains("Portrait_"))
            {
                s.spritePixelsPerUnit = 32f;
                s.spriteAlignment = (int)SpriteAlignment.Center;
                s.spriteMeshType = SpriteMeshType.FullRect;
            }
            // v2 character art (Dec 2026): frames are drawn 1.25x more detailed, so PPU is 1.25x higher
            // -> same in-game size, sharper sprites. Every frame has its feet on the bottom pixel row,
            //    so with BottomCenter pivots characters stand exactly on the ground (no more floating).
            else if (p.Contains("/Nenesh/") || p.Contains("/Raider/") || p.Contains("/Archer/") || p.Contains("/Skeleton/") || p.Contains("/NPCs/Npc_Blacksmith"))
            {
                s.spritePixelsPerUnit = 35f;
                s.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            }
            else if (p.Contains("/NPCs/"))
            {
                s.spritePixelsPerUnit = 28f;
                s.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            }
            else if (p.Contains("/Fauna/Fish_"))
            {
                s.spritePixelsPerUnit = 24f;
                s.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            }
            else if (p.Contains("/WildWolf/") || p.Contains("/WildBoar/") || p.Contains("/GreatWolf/") || p.Contains("/FrogKing/") || p.Contains("/Fauna/"))
            {
                s.spritePixelsPerUnit = 30f;
                s.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            }
            else if (p.Contains("/SnowWolf/") || p.Contains("/Yeti/"))
            {
                // Level 4 (Montaña): Snow Wolf + Yeti boss (v2 detail density)
                s.spritePixelsPerUnit = 30f;
                s.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            }
            else if (p.Contains("/Salamander/") || p.Contains("/MagmaGolem/") || p.Contains("/Dragon/"))
            {
                // Level 5 (Caldera)
                s.spritePixelsPerUnit = 30f;
                s.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            }
            else if (p.Contains("/IceGoblin/") || p.Contains("/LavaGoblin/"))
            {
                s.spritePixelsPerUnit = 35f;
                s.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            }
            else if (p.Contains("/SandMan/"))
            {
                // Hombre Arena boss: large detailed frames, bottom-center so the sand base sits on the floor
                s.spritePixelsPerUnit = 24f;
                s.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            }
            else if (p.Contains("/SandGolem/"))
            {
                s.spritePixelsPerUnit = 28f;
                s.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            }
            else if (p.Contains("/SwampFrog/"))
            {
                s.spritePixelsPerUnit = 32.5f;
                s.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            }
            else if (p.Contains("/Environment/"))
            {
                s.spritePixelsPerUnit = 32f;
                bool isBottomProp = p.Contains("Prop_") || p.Contains("HeroTree");
                s.spriteAlignment = isBottomProp ? (int)SpriteAlignment.BottomCenter : (int)SpriteAlignment.Center;
                if (p.Contains("Tile_") || p.Contains("Bg_") || p.Contains("Fg_"))
                    s.spriteMeshType = SpriteMeshType.FullRect;
            }
            else if (p.Contains("/UI/"))
            {
                s.spritePixelsPerUnit = 32f;
                s.spriteAlignment = (int)SpriteAlignment.Center;
                s.spriteMeshType = SpriteMeshType.FullRect;
                if (p.Contains("UI_BarFrame") || p.Contains("UI_KeycapBadge"))
                    s.spriteBorder = new Vector4(6f, 6f, 6f, 6f);
                else if (p.Contains("UI_BarFill") || p.Contains("UI_HudMedallion"))
                    s.spriteBorder = Vector4.zero;
                else if (p.Contains("UI_HeaderRibbon"))
                    s.spriteBorder = new Vector4(14f, 8f, 14f, 8f);
                else if (p.Contains("UI_PanelFrame") || p.Contains("UI_BossBannerFrame"))
                    s.spriteBorder = new Vector4(12f, 12f, 12f, 12f);
                else if (p.Contains("UI_CardFrame"))
                    s.spriteBorder = new Vector4(10f, 10f, 10f, 10f);
                else
                    s.spriteBorder = new Vector4(8f, 8f, 8f, 8f);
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
