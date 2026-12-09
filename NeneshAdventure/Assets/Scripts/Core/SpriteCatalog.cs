using UnityEngine;

namespace NeneshAdventure.Core
{
    /// <summary>
    /// ScriptableObject catalog holding all 8-bit sprites, animations, environment props,
    /// VFX, custom UI 9-slice frames, icons, and biome cards. Loaded from Resources/SpriteCatalog.asset.
    /// </summary>
    [CreateAssetMenu(menuName = "NeneshAdventure/Sprite Catalog", fileName = "SpriteCatalog")]
    public class SpriteCatalog : ScriptableObject
    {
        static SpriteCatalog _cached;
        public static SpriteCatalog Load()
        {
            if (_cached == null)
                _cached = Resources.Load<SpriteCatalog>("SpriteCatalog");
            return _cached;
        }

        [Header("Nenesh (8-Bit)")]
        public Sprite[] NeneshIdle;
        public Sprite[] NeneshRun;
        public Sprite[] NeneshJump;
        public Sprite[] NeneshDoubleJump;
        public Sprite[] NeneshFall;
        public Sprite[] NeneshLand;
        public Sprite[] NeneshAttack;
        public Sprite[] NeneshAttack2;
        public Sprite[] NeneshBlock;
        public Sprite[] NeneshParry;
        public Sprite[] NeneshDash;
        public Sprite[] NeneshHurt;
        public Sprite[] NeneshHeal;

        [Header("Raider / Bandido")]
        public Sprite[] RaiderIdle;
        public Sprite[] RaiderWalk;
        public Sprite[] RaiderTelegraph;
        public Sprite[] RaiderAttack;
        public Sprite[] RaiderStagger;

        [Header("Archer / Arquero")]
        public Sprite[] ArcherIdle;
        public Sprite[] ArcherWalk;
        public Sprite[] ArcherAim;
        public Sprite[] ArcherShoot;
        public Sprite[] ArcherStagger;

        [Header("Wild Wolf")]
        public Sprite[] WildWolfIdle;
        public Sprite[] WildWolfRun;
        public Sprite[] WildWolfTelegraph;
        public Sprite[] WildWolfLunge;

        [Header("Wild Boar / Jabali")]
        public Sprite[] BoarIdle;
        public Sprite[] BoarWalk;
        public Sprite[] BoarTelegraph;
        public Sprite[] BoarCharge;

        [Header("Skeleton (Cave)")]
        public Sprite[] SkeletonIdle;
        public Sprite[] SkeletonWalk;
        public Sprite[] SkeletonRun;
        public Sprite[] SkeletonTelegraph;
        public Sprite[] SkeletonAttack;

        [Header("Great Wolf Boss")]
        public Sprite[] GreatWolfIdle;
        public Sprite[] GreatWolfTelegraph;
        public Sprite[] GreatWolfCharge;
        public Sprite[] GreatWolfLeap;
        public Sprite[] GreatWolfSlam;
        public Sprite[] GreatWolfHowl;
        public Sprite[] GreatWolfStagger;

        [Header("Level 2 Swamp Enemies & Frog King Boss")]
        public Sprite[] SwampFrogIdle;
        public Sprite[] SwampFrogHop;
        public Sprite[] SwampFrogTelegraph;
        public Sprite[] SwampFrogTongue;
        public Sprite[] SwampFrogStagger;
        public Sprite[] FrogKingIdle;
        public Sprite[] FrogKingTelegraph;
        public Sprite[] FrogKingTongue;
        public Sprite[] FrogKingLeap;
        public Sprite[] FrogKingSlam;
        public Sprite[] FrogKingSpit;
        public Sprite[] FrogKingStagger;

        [Header("Fauna & Friendly NPCs")]
        public Sprite[] DeerIdle;
        public Sprite[] DeerRun;
        public Sprite[] RabbitIdle;
        public Sprite[] RabbitHop;
        public Sprite[] BirdFly;
        public Sprite[] FishSwim;
        public Sprite[] SicseIdle;
        public Sprite[] SicseHop;
        public Sprite[] NpcBlacksmith;
        public Sprite[] NpcChef;
        public Sprite[] NpcMerchant;
        public Sprite PortraitNenesh;
        public Sprite PortraitBlacksmith;
        public Sprite PortraitChef;
        public Sprite PortraitMerchant;

