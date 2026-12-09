using UnityEngine;

namespace NeneshAdventure.Core
{
    /// <summary>
    /// Single source of truth for the "Tupu Storybook Comic" (Cuphead x Hi-Fi Rush) art bible.
    /// Every material, light, particle, sky, and UI color reads from here.
    /// </summary>
    public static class Palette
    {
        // Sky & Atmosphere
        public static readonly Color SkyDayTop = Hex("#4CA8E8");
        public static readonly Color SkyDayHorizon = Hex("#FFECC2");
        public static readonly Color SkyDayBottom = Hex("#C6E8B5");
        public static readonly Color SkyForestTop = Hex("#2F6E62");
        public static readonly Color SkyForestHorizon = Hex("#A9D89E");
        public static readonly Color SkyStormTop = Hex("#1A1426");
        public static readonly Color SkyStormHorizon = Hex("#8A2D3B");
        public static readonly Color SkyStormBottom = Hex("#3A1D38");
        public static readonly Color SkyFireHorizon = Hex("#E85D2A");

        // Ground, Mountains & Architecture
        public static readonly Color GrassGround = Hex("#5FA642");
        public static readonly Color GrassDark = Hex("#36682E");
        public static readonly Color ForestFloor = Hex("#284B26");
        public static readonly Color Cobblestone = Hex("#B59D79");
        public static readonly Color CobbleWarm = Hex("#D1BA92");
        public static readonly Color DirtPath = Hex("#C79E6B");
        public static readonly Color RiverBlue = Hex("#52B2E8");
        public static readonly Color MountainRock = Hex("#68758C");
        public static readonly Color MountainDark = Hex("#485268");
        public static readonly Color SnowCap = Hex("#F4F7FC");
        public static readonly Color PlasterWall = Hex("#F3E5CC");
        public static readonly Color TimberBeam = Hex("#593720");
        public static readonly Color ThatchGold = Hex("#D9A64E");
        public static readonly Color RoofTerracotta = Hex("#B84A39");
        public static readonly Color StoneTower = Hex("#939AA8");
        public static readonly Color BoulderGray = Hex("#636066");

        // Lighting & Shadows (never flat black or pure white)
        public static readonly Color SunWarmKey = Hex("#FFF0CC");
        public static readonly Color ForestKey = Hex("#CBE8B0");
        public static readonly Color StormKey = Hex("#FFB899");
        public static readonly Color FireRimGlow = Hex("#FF7B29");
        public static readonly Color ShadowInk = Hex("#1A1426");
        public static readonly Color ShadowBandTint = Hex("#352852");
        public static readonly Color RimWarmGold = Hex("#FFE082");

        // Protagonist: Nenesh
        public static readonly Color NeneshTunic = Hex("#1D6A6E");
        public static readonly Color NeneshHair = Hex("#3B2318");
        public static readonly Color NeneshTrousers = Hex("#36454F");
        public static readonly Color CrimsonScarf = Hex("#C92B39");
        public static readonly Color SkinWarm = Hex("#F2C094");
        public static readonly Color LeatherBrown = Hex("#7A4928");
        public static readonly Color BedrollBlue = Hex("#4A7896");

        // Companion: Sicse & Fauna
        public static readonly Color SicseCream = Hex("#EFE8D1");
        public static readonly Color SicseHorn = Hex("#B87A3D");
        public static readonly Color SicseEarInner = Hex("#E89AA4");
        public static readonly Color SicseHoof = Hex("#3F2B1D");
        public static readonly Color ChickenWhite = Hex("#FAF3E3");
        public static readonly Color ChickenComb = Hex("#E33B2B");
        public static readonly Color ChickenBeak = Hex("#F5B935");
        public static readonly Color DeerFur = Hex("#B87A44");

        // Alert Villager Woman (stylized ~40% ref inspiration: blonde wavy hair, sky-blue eyes, cream laced dress)
        public static readonly Color BlondeWavy = Hex("#ECC978");
        public static readonly Color DressCream = Hex("#F7F1E5");
        public static readonly Color DressLace = Hex("#E6DEC8");
        public static readonly Color EyeSkyBlue = Hex("#52A2E8");
        public static readonly Color CheekRose = Hex("#F08A8A");

        // Villagers
        public static readonly Color VillagerOlive = Hex("#5D7D3E");
        public static readonly Color VillagerOchre = Hex("#CFA048");
        public static readonly Color VillagerRust = Hex("#A84B38");
        public static readonly Color VillagerBlue = Hex("#466D94");

        // Raiders & Shadows
        public static readonly Color RaiderSteel = Hex("#3D4554");
        public static readonly Color RaiderAmber = Hex("#C8762B");
        public static readonly Color RaiderSkin = Hex("#E5AC84");
        public static readonly Color ShadowCloak = Hex("#1E162B");
        public static readonly Color ShadowEyeGlow = Hex("#FFD438");
        public static readonly Color BurlapSack = Hex("#B58E5A");

        // Props, Fire & Comic Accents
        public static readonly Color WoodProp = Hex("#8C532B");
        public static readonly Color WoodLight = Hex("#B87B48");
        public static readonly Color BrassGold = Hex("#F5B935");
        public static readonly Color FireCore = Hex("#FFE44D");
        public static readonly Color FireOrange = Hex("#FF5E1F");
        public static readonly Color SmokePlume = Hex("#2D223B");
        public static readonly Color AccentComic = Hex("#FF4D2E");
        public static readonly Color ComicYellow = Hex("#FFE438");
        public static readonly Color UiCream = Hex("#FFF7E4");

        public static Color Hex(string hex)
        {
            if (ColorUtility.TryParseHtmlString(hex, out Color c))
                return c;
            return Color.magenta;
        }
    }
}
