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

            cat.NeneshIdle = LoadSeq("Nenesh/Nenesh_Idle", 4);
            cat.NeneshRun = LoadSeq("Nenesh/Nenesh_Run", 8);
            cat.NeneshJump = LoadSeq("Nenesh/Nenesh_Jump", 3);
            cat.NeneshDoubleJump = LoadSeq("Nenesh/Nenesh_DoubleJump", 4);
            cat.NeneshFall = LoadSeq("Nenesh/Nenesh_Fall", 3);
            cat.NeneshLand = LoadSeq("Nenesh/Nenesh_Land", 2);
            cat.NeneshAttack = LoadSeq("Nenesh/Nenesh_Attack", 4);
            cat.NeneshAttack2 = LoadSeq("Nenesh/Nenesh_Attack2", 4);
            cat.NeneshBlock = LoadSeq("Nenesh/Nenesh_Block", 3);
            cat.NeneshParry = LoadSeq("Nenesh/Nenesh_Parry", 3);
            cat.NeneshDash = LoadSeq("Nenesh/Nenesh_Dash", 3);
            cat.NeneshHurt = LoadSeq("Nenesh/Nenesh_Hurt", 2);
            cat.NeneshHeal = LoadSeq("Nenesh/Nenesh_Heal", 3);

            cat.RaiderIdle = LoadSeq("Raider/Raider_Idle", 4);
            cat.RaiderWalk = LoadSeq("Raider/Raider_Walk", 6);
            cat.RaiderTelegraph = LoadSeq("Raider/Raider_Telegraph", 2);
            cat.RaiderAttack = LoadSeq("Raider/Raider_Attack", 3);
            cat.RaiderStagger = LoadSeq("Raider/Raider_Stagger", 2);

            cat.ArcherIdle = LoadSeq("Archer/Archer_Idle", 4);
            cat.ArcherWalk = LoadSeq("Archer/Archer_Walk", 4);
            cat.ArcherAim = LoadSeq("Archer/Archer_Aim", 3);
            cat.ArcherShoot = LoadSeq("Archer/Archer_Shoot", 2);
            cat.ArcherStagger = LoadSeq("Archer/Archer_Stagger", 1);

            cat.WildWolfIdle = LoadSeq("WildWolf/WildWolf_Idle", 4);
            cat.WildWolfRun = LoadSeq("WildWolf/WildWolf_Run", 6);
            cat.WildWolfTelegraph = LoadSeq("WildWolf/WildWolf_Telegraph", 3);
            cat.WildWolfLunge = LoadSeq("WildWolf/WildWolf_Lunge", 3);

            cat.BoarIdle = LoadSeq("WildBoar/Boar_Idle", 3);
            cat.BoarWalk = LoadSeq("WildBoar/Boar_Walk", 4);
            cat.BoarTelegraph = LoadSeq("WildBoar/Boar_Telegraph", 2);
            cat.BoarCharge = LoadSeq("WildBoar/Boar_Charge", 3);

            cat.SkeletonIdle = LoadSeq("Skeleton/Skeleton_Idle", 4);
            cat.SkeletonWalk = LoadSeq("Skeleton/Skeleton_Walk", 6);
            cat.SkeletonTelegraph = LoadSeq("Skeleton/Skeleton_Telegraph", 2);
            cat.SkeletonAttack = LoadSeq("Skeleton/Skeleton_Attack", 3);

            cat.GreatWolfIdle = LoadSeq("GreatWolf/GreatWolf_Idle", 4);
            cat.GreatWolfTelegraph = LoadSeq("GreatWolf/GreatWolf_Telegraph", 3);
            cat.GreatWolfCharge = LoadSeq("GreatWolf/GreatWolf_Charge", 6);
            cat.GreatWolfLeap = LoadSeq("GreatWolf/GreatWolf_Leap", 3);
            cat.GreatWolfSlam = LoadSeq("GreatWolf/GreatWolf_Slam", 2);
            cat.GreatWolfHowl = LoadSeq("GreatWolf/GreatWolf_Howl", 4);
            cat.GreatWolfStagger = LoadSeq("GreatWolf/GreatWolf_Stagger", 2);

            cat.DeerIdle = LoadSeq("Fauna/Deer_Idle", 4);
            cat.DeerRun = LoadSeq("Fauna/Deer_Run", 4);
            cat.RabbitIdle = LoadSeq("Fauna/Rabbit_Idle", 3);
            cat.RabbitHop = LoadSeq("Fauna/Rabbit_Hop", 3);
            cat.BirdFly = LoadSeq("Fauna/Bird_Fly", 4);
            cat.SicseIdle = LoadSeq("Fauna/Sicse_Idle", 4);
            cat.SicseHop = LoadSeq("Fauna/Sicse_Hop", 2);
            cat.NpcBlacksmith = LoadSeq("NPCs/Npc_Blacksmith", 4);
            cat.NpcChef = LoadSeq("NPCs/Npc_Chef", 4);
            cat.PortraitNenesh = LoadOne("Nenesh/Portrait_Nenesh");
            cat.PortraitBlacksmith = LoadOne("NPCs/Portrait_Blacksmith");
            cat.PortraitChef = LoadOne("NPCs/Portrait_Chef");

            cat.BgForestSky = LoadOne("Environment/Bg_ForestSky8Bit");
            cat.BgCloudDriftA = LoadOne("Environment/Bg_CloudDriftA");
            cat.BgCloudDriftB = LoadOne("Environment/Bg_CloudDriftB");
            cat.BgMountainRidgeFar = LoadOne("Environment/Bg_MountainRidgeFar");
            cat.BgForestTreesFar = LoadOne("Environment/Bg_ForestTreesFar");
            cat.BgForestTreesMid = LoadOne("Environment/Bg_ForestTreesMid");
            cat.BgCastleSilhouette = LoadOne("Environment/Bg_CastleSilhouette");
            cat.BgCanopyLightShafts = LoadOne("Environment/Bg_CanopyLightShafts");
            cat.FgSilhouetteBush = LoadOne("Environment/Fg_SilhouetteBush");

            cat.TileForestGround = LoadOne("Environment/Tile_ForestGround");
            cat.TileSubSoilDeep = LoadOne("Environment/Tile_SubSoilDeep");
            cat.TileForestPlatform = LoadOne("Environment/Tile_ForestPlatform");
            cat.TileCaveStone = LoadOne("Environment/Tile_CaveStone");
            cat.TileCaveBgBrick = LoadOne("Environment/Tile_CaveBgBrick");

            cat.PropCampfire = LoadSeq("Environment/Prop_Campfire", 4);
            cat.PropWallTorch = LoadSeq("Environment/Prop_WallTorch", 4);
            cat.PropLanternPost = LoadSeq("Environment/Prop_LanternPost", 3);
            cat.PropHeroTreeOak = LoadOne("Environment/Prop_HeroTreeOak");
            cat.PropHeroTreePine = LoadOne("Environment/Prop_HeroTreePine");
            cat.PropBushBerry = LoadOne("Environment/Prop_BushBerry");
            cat.PropFernCluster = LoadOne("Environment/Prop_FernCluster");
            cat.PropMushrooms = LoadOne("Environment/Prop_Mushrooms");
            cat.PropMossyRock = LoadOne("Environment/Prop_MossyRock");
            cat.PropRuinedPillar = LoadOne("Environment/Prop_RuinedPillar");
            cat.PropWoodenFence = LoadOne("Environment/Prop_WoodenFence");
            cat.PropSignpost = LoadOne("Environment/Prop_Signpost");
            cat.PropArenaTotem = LoadOne("Environment/Prop_ArenaTotem");
            cat.PropStalactite = LoadOne("Environment/Prop_Stalactite");
            cat.PropStalagmite = LoadOne("Environment/Prop_Stalagmite");
            cat.PropCliffSupport = LoadOne("Environment/Prop_CliffSupport");
            cat.PropThornBramble = LoadSeq("Environment/Prop_ThornBramble", 3);
            cat.PropWoodenSupport = LoadOne("Environment/Prop_WoodenSupport");
            cat.PropCrystalCluster = LoadOne("Environment/Prop_CrystalCluster");

            cat.PropOreCoal = LoadOne("Environment/Prop_OreCoal");
            cat.PropOreGold = LoadOne("Environment/Prop_OreGold");
            cat.PropWoodLog = LoadOne("Environment/Prop_WoodLog");
            cat.PropCaveArch = LoadOne("Environment/Prop_CaveArch");
            cat.PropBossGate = LoadOne("Environment/Prop_BossGate");
            cat.PropExitSign = LoadOne("Environment/Prop_ExitSign");

            cat.VfxSmoke = LoadSeq("VFX/VFX_Smoke", 4);
            cat.VfxSlash = LoadSeq("VFX/VFX_Slash", 3);
            cat.VfxSlashGold = LoadSeq("VFX/VFX_SlashGold", 3);
            cat.VfxDustPuff = LoadSeq("VFX/VFX_DustPuff", 3);
            cat.VfxExclaim = LoadOne("VFX/VFX_Exclaim");
            cat.VfxParrySpark = LoadOne("VFX/VFX_ParrySpark");
            cat.VfxShockwave = LoadOne("VFX/VFX_Shockwave");
            cat.VfxWindClaw = LoadOne("VFX/VFX_WindClaw");
            cat.VfxWindClawParry = LoadOne("VFX/VFX_WindClaw_Parry");
            cat.VfxSoftGlow = LoadOne("VFX/VFX_SoftGlow");
            cat.VfxRoarRing = LoadOne("VFX/VFX_RoarRing");
            cat.ProjArrow = LoadOne("VFX/Proj_Arrow");

            cat.UiPanelFrame = LoadOne("UI/UI_PanelFrame");
            cat.UiCardFrame = LoadOne("UI/UI_CardFrame");
            cat.UiSlotFrame = LoadOne("UI/UI_SlotFrame");
            cat.UiSlotSelected = LoadOne("UI/UI_SlotSelected");
            cat.UiButtonPrimary = LoadOne("UI/UI_ButtonPrimary");
            cat.UiButtonDefault = LoadOne("UI/UI_ButtonDefault");
            cat.UiButtonDanger = LoadOne("UI/UI_ButtonDanger");
            cat.UiBossBannerFrame = LoadOne("UI/UI_BossBannerFrame");
            cat.UiBarFrame = LoadOne("UI/UI_BarFrame");
            cat.UiBarFillWhite = LoadOne("UI/UI_BarFillWhite");
            cat.UiHeaderRibbon = LoadOne("UI/UI_HeaderRibbon");
            cat.UiHudMedallion = LoadOne("UI/UI_HudMedallion");
            cat.UiKeycapBadge = LoadOne("UI/UI_KeycapBadge");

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
            cat.IconFlint = LoadOne("Icons/Icon_Flint");
            cat.IconLeather = LoadOne("Icons/Icon_Leather");
            cat.IconRawMeat = LoadOne("Icons/Icon_RawMeat");
            cat.IconCookedMeat = LoadOne("Icons/Icon_CookedMeat");
            cat.IconPotion = LoadOne("Icons/Icon_Potion");
            cat.IconArmorTunic = LoadOne("Icons/Icon_ArmorTunic");
            cat.IconBoots = LoadOne("Icons/Icon_Boots");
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
            Debug.Log("[SpriteCatalogBuilder] Built complete SpriteCatalog at " + CatalogPath);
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
