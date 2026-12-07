using UnityEngine;

namespace NeneshAdventure.Core
{
    /// <summary>
    /// ScriptableObject catalog holding all 8-bit sprites, animations, environment props, VFX, icons, and biome cards.
    /// Loaded from Resources/SpriteCatalog.asset.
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
        public Sprite[] NeneshAttack;
        public Sprite[] NeneshBlock;
        public Sprite[] NeneshParry;
        public Sprite[] NeneshDash;
        public Sprite[] NeneshHurt;

        [Header("Raider / Bandido")]
        public Sprite[] RaiderIdle;
        public Sprite[] RaiderWalk;
        public Sprite[] RaiderTelegraph;
        public Sprite[] RaiderAttack;
        public Sprite[] RaiderStagger;

        [Header("Wild Wolf")]
        public Sprite[] WildWolfIdle;
        public Sprite[] WildWolfRun;
        public Sprite[] WildWolfTelegraph;
        public Sprite[] WildWolfLunge;

        [Header("Skeleton (Cave)")]
        public Sprite[] SkeletonIdle;
        public Sprite[] SkeletonWalk;
        public Sprite[] SkeletonAttack;

        [Header("Great Wolf Boss")]
        public Sprite[] GreatWolfIdle;
        public Sprite[] GreatWolfTelegraph;
        public Sprite[] GreatWolfCharge;
        public Sprite[] GreatWolfLeap;
        public Sprite[] GreatWolfSlam;
        public Sprite[] GreatWolfHowl;

        [Header("Fauna")]
        public Sprite[] DeerIdle;
        public Sprite[] BirdFly;
        public Sprite[] SicseIdle;

        [Header("Environment & Tiles")]
        public Sprite BgForestSky;
        public Sprite BgForestTreesFar;
        public Sprite BgForestTreesMid;
        public Sprite BgCastleSilhouette;
        public Sprite TileForestGround;
        public Sprite TileForestPlatform;
        public Sprite TileCaveStone;
        public Sprite[] PropCampfire;
        public Sprite PropOreCoal;
        public Sprite PropOreGold;
        public Sprite PropWoodLog;
        public Sprite PropCaveArch;
        public Sprite PropBossGate;
        public Sprite PropExitSign;

        [Header("VFX")]
        public Sprite[] VfxSmoke;
        public Sprite[] VfxSlash;
        public Sprite VfxExclaim;
        public Sprite VfxParrySpark;
        public Sprite VfxShockwave;
        public Sprite VfxWindClaw;
        public Sprite VfxWindClawParry;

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
        public Sprite IconLeather;
        public Sprite IconRawMeat;
        public Sprite IconCookedMeat;
        public Sprite IconPotion;
        public Sprite IconLock;
        public Sprite IconSword;
        public Sprite IconAxe;
        public Sprite IconBackpack;

        [Header("Biome Cards (1..6)")]
        public Sprite[] BiomeCards;
    }
}