        [Header("Environment & Tiles")]
        public Sprite BgForestSky;
        public Sprite BgCloudDriftA;
        public Sprite BgCloudDriftB;
        public Sprite BgMountainRidgeFar;
        public Sprite BgForestTreesFar;
        public Sprite BgForestTreesMid;
        public Sprite BgCastleSilhouette;
        public Sprite BgCanopyLightShafts;
        public Sprite FgSilhouetteBush;

        public Sprite BgSwampSky;
        public Sprite BgSwampMistCloud;
        public Sprite BgSwampTreesFar;
        public Sprite BgSwampTreesMid;
        public Sprite BgSwampLightShafts;
        public Sprite FgSwampReeds;

        public Sprite TileForestGround;
        public Sprite TileSubSoilDeep;
        public Sprite TileForestPlatform;
        public Sprite TileCaveStone;
        public Sprite TileCaveBgBrick;

        public Sprite TileSwampMudGround;
        public Sprite TileSwampSubMud;
        public Sprite TileSwampBoardwalk;
        public Sprite TileSwampStoneGround;
        public Sprite TileSwampCaveRock;
        public Sprite TileSwampCaveWall;
        public Sprite TileLilyPadPlatform;

        public Sprite[] PropCampfire;
        public Sprite[] PropWallTorch;
        public Sprite[] PropLanternPost;
        public Sprite PropHeroTreeOak;
        public Sprite PropHeroTreePine;
        public Sprite PropBushBerry;
        public Sprite PropFernCluster;
        public Sprite PropMushrooms;
        public Sprite PropMossyRock;
        public Sprite PropRuinedPillar;
        public Sprite PropWoodenFence;
        public Sprite PropSignpost;
        public Sprite PropArenaTotem;
        public Sprite PropStalactite;
        public Sprite PropStalagmite;
        public Sprite PropCliffSupport;
        public Sprite[] PropThornBramble;
        public Sprite PropWoodenSupport;
        public Sprite PropCrystalCluster;

        public Sprite PropSwampCypress;
        public Sprite PropSwampWillow;
        public Sprite PropCattails;
        public Sprite PropSwampShrooms;
        public Sprite PropSwampArch;
        public Sprite PropSwampCliffSupport;
        public Sprite[] PropBogBubble;
        public Sprite PropSwampSignpost;
        public Sprite PropSwampTotem;

        public Sprite PropOreCoal;
        public Sprite PropOreGold;
        public Sprite PropWoodLog;
        public Sprite PropCaveArch;
        public Sprite PropBossGate;
        public Sprite PropExitSign;

        [Header("VFX & Projectiles")]
        public Sprite[] VfxSmoke;
        public Sprite[] VfxSlash;
        public Sprite[] VfxSlashGold;
        public Sprite[] VfxDustPuff;
        public Sprite VfxExclaim;
        public Sprite VfxParrySpark;
        public Sprite VfxShockwave;
        public Sprite VfxWindClaw;
        public Sprite VfxWindClawParry;
        public Sprite VfxSoftGlow;
        public Sprite VfxRoarRing;
        public Sprite VfxFrogTongue;
        public Sprite VfxAcidOrb;
        public Sprite VfxAcidOrbParry;
        public Sprite VfxMudWave;
        public Sprite ProjArrow;

        [Header("Custom 9-Slice UI")]
        public Sprite UiPanelFrame;
        public Sprite UiCardFrame;
        public Sprite UiSlotFrame;
        public Sprite UiSlotSelected;
        public Sprite UiButtonPrimary;
        public Sprite UiButtonDefault;
        public Sprite UiButtonDanger;
        public Sprite UiBossBannerFrame;
        public Sprite UiBarFrame;
        public Sprite UiBarFillWhite;
        public Sprite UiHeaderRibbon;
        public Sprite UiHudMedallion;
        public Sprite UiKeycapBadge;

