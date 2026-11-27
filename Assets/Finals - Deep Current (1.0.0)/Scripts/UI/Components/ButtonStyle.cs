using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  The three button looks from the HTML page: the amber primary, the cyan ghost and the coral exit.
    //  One struct, three presets, so a button never invents a colour.
    public struct ButtonStyle
    {
        public Color Face;
        public Color Ink;
        public Color Hover;
        public Color Pressed;
        public Color Glow;
        public float GlowAlpha;
        public bool Filled;

        public static ButtonStyle Primary(Theme theme)
        {
            return new ButtonStyle
            {
                Face = theme.amber,
                Ink = theme.onAmber,
                Hover = Theme.Hex(0xFFD06E),
                Pressed = Theme.Hex(0xE0A63C),
                Glow = Theme.Hex(0xFFC24B),
                GlowAlpha = 0.5f,
                Filled = true
            };
        }

        public static ButtonStyle Ghost(Theme theme)
        {
            return new ButtonStyle
            {
                Face = new Color(0f, 0f, 0f, 0f),
                Ink = theme.cyanSoft,
                Hover = Theme.Hex(0x0A2A33, 0.8f),
                Pressed = Theme.Hex(0x123D49, 0.9f),
                Glow = Theme.Hex(0x3DF2CF),
                GlowAlpha = 0.28f,
                Filled = false
            };
        }

        public static ButtonStyle Exit(Theme theme)
        {
            return new ButtonStyle
            {
                Face = new Color(0f, 0f, 0f, 0f),
                Ink = theme.coral,
                Hover = Theme.Hex(0x330A0A, 0.8f),
                Pressed = Theme.Hex(0x501212, 0.9f),
                Glow = Theme.Hex(0xFF6A4D),
                GlowAlpha = 0.28f,
                Filled = false
            };
        }
    }
}
