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
            cat.NeneshRun = LoadSeq("Nenesh/Nenesh_Run", 6);
            cat.NeneshJump = LoadSeq("Nenesh/Nenesh_Jump", 3);
            cat.NeneshDoubleJump = LoadSeq("Nenesh/Nenesh_DoubleJump", 4);
            cat.NeneshFall = LoadSeq("Nenesh/Nenesh_Fall", 2);
            cat.NeneshLand = LoadSeq("Nenesh/Nenesh_Land", 2);
            cat.NeneshAttack = LoadSeq("Nenesh/Nenesh_Attack", 4);
            cat.NeneshAttack2 = LoadSeq("Nenesh/Nenesh_Attack2", 4);
            cat.NeneshBlock = LoadSeq("Nenesh/Nenesh_Block", 2);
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
            cat.ArcherWalk = LoadSeq("Archer/Archer_Walk", 6);
            cat.ArcherAim = LoadSeq("Archer/Archer_Aim", 3);
            cat.ArcherShoot = LoadSeq("Archer/Archer_Shoot", 3);
            cat.ArcherStagger = LoadSeq("Archer/Archer_Stagger", 1);

            cat.WildWolfIdle = LoadSeq("WildWolf/WildWolf_Idle", 4);
            cat.WildWolfRun = LoadSeq("WildWolf/WildWolf_Run", 6);
            cat.WildWolfTelegraph = LoadSeq("WildWolf/WildWolf_Telegraph", 3);
            cat.WildWolfLunge = LoadSeq("WildWolf/WildWolf_Lunge", 4);

            cat.BoarIdle = LoadSeq("WildBoar/Boar_Idle", 3);
            cat.BoarWalk = LoadSeq("WildBoar/Boar_Walk", 6);
            cat.BoarTelegraph = LoadSeq("WildBoar/Boar_Telegraph", 2);
            cat.BoarCharge = LoadSeq("WildBoar/Boar_Charge", 4);

            cat.SkeletonIdle = LoadSeq("Skeleton/Skeleton_Idle", 4);
            cat.SkeletonWalk = LoadSeq("Skeleton/Skeleton_Walk", 6);
            cat.SkeletonRun = LoadSeq("Skeleton/Skeleton_Run", 6);
            cat.SkeletonTelegraph = LoadSeq("Skeleton/Skeleton_Telegraph", 2);
            cat.SkeletonAttack = LoadSeq("Skeleton/Skeleton_Attack", 3);

            cat.GreatWolfIdle = LoadSeq("GreatWolf/GreatWolf_Idle", 4);
            cat.GreatWolfTelegraph = LoadSeq("GreatWolf/GreatWolf_Telegraph", 3);
            cat.GreatWolfCharge = LoadSeq("GreatWolf/GreatWolf_Charge", 6);
            cat.GreatWolfLeap = LoadSeq("GreatWolf/GreatWolf_Leap", 3);
            cat.GreatWolfSlam = LoadSeq("GreatWolf/GreatWolf_Slam", 2);
            cat.GreatWolfHowl = LoadSeq("GreatWolf/GreatWolf_Howl", 4);
            cat.GreatWolfStagger = LoadSeq("GreatWolf/GreatWolf_Stagger", 2);

            cat.SwampFrogIdle = LoadSeq("SwampFrog/SwampFrog_Idle", 4);
            cat.SwampFrogHop = LoadSeq("SwampFrog/SwampFrog_Hop", 4);
            cat.SwampFrogTelegraph = LoadSeq("SwampFrog/SwampFrog_Telegraph", 2);
            cat.SwampFrogTongue = LoadSeq("SwampFrog/SwampFrog_Tongue", 3);
            cat.SwampFrogStagger = LoadSeq("SwampFrog/SwampFrog_Stagger", 2);

            cat.FrogKingIdle = LoadSeq("FrogKing/FrogKing_Idle", 4);
            cat.FrogKingTelegraph = LoadSeq("FrogKing/FrogKing_Telegraph", 3);
            cat.FrogKingTongue = LoadSeq("FrogKing/FrogKing_Tongue", 3);
            cat.FrogKingLeap = LoadSeq("FrogKing/FrogKing_Leap", 3);
            cat.FrogKingSlam = LoadSeq("FrogKing/FrogKing_Slam", 2);
            cat.FrogKingSpit = LoadSeq("FrogKing/FrogKing_Spit", 3);
            cat.FrogKingStagger = LoadSeq("FrogKing/FrogKing_Stagger", 2);

            cat.DeerIdle = LoadSeq("Fauna/Deer_Idle", 4);
            cat.DeerRun = LoadSeq("Fauna/Deer_Run", 6);
            cat.RabbitIdle = LoadSeq("Fauna/Rabbit_Idle", 3);
            cat.RabbitHop = LoadSeq("Fauna/Rabbit_Hop", 6);
            cat.BirdFly = LoadSeq("Fauna/Bird_Fly", 6);
            cat.FishSwim = LoadSeq("Fauna/Fish_Swim", 4);
            cat.SicseIdle = LoadSeq("Fauna/Sicse_Idle", 4);
            cat.SicseHop = LoadSeq("Fauna/Sicse_Hop", 6);
            cat.NpcBlacksmith = LoadSeq("NPCs/Npc_Blacksmith", 7);
            cat.NpcChef = LoadSeq("NPCs/Npc_Chef", 4);
            cat.NpcMerchant = LoadSeq("NPCs/Npc_Merchant", 4);
            cat.PortraitNenesh = LoadOne("Nenesh/Portrait_Nenesh");
            cat.PortraitBlacksmith = LoadOne("NPCs/Portrait_Blacksmith");
            cat.PortraitChef = LoadOne("NPCs/Portrait_Chef");
            cat.PortraitMerchant = LoadOne("NPCs/Portrait_Merchant");

            cat.BgForestSky = LoadOne("Environment/Bg_ForestSky8Bit");
            cat.BgCloudDriftA = LoadOne("Environment/Bg_CloudDriftA");
            cat.BgCloudDriftB = LoadOne("Environment/Bg_CloudDriftB");
            cat.BgMountainRidgeFar = LoadOne("Environment/Bg_MountainRidgeFar");
            cat.BgForestTreesFar = LoadOne("Environment/Bg_ForestTreesFar");
            cat.BgForestTreesMid = LoadOne("Environment/Bg_ForestTreesMid");
            cat.BgCastleSilhouette = LoadOne("Environment/Bg_CastleSilhouette");
            cat.BgCanopyLightShafts = LoadOne("Environment/Bg_CanopyLightShafts");
            cat.FgSilhouetteBush = LoadOne("Environment/Fg_SilhouetteBush");

            cat.BgSwampSky = LoadOne("Environment/Bg_SwampSky");
            cat.BgSwampMistCloud = LoadOne("Environment/Bg_SwampMistCloud");
            cat.BgSwampTreesFar = LoadOne("Environment/Bg_SwampTreesFar");
            cat.BgSwampTreesMid = LoadOne("Environment/Bg_SwampTreesMid");
            cat.BgSwampLightShafts = LoadOne("Environment/Bg_SwampLightShafts");
            cat.FgSwampReeds = LoadOne("Environment/Fg_SwampReeds");

            cat.TileForestGround = LoadOne("Environment/Tile_ForestGround");
            cat.TileSubSoilDeep = LoadOne("Environment/Tile_SubSoilDeep");
            cat.TileForestPlatform = LoadOne("Environment/Tile_ForestPlatform");
            cat.TileCaveStone = LoadOne("Environment/Tile_CaveStone");
            cat.TileCaveBgBrick = LoadOne("Environment/Tile_CaveBgBrick");

            cat.TileSwampMudGround = LoadOne("Environment/Tile_SwampMudGround");
            cat.TileSwampSubMud = LoadOne("Environment/Tile_SwampSubMud");
            cat.TileSwampBoardwalk = LoadOne("Environment/Tile_SwampBoardwalk");
            cat.TileSwampStoneGround = LoadOne("Environment/Tile_SwampStoneGround");
            cat.TileSwampCaveRock = LoadOne("Environment/Tile_SwampCaveRock");
            cat.TileSwampCaveWall = LoadOne("Environment/Tile_SwampCaveWall");
            cat.TileLilyPadPlatform = LoadOne("Environment/Tile_LilyPadPlatform");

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

            cat.PropSwampCypress = LoadOne("Environment/Prop_SwampCypress");
            cat.PropSwampWillow = LoadOne("Environment/Prop_SwampWillow");
            cat.PropCattails = LoadOne("Environment/Prop_Cattails");
            cat.PropSwampShrooms = LoadOne("Environment/Prop_SwampShrooms");
            cat.PropSwampArch = LoadOne("Environment/Prop_SwampArch");
            cat.PropSwampCliffSupport = LoadOne("Environment/Prop_SwampCliffSupport");
            cat.PropBogBubble = LoadSeq("Environment/Prop_BogBubble", 3);
            cat.PropSwampSignpost = LoadOne("Environment/Prop_SwampSignpost");
            cat.PropSwampTotem = LoadOne("Environment/Prop_SwampTotem");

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
            cat.VfxFrogTongue = LoadOne("VFX/VFX_FrogTongue");
            cat.VfxAcidOrb = LoadOne("VFX/VFX_AcidOrb");
            cat.VfxAcidOrbParry = LoadOne("VFX/VFX_AcidOrb_Parry");
            cat.VfxMudWave = LoadOne("VFX/VFX_MudWave");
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
            cat.IconIronSword = LoadOne("Icons/Icon_IronSword");
            cat.IconReinforcedBuckler = LoadOne("Icons/Icon_ReinforcedBuckler");
            cat.IconGambeson = LoadOne("Icons/Icon_Gambeson");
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

            // ===== Nenesh shield-jump, Yeti air moves, Level 5 Caldera =====
            cat.DragonBreath = LoadSeq("Dragon/Dragon_Breath", 3);
            cat.DragonBreathCharge = LoadSeq("Dragon/Dragon_BreathCharge", 2);
            cat.DragonClaw = LoadSeq("Dragon/Dragon_Claw", 6);
            cat.DragonDeath = LoadSeq("Dragon/Dragon_Death", 6);
            cat.DragonHurt = LoadSeq("Dragon/Dragon_Hurt", 3);
            cat.DragonIdle = LoadSeq("Dragon/Dragon_Idle", 4);
            cat.DragonLand = LoadSeq("Dragon/Dragon_Land", 1);
            cat.DragonTail = LoadSeq("Dragon/Dragon_Tail", 6);
            cat.LavaGoblinAttack = LoadSeq("LavaGoblin/LavaGoblin_Attack", 3);
            cat.LavaGoblinIdle = LoadSeq("LavaGoblin/LavaGoblin_Idle", 4);
            cat.LavaGoblinStagger = LoadSeq("LavaGoblin/LavaGoblin_Stagger", 1);
            cat.LavaGoblinTelegraph = LoadSeq("LavaGoblin/LavaGoblin_Telegraph", 2);
            cat.LavaGoblinThrow = LoadSeq("LavaGoblin/LavaGoblin_Throw", 3);
            cat.LavaGoblinWalk = LoadSeq("LavaGoblin/LavaGoblin_Walk", 6);
            cat.MagmaGolemAttack = LoadSeq("MagmaGolem/MagmaGolem_Attack", 3);
            cat.MagmaGolemIdle = LoadSeq("MagmaGolem/MagmaGolem_Idle", 4);
            cat.MagmaGolemStagger = LoadSeq("MagmaGolem/MagmaGolem_Stagger", 1);
            cat.MagmaGolemTelegraph = LoadSeq("MagmaGolem/MagmaGolem_Telegraph", 2);
            cat.MagmaGolemWalk = LoadSeq("MagmaGolem/MagmaGolem_Walk", 6);
            cat.NeneshShieldFall = LoadSeq("Nenesh/Nenesh_ShieldFall", 1);
            cat.NeneshShieldJump = LoadSeq("Nenesh/Nenesh_ShieldJump", 3);
            cat.NeneshShieldLand = LoadSeq("Nenesh/Nenesh_ShieldLand", 1);
            cat.SalamanderBreath = LoadSeq("Salamander/Salamander_Breath", 3);
            cat.SalamanderIdle = LoadSeq("Salamander/Salamander_Idle", 3);
            cat.SalamanderStagger = LoadSeq("Salamander/Salamander_Stagger", 1);
            cat.SalamanderTelegraph = LoadSeq("Salamander/Salamander_Telegraph", 2);
            cat.SalamanderWalk = LoadSeq("Salamander/Salamander_Walk", 6);
            cat.YetiAirDash = LoadSeq("Yeti/Yeti_AirDash", 3);
            cat.YetiAirDashLand = LoadSeq("Yeti/Yeti_AirDashLand", 2);
            cat.YetiAirIcicle = LoadSeq("Yeti/Yeti_AirIcicle", 4);
            cat.YetiAirIcicleLand = LoadSeq("Yeti/Yeti_AirIcicleLand", 2);
            cat.YetiAirSlamDive = LoadSeq("Yeti/Yeti_AirSlamDive", 2);
            cat.YetiAirSlamImpact = LoadSeq("Yeti/Yeti_AirSlamImpact", 3);
            cat.YetiJumpCrouch = LoadSeq("Yeti/Yeti_JumpCrouch", 2);
            cat.YetiJumpFall = LoadSeq("Yeti/Yeti_JumpFall", 1);
            cat.YetiJumpLand = LoadSeq("Yeti/Yeti_JumpLand", 1);
            cat.YetiJumpRise = LoadSeq("Yeti/Yeti_JumpRise", 2);
            cat.YetiSpin = LoadSeq("Yeti/Yeti_Spin", 3);
            cat.YetiSpinLand = LoadSeq("Yeti/Yeti_SpinLand", 2);
            cat.BgCalderaSky = LoadOne("Environment/Bg_CalderaSky");
            cat.BgVolcanoFar = LoadOne("Environment/Bg_VolcanoFar");
            cat.BgBasaltMid = LoadOne("Environment/Bg_BasaltMid");
            cat.BgAshCloud = LoadOne("Environment/Bg_AshCloud");
            cat.FgBasaltSpikes = LoadOne("Environment/Fg_BasaltSpikes");
            cat.TileBasaltGround = LoadOne("Environment/Tile_BasaltGround");
            cat.TileBasaltSub = LoadOne("Environment/Tile_BasaltSub");
            cat.TileBasaltPlatform = LoadOne("Environment/Tile_BasaltPlatform");
            cat.TileObsidianCaveRock = LoadOne("Environment/Tile_ObsidianCaveRock");
            cat.TileObsidianCaveWall = LoadOne("Environment/Tile_ObsidianCaveWall");
            cat.PropLavaRock = LoadOne("Environment/Prop_LavaRock");
            cat.PropObsidianSpire = LoadOne("Environment/Prop_ObsidianSpire");
            cat.PropCharredTree = LoadOne("Environment/Prop_CharredTree");
            cat.PropFireVent = LoadOne("Environment/Prop_FireVent");
            cat.PropObsidianArch = LoadOne("Environment/Prop_ObsidianArch");
            cat.PropDragonStatue = LoadOne("Environment/Prop_DragonStatue");
            cat.PropCalderaCliffSupport = LoadOne("Environment/Prop_CalderaCliffSupport");
            cat.PropCalderaSign = LoadOne("Environment/Prop_CalderaSign");
            cat.PropEmberBrazier = LoadOne("Environment/Prop_EmberBrazier");
            cat.VfxFireball = LoadOne("VFX/VFX_Fireball");
            cat.VfxFireballParry = LoadOne("VFX/VFX_Fireball_Parry");
            cat.VfxDragonFireball = LoadOne("VFX/VFX_DragonFireball");
            cat.VfxFireWave = LoadOne("VFX/VFX_FireWave");
            cat.VfxMeteor = LoadOne("VFX/VFX_Meteor");
            cat.TileLava = LoadSeq("Environment/Tile_Lava", 3);
            cat.PropLavaFall = LoadSeq("Environment/Prop_LavaFall", 3);
            cat.VfxFirePillar = LoadSeq("VFX/VFX_FirePillar", 3);

            // ===== Boss defeat animations =====
            cat.GreatWolfDeath = LoadSeq("GreatWolf/GreatWolf_Death", 6);
            cat.FrogKingDeath = LoadSeq("FrogKing/FrogKing_Death", 6);
            cat.SandManDeath = LoadSeq("SandMan/SandMan_Death", 6);

            // ===== Level 4: Montaña =====
            cat.YetiIdle = LoadSeq("Yeti/Yeti_Idle", 4);
            cat.YetiWalk = LoadSeq("Yeti/Yeti_Walk", 6);
            cat.YetiRoar = LoadSeq("Yeti/Yeti_Roar", 3);
            cat.YetiPound = LoadSeq("Yeti/Yeti_Pound", 3);
            cat.YetiPoundRecover = LoadSeq("Yeti/Yeti_PoundRecover", 1);
            cat.YetiThrowWindup = LoadSeq("Yeti/Yeti_ThrowWindup", 3);
            cat.YetiThrow = LoadSeq("Yeti/Yeti_Throw", 3);
            cat.YetiStagger = LoadSeq("Yeti/Yeti_Stagger", 2);
            cat.SnowWolfIdle = LoadSeq("SnowWolf/SnowWolf_Idle", 4);
            cat.SnowWolfRun = LoadSeq("SnowWolf/SnowWolf_Run", 6);
            cat.SnowWolfTelegraph = LoadSeq("SnowWolf/SnowWolf_Telegraph", 3);
            cat.SnowWolfLunge = LoadSeq("SnowWolf/SnowWolf_Lunge", 4);
            cat.IceGoblinIdle = LoadSeq("IceGoblin/IceGoblin_Idle", 4);
            cat.IceGoblinWalk = LoadSeq("IceGoblin/IceGoblin_Walk", 6);
            cat.IceGoblinTelegraph = LoadSeq("IceGoblin/IceGoblin_Telegraph", 2);
            cat.IceGoblinAttack = LoadSeq("IceGoblin/IceGoblin_Attack", 3);
            cat.IceGoblinThrow = LoadSeq("IceGoblin/IceGoblin_Throw", 3);
            cat.IceGoblinStagger = LoadSeq("IceGoblin/IceGoblin_Stagger", 1);
            cat.BgSnowSky = LoadOne("Environment/Bg_SnowSky");
            cat.BgSnowPeaksFar = LoadOne("Environment/Bg_SnowPeaksFar");
            cat.BgSnowPinesMid = LoadOne("Environment/Bg_SnowPinesMid");
            cat.BgSnowMist = LoadOne("Environment/Bg_SnowMist");
            cat.FgSnowDrift = LoadOne("Environment/Fg_SnowDrift");
            cat.TileSnowGround = LoadOne("Environment/Tile_SnowGround");
            cat.TileSnowSubRock = LoadOne("Environment/Tile_SnowSubRock");
            cat.TileIceFloor = LoadOne("Environment/Tile_IceFloor");
            cat.TileIcePlatform = LoadOne("Environment/Tile_IcePlatform");
            cat.TileSnowWoodPlatform = LoadOne("Environment/Tile_SnowWoodPlatform");
            cat.TileIceCaveRock = LoadOne("Environment/Tile_IceCaveRock");
            cat.TileIceCaveWall = LoadOne("Environment/Tile_IceCaveWall");
            cat.PropSnowPine = LoadOne("Environment/Prop_SnowPine");
            cat.PropSnowPineSmall = LoadOne("Environment/Prop_SnowPineSmall");
            cat.PropSnowRock = LoadOne("Environment/Prop_SnowRock");
            cat.PropIceCrystal = LoadOne("Environment/Prop_IceCrystal");
            cat.PropFrozenLog = LoadOne("Environment/Prop_FrozenLog");
            cat.PropSnowman = LoadOne("Environment/Prop_Snowman");
            cat.PropMountainCabin = LoadOne("Environment/Prop_MountainCabin");
            cat.PropSnowSignpost = LoadOne("Environment/Prop_SnowSignpost");
            cat.PropIceArch = LoadOne("Environment/Prop_IceArch");
            cat.PropFrozenPillar = LoadOne("Environment/Prop_FrozenPillar");
            cat.PropSnowCliffSupport = LoadOne("Environment/Prop_SnowCliffSupport");
            cat.PropIcicle = LoadOne("Environment/Prop_Icicle");
            cat.PropIcicleCluster = LoadOne("Environment/Prop_IcicleCluster");
            cat.VfxIceSpear = LoadOne("VFX/VFX_IceSpear");
            cat.VfxIceBoulder = LoadOne("VFX/VFX_IceBoulder");
            cat.VfxIceBoulderParry = LoadOne("VFX/VFX_IceBoulder_Parry");
            cat.VfxIceShockwave = LoadOne("VFX/VFX_IceShockwave");
            cat.VfxSnowball = LoadOne("VFX/VFX_Snowball");

            // ===== Level 3: Desierto =====
            cat.SandManIdle = LoadSeq("SandMan/SandMan_Idle", 4);
            cat.SandManTelegraph = LoadSeq("SandMan/SandMan_Telegraph", 3);
            cat.SandManBreath = LoadSeq("SandMan/SandMan_Breath", 2);
            cat.SandManWindup = LoadSeq("SandMan/SandMan_Windup", 1);
            cat.SandManSlam = LoadSeq("SandMan/SandMan_Slam", 3);
            cat.SandManStagger = LoadSeq("SandMan/SandMan_Stagger", 2);
            cat.SandManEmerge = LoadSeq("SandMan/SandMan_Emerge", 4);

            cat.SandGolemIdle = LoadSeq("SandGolem/SandGolem_Idle", 4);
            cat.SandGolemWalk = LoadSeq("SandGolem/SandGolem_Walk", 4);
            cat.SandGolemTelegraph = LoadSeq("SandGolem/SandGolem_Telegraph", 2);
            cat.SandGolemAttack = LoadSeq("SandGolem/SandGolem_Attack", 3);
            cat.SandGolemStagger = LoadSeq("SandGolem/SandGolem_Stagger", 1);

            cat.BgDesertSky = LoadOne("Environment/Bg_DesertSky");
            cat.BgDesertDunesFar = LoadOne("Environment/Bg_DesertDunesFar");
            cat.BgDesertMesasMid = LoadOne("Environment/Bg_DesertMesasMid");
            cat.BgDesertHaze = LoadOne("Environment/Bg_DesertHaze");
            cat.FgDesertGrass = LoadOne("Environment/Fg_DesertGrass");
            cat.TileDesertSandGround = LoadOne("Environment/Tile_DesertSandGround");
            cat.TileDesertSubSand = LoadOne("Environment/Tile_DesertSubSand");
            cat.TileDesertRuinFloor = LoadOne("Environment/Tile_DesertRuinFloor");
            cat.TileSandstonePlatform = LoadOne("Environment/Tile_SandstonePlatform");
            cat.TileDesertCaveRock = LoadOne("Environment/Tile_DesertCaveRock");
            cat.TileDesertCaveWall = LoadOne("Environment/Tile_DesertCaveWall");
            cat.PropSaguaro = LoadOne("Environment/Prop_Saguaro");
            cat.PropCactusSmall = LoadOne("Environment/Prop_CactusSmall");
            cat.PropDesertRock = LoadOne("Environment/Prop_DesertRock");
            cat.PropBones = LoadOne("Environment/Prop_Bones");
            cat.PropSandColumn = LoadOne("Environment/Prop_SandColumn");
            cat.PropObelisk = LoadOne("Environment/Prop_Obelisk");
            cat.PropPalmTree = LoadOne("Environment/Prop_PalmTree");
            cat.PropDesertTent = LoadOne("Environment/Prop_DesertTent");
            cat.PropSandArch = LoadOne("Environment/Prop_SandArch");
            cat.PropDesertSignpost = LoadOne("Environment/Prop_DesertSignpost");
            cat.PropDesertTotem = LoadOne("Environment/Prop_DesertTotem");
            cat.PropDesertCliffSupport = LoadOne("Environment/Prop_DesertCliffSupport");
            cat.PropClayPot = LoadOne("Environment/Prop_ClayPot");
            cat.PropTumbleweed = LoadOne("Environment/Prop_Tumbleweed");
            cat.PropQuicksand = LoadSeq("Environment/Prop_Quicksand", 3);
            cat.VfxSandWave = LoadOne("VFX/VFX_SandWave");
            cat.VfxSandBolt = LoadOne("VFX/VFX_SandBolt");
            cat.VfxSandBoltParry = LoadOne("VFX/VFX_SandBolt_Parry");
            cat.VfxSandTornado = LoadSeq("VFX/VFX_SandTornado", 3);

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
