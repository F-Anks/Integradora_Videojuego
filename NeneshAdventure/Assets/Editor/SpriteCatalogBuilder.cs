using System.IO;
using UnityEditor;
using UnityEngine;
using NeneshAdventure.Core;

namespace NeneshAdventure.Editor
{
    /// <summary>
    /// Builds Assets/Resources/SpriteCatalog.asset from Assets/Art/Sprites8Bit/.
    /// </summary>
    public static class SpriteCatalogBuilder
    {
        const string Root = "Assets/Art/Sprites8Bit";
        const string CatalogPath = "Assets/Resources/SpriteCatalog.asset";

        [MenuItem("Nenesh/Build 8-Bit Sprite Catalog")]
        public static SpriteCatalog BuildCatalog()
        {
            if (!Directory.Exists("Assets/Resources"))
                Directory.CreateDirectory("Assets/Resources");

            var cat = AssetDatabase.LoadAssetAtPath<SpriteCatalog>(CatalogPath);
            if (cat == null)
            {
                cat = ScriptableObject.CreateInstance<SpriteCatalog>();
                AssetDatabase.CreateAsset(cat, CatalogPath);
            }

            cat.NeneshIdle = LoadSeq("Nenesh/Nenesh_Idle", 2);
            cat.NeneshRun = LoadSeq("Nenesh/Nenesh_Run", 4);
            cat.NeneshJump = LoadSeq("Nenesh/Nenesh_Jump", 1);
            cat.NeneshDoubleJump = LoadSeq("Nenesh/Nenesh_DoubleJump", 1);
            cat.NeneshFall = LoadSeq("Nenesh/Nenesh_Fall", 1);
            cat.NeneshAttack = LoadSeq("Nenesh/Nenesh_Attack", 3);
            cat.NeneshBlock = LoadSeq("Nenesh/Nenesh_Block", 1);
            cat.NeneshParry = LoadSeq("Nenesh/Nenesh_Parry", 1);
            cat.NeneshDash = LoadSeq("Nenesh/Nenesh_Dash", 1);
            cat.NeneshHurt = LoadSeq("Nenesh/Nenesh_Hurt", 1);

            cat.RaiderIdle = LoadSeq("Raider/Raider_Idle", 2);
            cat.RaiderWalk = LoadSeq("Raider/Raider_Walk", 4);
            cat.RaiderTelegraph = LoadSeq("Raider/Raider_Telegraph", 1);
            cat.RaiderAttack = LoadSeq("Raider/Raider_Attack", 2);
            cat.RaiderStagger = LoadSeq("Raider/Raider_Stagger", 1);

            cat.WildWolfIdle = LoadSeq("WildWolf/WildWolf_Idle", 2);
            cat.WildWolfRun = LoadSeq("WildWolf/WildWolf_Run", 4);
            cat.WildWolfTelegraph = LoadSeq("WildWolf/WildWolf_Telegraph", 1);
            cat.WildWolfLunge = LoadSeq("WildWolf/WildWolf_Lunge", 1);

            cat.SkeletonIdle = LoadSeq("Skeleton/Skeleton_Idle", 2);
            cat.SkeletonWalk = LoadSeq("Skeleton/Skeleton_Walk", 4);
            cat.SkeletonAttack = LoadSeq("Skeleton/Skeleton_Attack", 2);

            cat.GreatWolfIdle = LoadSeq("GreatWolf/GreatWolf_Idle", 2);
            cat.GreatWolfTelegraph = LoadSeq("GreatWolf/GreatWolf_Telegraph", 1);
            cat.GreatWolfCharge = LoadSeq("GreatWolf/GreatWolf_Charge", 4);
            cat.GreatWolfLeap = LoadSeq("GreatWolf/GreatWolf_Leap", 1);
            cat.GreatWolfSlam = LoadSeq("GreatWolf/GreatWolf_Slam", 1);
            cat.GreatWolfHowl = LoadSeq("GreatWolf/GreatWolf_Howl", 2);

            cat.DeerIdle = LoadSeq("Fauna/Deer_Idle", 2);
            cat.BirdFly = LoadSeq("Fauna/Bird_Fly", 2);
            cat.SicseIdle = LoadSeq("Fauna/Sicse_Idle", 2);

            cat.BgForestSky = LoadOne("Environment/Bg_ForestSky8Bit");
            cat.BgForestTreesFar = LoadOne("Environment/Bg_ForestTreesFar");
            cat.BgForestTreesMid = LoadOne("Environment/Bg_ForestTreesMid");
            cat.BgCastleSilhouette = LoadOne("Environment/Bg_CastleSilhouette");
            cat.TileForestGround = LoadOne("Environment/Tile_ForestGround");
            cat.TileForestPlatform = LoadOne("Environment/Tile_ForestPlatform");
            cat.TileCaveStone = LoadOne("Environment/Tile_CaveStone");
            cat.PropCampfire = LoadSeq("Environment/Prop_Campfire", 2);
            cat.PropOreCoal = LoadOne("Environment/Prop_OreCoal");
            cat.PropOreGold = LoadOne("Environment/Prop_OreGold");
            cat.PropWoodLog = LoadOne("Environment/Prop_WoodLog");
            cat.PropCaveArch = LoadOne("Environment/Prop_CaveArch");
            cat.PropBossGate = LoadOne("Environment/Prop_BossGate");
            cat.PropExitSign = LoadOne("Environment/Prop_ExitSign");

            cat.VfxSmoke = LoadSeq("VFX/VFX_Smoke", 3);
            cat.VfxSlash = LoadSeq("VFX/VFX_Slash", 2);
            cat.VfxExclaim = LoadOne("VFX/VFX_Exclaim");
            cat.VfxParrySpark = LoadOne("VFX/VFX_ParrySpark");
            cat.VfxShockwave = LoadOne("VFX/VFX_Shockwave");
            cat.VfxWindClaw = LoadOne("VFX/VFX_WindClaw");
            cat.VfxWindClawParry = LoadOne("VFX/VFX_WindClaw_Parry");

            cat.UiTitleLogo = LoadOne("Icons/UI_TitleLogo_8Bit");
            cat.IconHeart = LoadOne("Icons/Icon_Heart");
            cat.IconDash = LoadOne("Icons/Icon_Dash");
            cat.IconShield = LoadOne("Icons/Icon_Shield");
            cat.IconStick = LoadOne("Icons/Icon_Stick");
            cat.IconBarrelLid = LoadOne("Icons/Icon_BarrelLid");
            cat.IconPickaxe = LoadOne("Icons/Icon_Pickaxe");
            cat.IconGold = LoadOne("Icons/Icon_Gold");
            cat.IconWood = LoadOne("Icons/Icon_Wood");
            cat.IconCoal = LoadOne("Icons/Icon_Coal");
            cat.IconStone = LoadOne("Icons/Icon_Stone");
            cat.IconRope = LoadOne("Icons/Icon_Rope");
            cat.IconLeather = LoadOne("Icons/Icon_Leather");
            cat.IconRawMeat = LoadOne("Icons/Icon_RawMeat");
            cat.IconCookedMeat = LoadOne("Icons/Icon_CookedMeat");
            cat.IconPotion = LoadOne("Icons/Icon_Potion");
            cat.IconLock = LoadOne("Icons/Icon_Lock");
            cat.IconSword = LoadOne("Icons/Icon_Sword");
            cat.IconAxe = LoadOne("Icons/Icon_Axe");
            cat.IconBackpack = LoadOne("Icons/Icon_Backpack");

            cat.BiomeCards = new[]
            {
                LoadOne("Icons/Card_Biome1_Bosque"),
                LoadOne("Icons/Card_Biome2_Pantano"),
                LoadOne("Icons/Card_Biome3_Desierto"),
                LoadOne("Icons/Card_Biome4_Montana"),
                LoadOne("Icons/Card_Biome5_Caldera"),
                LoadOne("Icons/Card_Biome6_Fortaleza")
            };

            EditorUtility.SetDirty(cat);
            AssetDatabase.SaveAssets();
            Debug.Log("[SpriteCatalogBuilder] Built SpriteCatalog at " + CatalogPath);
            return cat;
        }

        static Sprite LoadOne(string rel)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/{rel}.png");
            if (sp == null) Debug.LogWarning($"[SpriteCatalogBuilder] Missing sprite: {Root}/{rel}.png");
            return sp;
        }

        static Sprite[] LoadSeq(string relPrefix, int count)
        {
            var arr = new Sprite[count];
            for (int i = 0; i < count; i++)
                arr[i] = LoadOne($"{relPrefix}_{i}");
            return arr;
        }
    }
}