        [Header("Icons & UI")]
        public Sprite UiTitleLogo;
        public Sprite IconHeart;
        public Sprite IconDash;
        public Sprite IconShield;
        public Sprite IconStick;
        public Sprite IconBarrelLid;
        public Sprite IconPickaxe;
        public Sprite IconGold;
        public Sprite IconWood;
        public Sprite IconCoal;
        public Sprite IconStone;
        public Sprite IconRope;
        public Sprite IconFlint;
        public Sprite IconLeather;
        public Sprite IconRawMeat;
        public Sprite IconCookedMeat;
        public Sprite IconPotion;
        public Sprite IconArmorTunic;
        public Sprite IconBoots;
        public Sprite IconLock;
        public Sprite IconSword;
        public Sprite IconIronSword;
        public Sprite IconReinforcedBuckler;
        public Sprite IconGambeson;
        public Sprite IconAxe;
        public Sprite IconBackpack;

        [Header("Biome Cards (1..6)")]
        public Sprite[] BiomeCards;

        [Header("Level 4 — Montaña: Yeti (Boss)")]
        public Sprite[] YetiIdle;

        [Header("Nenesh — Shield Jump")]
        public Sprite[] NeneshShieldJump;
        public Sprite[] NeneshShieldFall;
        public Sprite[] NeneshShieldLand;

        [Header("Yeti — Air moves")]
        public Sprite[] YetiJumpCrouch;
        public Sprite[] YetiJumpRise;
        public Sprite[] YetiJumpFall;
        public Sprite[] YetiJumpLand;
        public Sprite[] YetiAirSlamDive;
        public Sprite[] YetiAirSlamImpact;
        public Sprite[] YetiAirIcicle;
        public Sprite[] YetiAirIcicleLand;
        public Sprite[] YetiSpin;
        public Sprite[] YetiSpinLand;
        public Sprite[] YetiAirDash;
        public Sprite[] YetiAirDashLand;

        [Header("Level 5 — Caldera: Dragon (Boss)")]
        public Sprite[] DragonIdle;
        public Sprite[] DragonLand;
        public Sprite[] DragonBreathCharge;
        public Sprite[] DragonBreath;
        public Sprite[] DragonClaw;
        public Sprite[] DragonTail;
        public Sprite[] DragonHurt;
        public Sprite[] DragonDeath;

        [Header("Level 5 — Caldera: Enemies")]
        public Sprite[] LavaGoblinIdle;
        public Sprite[] LavaGoblinWalk;
        public Sprite[] LavaGoblinTelegraph;
        public Sprite[] LavaGoblinAttack;
        public Sprite[] LavaGoblinThrow;
        public Sprite[] LavaGoblinStagger;
        public Sprite[] SalamanderIdle;
        public Sprite[] SalamanderWalk;
        public Sprite[] SalamanderTelegraph;
        public Sprite[] SalamanderBreath;
        public Sprite[] SalamanderStagger;
        public Sprite[] MagmaGolemIdle;
        public Sprite[] MagmaGolemWalk;
        public Sprite[] MagmaGolemTelegraph;
        public Sprite[] MagmaGolemAttack;
        public Sprite[] MagmaGolemStagger;

        [Header("Level 5 — Caldera: Environment")]
        public Sprite BgCalderaSky;
        public Sprite BgVolcanoFar;
        public Sprite BgBasaltMid;
        public Sprite BgAshCloud;
        public Sprite FgBasaltSpikes;
        public Sprite TileBasaltGround;
        public Sprite TileBasaltSub;
        public Sprite[] TileLava;
        public Sprite TileBasaltPlatform;
        public Sprite TileObsidianCaveRock;
        public Sprite TileObsidianCaveWall;
        public Sprite PropLavaRock;
        public Sprite PropObsidianSpire;
        public Sprite PropCharredTree;
        public Sprite[] PropLavaFall;
        public Sprite PropFireVent;
        public Sprite PropObsidianArch;
        public Sprite PropDragonStatue;
        public Sprite PropCalderaCliffSupport;
        public Sprite PropCalderaSign;
        public Sprite PropEmberBrazier;
        public Sprite VfxFireball;
        public Sprite VfxFireballParry;
        public Sprite VfxDragonFireball;
        public Sprite VfxFireWave;
        public Sprite VfxMeteor;
        public Sprite[] VfxFirePillar;

