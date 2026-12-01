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
        public static readonly Color SkyStormTop = Hex("#1A1426");
        public static readonly Color SkyStormHorizon = Hex("#692247");
        public static readonly Color SkyStormBottom = Hex("#2B1942");

        // Ground & Environment
        public static readonly Color GrassGround = Hex("#5FA642");
        public static readonly Color GrassDark = Hex("#3A6E31");
        public static readonly Color Cobblestone = Hex("#B59D79");
        public static readonly Color CobbleWarm = Hex("#D1BA92");

        // Lighting & Shadows (never flat black or pure white)
        public static readonly Color SunWarmKey = Hex("#FFF0CC");
        public static readonly Color StormKey = Hex("#D9B8FF");
        public static readonly Color ShadowInk = Hex("#1A1426");
        public static readonly Color ShadowBandTint = Hex("#352852");
        public static readonly Color RimWarmGold = Hex("#FFE082");

        // Characters (Nenesh, Sicse, Raider)
        public static readonly Color NeneshTunic = Hex("#1D6A6E");
        public static readonly Color NeneshHair = Hex("#3B2318");
        public static readonly Color NeneshTrousers = Hex("#36454F");
        public static readonly Color CrimsonScarf = Hex("#C92B39");
        public static readonly Color SkinWarm = Hex("#F2C094");
        public static readonly Color LeatherBrown = Hex("#7A4928");
        public static readonly Color BedrollBlue = Hex("#4A7896");

        public static readonly Color SicseCream = Hex("#EFE8D1");
        public static readonly Color SicseHorn = Hex("#B87A3D");
        public static readonly Color SicseEarInner = Hex("#E89AA4");
        public static readonly Color SicseHoof = Hex("#3F2B1D");

        public static readonly Color RaiderSteel = Hex("#3D4554");
        public static readonly Color RaiderAmber = Hex("#C8762B");
        public static readonly Color RaiderSkin = Hex("#E5AC84");
        public static readonly Color BurlapSack = Hex("#B58E5A");

        // Props & Comic Accents
        public static readonly Color WoodProp = Hex("#8C532B");
        public static readonly Color WoodLight = Hex("#B87B48");
        public static readonly Color BrassGold = Hex("#F5B935");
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
