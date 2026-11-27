using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  The seven UI sprites, loaded once.
    //  Every panel, button and wash in the game is one of these tinted, which is why the whole dossier look is 40 kB of PNG.
    public static class UiSprites
    {
        public static Sprite Panel { get; private set; }
        public static Sprite PanelBorder { get; private set; }
        public static Sprite Button { get; private set; }
        public static Sprite ButtonBorder { get; private set; }
        public static Sprite White { get; private set; }
        public static Sprite Vignette { get; private set; }
        public static Sprite Glow { get; private set; }

        static bool loaded;

        public static void Load()
        {
            if (loaded) return;
            loaded = true;

            Panel = Load("Sprites/UI/ui_panel");
            PanelBorder = Load("Sprites/UI/ui_panel_border");
            Button = Load("Sprites/UI/ui_button");
            ButtonBorder = Load("Sprites/UI/ui_button_border");
            White = Load("Sprites/UI/ui_white");
            Vignette = Load("Sprites/UI/ui_vignette");
            Glow = Load("Sprites/UI/ui_glow");
        }

        static Sprite Load(string path)
        {
            Sprite sprite = Resources.Load<Sprite>(path);
            if (sprite == null) Debug.LogWarning("[DEEPCURRENT] Missing UI sprite: " + path);
            return sprite;
        }
    }
}