        [Header("Boss Defeat Animations")]
        public Sprite[] GreatWolfDeath;
        public Sprite[] FrogKingDeath;
        public Sprite[] SandManDeath;

        public Sprite[] YetiWalk;
        public Sprite[] YetiRoar;
        public Sprite[] YetiPound;
        public Sprite[] YetiPoundRecover;
        public Sprite[] YetiThrowWindup;
        public Sprite[] YetiThrow;
        public Sprite[] YetiStagger;

        [Header("Level 4 — Montaña: Enemies")]
        public Sprite[] SnowWolfIdle;
        public Sprite[] SnowWolfRun;
        public Sprite[] SnowWolfTelegraph;
        public Sprite[] SnowWolfLunge;
        public Sprite[] IceGoblinIdle;
        public Sprite[] IceGoblinWalk;
        public Sprite[] IceGoblinTelegraph;
        public Sprite[] IceGoblinAttack;
        public Sprite[] IceGoblinThrow;
        public Sprite[] IceGoblinStagger;

        [Header("Level 4 — Montaña: Environment")]
        public Sprite BgSnowSky;
        public Sprite BgSnowPeaksFar;
        public Sprite BgSnowPinesMid;
        public Sprite BgSnowMist;
        public Sprite FgSnowDrift;
        public Sprite TileSnowGround;
        public Sprite TileSnowSubRock;
        public Sprite TileIceFloor;
        public Sprite TileIcePlatform;
        public Sprite TileSnowWoodPlatform;
        public Sprite TileIceCaveRock;
        public Sprite TileIceCaveWall;
        public Sprite PropSnowPine;
        public Sprite PropSnowPineSmall;
        public Sprite PropSnowRock;
        public Sprite PropIceCrystal;
        public Sprite PropFrozenLog;
        public Sprite PropSnowman;
        public Sprite PropMountainCabin;
        public Sprite PropSnowSignpost;
        public Sprite PropIceArch;
        public Sprite PropFrozenPillar;
        public Sprite PropSnowCliffSupport;
        public Sprite PropIcicle;
        public Sprite PropIcicleCluster;
        public Sprite VfxIceSpear;
        public Sprite VfxIceBoulder;
        public Sprite VfxIceBoulderParry;
        public Sprite VfxIceShockwave;
        public Sprite VfxSnowball;

        [Header("Level 3 — Desierto: Hombre Arena (Boss)")]
        public Sprite[] SandManIdle;
        public Sprite[] SandManTelegraph;
        public Sprite[] SandManBreath;
        public Sprite[] SandManWindup;
        public Sprite[] SandManSlam;
        public Sprite[] SandManStagger;
        public Sprite[] SandManEmerge;

        [Header("Level 3 — Desierto: Gólem de Arena")]
        public Sprite[] SandGolemIdle;
        public Sprite[] SandGolemWalk;
        public Sprite[] SandGolemTelegraph;
        public Sprite[] SandGolemAttack;
        public Sprite[] SandGolemStagger;

        [Header("Level 3 — Desierto: Environment")]
        public Sprite BgDesertSky;
        public Sprite BgDesertDunesFar;
        public Sprite BgDesertMesasMid;
        public Sprite BgDesertHaze;
        public Sprite FgDesertGrass;
        public Sprite TileDesertSandGround;
        public Sprite TileDesertSubSand;
        public Sprite TileDesertRuinFloor;
        public Sprite TileSandstonePlatform;
        public Sprite TileDesertCaveRock;
        public Sprite TileDesertCaveWall;
        public Sprite PropSaguaro;
        public Sprite PropCactusSmall;
        public Sprite PropDesertRock;
        public Sprite PropBones;
        public Sprite PropSandColumn;
        public Sprite PropObelisk;
        public Sprite PropPalmTree;
        public Sprite PropDesertTent;
        public Sprite PropSandArch;
        public Sprite PropDesertSignpost;
        public Sprite PropDesertTotem;
        public Sprite PropDesertCliffSupport;
        public Sprite PropClayPot;
        public Sprite PropTumbleweed;
        public Sprite[] PropQuicksand;
        public Sprite VfxSandWave;
        public Sprite VfxSandBolt;
        public Sprite VfxSandBoltParry;
        public Sprite[] VfxSandTornado;
    }
}
