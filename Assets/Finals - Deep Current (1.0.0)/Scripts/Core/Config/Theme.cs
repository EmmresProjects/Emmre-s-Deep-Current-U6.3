using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  The palette from the HTML CSS variables (--abyss, --cyan, --amber ...).
    //  Art, UI and FX all read their color from here, so a retune is one file.
    //  Only the entries something actually reads live here: the enemy tint table is owned by EnemyCatalog (one signal per kind, shared with the telegraph rings) and the two full-screen washes own their own colors, so the palette never disagrees with them.
    public class Theme : ScriptableObject
    {
        [Header("Ground")]
        public Color abyss = Hex(0x020A10);
        public Color deep = Hex(0x052029);
        public Color panel = Hex(0x04161E, 0.82f);

        [Header("Ink")]
        public Color cyan = Hex(0x3DF2CF);
        public Color cyanSoft = Hex(0x7DF5DD);
        public Color mint = Hex(0x2FE8BD);
        public Color ice = Hex(0xD9F6F0);
        public Color iceBright = Hex(0xEAFFF8);
        public Color amber = Hex(0xFFC24B);
        public Color coral = Hex(0xFF6A4D);
        public Color onAmber = Hex(0x180E00);

        [Header("World FX")]
        public Color bubble = Hex(0x9FD8D2);
        public Color snow = Hex(0x9FD8D2);
        public Color muzzle = Hex(0x9FFCE6);
        public Color hitSpark = Hex(0xBFFEF0);
        public Color deathBurst = Hex(0x8FFFE6);
        public Color scoreText = Hex(0xFFD166);
        public Color orb = Hex(0x5CF7E0);

        public static Color Hex(int rgb, float alpha = 1f)
        {
            return new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, alpha);
        }

        public static Theme CreateDefault()
        {
            return CreateInstance<Theme>();
        }
    }
}
