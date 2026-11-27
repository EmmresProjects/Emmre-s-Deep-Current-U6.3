using TMPro;
using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  The two bundled OFL fonts, turned into TMP assets at runtime so the package never depends on imported TMP assets (same trick as the HTML build).
    //  Bungee draws every title and number, Chakra Petch draws everything else.
    public static class FontLib
    {
        static TMP_FontAsset bungee;
        static TMP_FontAsset chakra;
        static TMP_FontAsset chakraBold;

        public static TMP_FontAsset Bungee
        {
            get
            {
                if (bungee == null) bungee = Create("Fonts/Bungee-Regular");
                return bungee;
            }
        }

        public static TMP_FontAsset Chakra
        {
            get
            {
                if (chakra == null) chakra = Create("Fonts/ChakraPetch-Regular");
                return chakra;
            }
        }

        public static TMP_FontAsset ChakraBold
        {
            get
            {
                if (chakraBold == null) chakraBold = Create("Fonts/ChakraPetch-Bold");
                return chakraBold;
            }
        }

        static TMP_FontAsset Create(string resourcePath)
        {
            Font font = Resources.Load<Font>(resourcePath);
            if (font == null)
            {
                Debug.LogWarning("[DEEPCURRENT] Font missing: " + resourcePath + ", falling back to TMP default.");
                return TMP_Settings.defaultFontAsset;
            }

            TMP_FontAsset asset = TMP_FontAsset.CreateFontAsset(font, 90, 9,
                UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 1024, 1024,
                AtlasPopulationMode.Dynamic, true);
            asset.name = font.name + " SDF (runtime)";
            return asset;
        }
    }
}
