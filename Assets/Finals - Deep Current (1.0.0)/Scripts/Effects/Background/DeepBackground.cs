using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  Everything behind the game, all of it from the HTML canvas: the gradient backdrop, four drifting light beams, 130 parallax marine-snow flakes, a passing leviathan silhouette, the arena border with its corner brackets, and the jellyfish drift that only shows on the title screen.
    //  It re-fits itself when the window changes, so the frame always fills the view.
    public class DeepBackground : MonoBehaviour
    {
        const int SnowCount = 130;
        const int BeamCount = 4;
        const int JellyCount = 5;
        const float BorderInset = 18f;

        class Flake
        {
            public SpriteRenderer Skin;
            public float X, Y, Depth, Phase;
        }

        class Jelly
        {
            public SpriteRenderer Skin;
            public float X, Y, DriftX, DriftY, Phase;
        }

        SpriteRenderer backdrop;
        SpriteRenderer whale;
        readonly SpriteRenderer[] beams = new SpriteRenderer[BeamCount];
        readonly Flake[] snow = new Flake[SnowCount];
        readonly Jelly[] jellies = new Jelly[JellyCount];
        readonly SpriteRenderer[] borderLines = new SpriteRenderer[4];
        readonly SpriteRenderer[] borderCorners = new SpriteRenderer[4];

        GameObject borderRoot;
        bool titleMode;
        bool silhouetteActive;
        float silhouetteTimer;
        float silX, silY, silVX, silScale, silPhase;
        int silDirection = 1;
        float lastHalfW = -1f;

        public static DeepBackground Create(Transform parent)
        {
            var host = new GameObject("Deep Background");
            host.transform.SetParent(parent, false);

            DeepBackground background = host.AddComponent<DeepBackground>();
            background.Build();
            return background;
        }

        void Build()
        {
            Sprite bgSprite = Resources.Load<Sprite>("Sprites/spr_bg");
            Sprite beamSprite = Resources.Load<Sprite>("Sprites/spr_beam");
            Sprite snowSprite = Resources.Load<Sprite>("Sprites/spr_snow");
            Sprite whaleSprite = Resources.Load<Sprite>("Sprites/spr_whale");
            Sprite jellySprite = Resources.Load<Sprite>("Sprites/spr_jelly");
            Sprite whiteSprite = Resources.Load<Sprite>("Sprites/spr_white");
            Sprite cornerSprite = Resources.Load<Sprite>("Sprites/spr_corner");

            backdrop = Make("BG", bgSprite, -100);

            for (int i = 0; i < BeamCount; i++) beams[i] = Make("Beam" + i, beamSprite, -90);

            for (int i = 0; i < SnowCount; i++)
            {
                var flake = new Flake();
                flake.Skin = Make("Snow" + i, snowSprite, 0);
                flake.Depth = Random.Range(0.3f, 1f);
                flake.Phase = Random.Range(0f, Mathf.PI * 2f);
                flake.X = Random.Range(-DefaultHalfW, DefaultHalfW);
                flake.Y = Random.Range(-DefaultHalfH, DefaultHalfH);

                flake.Skin.sortingOrder = flake.Depth > 0.8f ? 50 : -70;
                flake.Skin.color = new Color(0.624f, 0.847f, 0.824f, 0.22f + 0.4f * flake.Depth);

                float diameter = flake.Depth * 2.1f * 2f;
                flake.Skin.transform.localScale = Vector3.one * Mathf.Max(0.05f, diameter / Diameter(snowSprite));
                snow[i] = flake;
            }

            whale = Make("Silhouette", whaleSprite, -60);
            whale.gameObject.SetActive(false);
            silhouetteTimer = Random.Range(4f, 9f);

            for (int i = 0; i < JellyCount; i++)
            {
                var jelly = new Jelly();
                jelly.Skin = Make("Jelly" + i, jellySprite, 5);
                jelly.X = Random.Range(-DefaultHalfW, DefaultHalfW);
                jelly.Y = Random.Range(-DefaultHalfH, DefaultHalfH);
                jelly.DriftY = Random.Range(4f, 9f);
                jelly.DriftX = Random.Range(-4f, 4f);
                jelly.Phase = Random.Range(0f, Mathf.PI * 2f);

                float radius = Random.Range(10f, 20f);
                jelly.Skin.transform.localScale = Vector3.one * (radius / 15f);
                jelly.Skin.gameObject.SetActive(false);
                jellies[i] = jelly;
            }

            borderRoot = new GameObject("Arena Border");
            borderRoot.transform.SetParent(transform, false);

            for (int i = 0; i < 4; i++)
            {
                borderLines[i] = Make("BorderLine" + i, whiteSprite, -80);
                borderLines[i].transform.SetParent(borderRoot.transform, false);

                borderCorners[i] = Make("BorderCorner" + i, cornerSprite, -80);
                borderCorners[i].transform.SetParent(borderRoot.transform, false);
            }

            RebuildBounds();
        }

        static float DefaultHalfW { get { return 720f; } }
        static float DefaultHalfH { get { return 405f; } }

        SpriteRenderer Make(string name, Sprite sprite, int sortingOrder)
        {
            var host = new GameObject(name);
            host.transform.SetParent(transform, false);

            SpriteRenderer skin = host.AddComponent<SpriteRenderer>();
            skin.sprite = sprite;
            skin.sortingOrder = sortingOrder;
            return skin;
        }

        static float Diameter(Sprite sprite)
        {
            return sprite != null ? sprite.rect.width / sprite.pixelsPerUnit : 8f;
        }

        static ArenaBounds Bounds
        {
            get { return CameraFitter.Instance != null ? CameraFitter.Instance.Bounds : new ArenaBounds(DefaultHalfW, DefaultHalfH); }
        }

        // The title screen swaps the border for a drift of jellyfish.
        public void SetTitleMode(bool isOn)
        {
            titleMode = isOn;

            for (int i = 0; i < JellyCount; i++) jellies[i].Skin.gameObject.SetActive(isOn);
            if (borderRoot != null) borderRoot.SetActive(!isOn);
        }

        // Re-fits everything that is measured against the window.
        public void RebuildBounds()
        {
            ArenaBounds arena = Bounds;
            lastHalfW = arena.Half.x;

            if (backdrop != null && backdrop.sprite != null)
            {
                float spriteW = backdrop.sprite.rect.width / backdrop.sprite.pixelsPerUnit;
                float spriteH = backdrop.sprite.rect.height / backdrop.sprite.pixelsPerUnit;
                backdrop.transform.localScale = new Vector3((arena.Width + 20f) / spriteW, (arena.Height + 20f) / spriteH, 1f);
            }

            for (int i = 0; i < BeamCount; i++)
            {
                SpriteRenderer beam = beams[i];
                if (beam == null || beam.sprite == null) continue;

                float beamH = beam.sprite.rect.height / beam.sprite.pixelsPerUnit;
                float span = arena.Height * 0.75f + 20f;
                beam.transform.localScale = new Vector3(1f, span / beamH, 1f);
                beam.transform.localPosition = new Vector3(0f, (arena.Half.y + 20f) - span * 0.5f, 0f);
            }

            float width = arena.Width - BorderInset * 2f;
            float height = arena.Height - BorderInset * 2f;
            SetLine(borderLines[0], new Vector2(0f, arena.Half.y - BorderInset), new Vector2(width, 1.2f));
            SetLine(borderLines[1], new Vector2(0f, -arena.Half.y + BorderInset), new Vector2(width, 1.2f));
            SetLine(borderLines[2], new Vector2(-arena.Half.x + BorderInset, 0f), new Vector2(1.2f, height));
            SetLine(borderLines[3], new Vector2(arena.Half.x - BorderInset, 0f), new Vector2(1.2f, height));

            for (int i = 0; i < 4; i++)
                borderLines[i].color = new Color(0.239f, 0.949f, 0.812f, 0.16f);

            float armLength = Mathf.Min(40f, arena.Width * 0.05f);
            float armScale = armLength / 40f;
            PlaceCorner(0, new Vector2(-arena.Half.x + BorderInset, arena.Half.y - BorderInset), false, false, armScale);
            PlaceCorner(1, new Vector2(arena.Half.x - BorderInset, arena.Half.y - BorderInset), true, false, armScale);
            PlaceCorner(2, new Vector2(-arena.Half.x + BorderInset, -arena.Half.y + BorderInset), false, true, armScale);
            PlaceCorner(3, new Vector2(arena.Half.x - BorderInset, -arena.Half.y + BorderInset), true, true, armScale);
        }

        void SetLine(SpriteRenderer skin, Vector2 center, Vector2 size)
        {
            if (skin == null || skin.sprite == null) return;

            float spriteW = skin.sprite.rect.width / skin.sprite.pixelsPerUnit;
            float spriteH = skin.sprite.rect.height / skin.sprite.pixelsPerUnit;
            skin.transform.localPosition = center;
            skin.transform.localScale = new Vector3(size.x / spriteW, size.y / spriteH, 1f);
        }

        void PlaceCorner(int index, Vector2 corner, bool flipX, bool flipY, float scale)
        {
            SpriteRenderer skin = borderCorners[index];
            if (skin == null) return;

            skin.transform.localPosition = corner;
            skin.transform.localScale = new Vector3(flipX ? -scale : scale, flipY ? -scale : scale, 1f);
            skin.color = new Color(0.239f, 0.949f, 0.812f, 0.55f);
        }

        // One frame of everything behind the game.
        public void Tick(float deltaTime, float clock, Vector2 diverPos, bool diverVisible)
        {
            ArenaBounds arena = Bounds;
            if (Mathf.Abs(arena.Half.x - lastHalfW) > 0.5f) RebuildBounds();

            for (int i = 0; i < SnowCount; i++)
            {
                Flake flake = snow[i];
                flake.Y += (6f + 18f * flake.Depth) * deltaTime;
                flake.X += Mathf.Sin(clock * 0.6f + flake.Phase) * 5f * deltaTime;

                if (flake.Y > arena.Half.y + 12f)
                {
                    flake.Y = -arena.Half.y - 12f;
                    flake.X = Random.Range(-arena.Half.x, arena.Half.x);
                }
                if (flake.X < -arena.Half.x - 12f) flake.X = arena.Half.x + 12f;
                if (flake.X > arena.Half.x + 12f) flake.X = -arena.Half.x - 12f;

                float parallax = 0.03f * flake.Depth;
                flake.Skin.transform.localPosition = new Vector3(
                    flake.X - diverPos.x * parallax,
                    flake.Y - diverPos.y * parallax, 0f);
            }

            for (int i = 0; i < BeamCount; i++)
            {
                SpriteRenderer beam = beams[i];
                if (beam == null || beam.sprite == null) continue;

                float beamW = beam.sprite.rect.width / beam.sprite.pixelsPerUnit;
                float x = -arena.Half.x + arena.Width * (0.12f + 0.26f * i)
                        + Mathf.Sin(clock * 0.1f + i * 1.7f) * 60f;
                beam.transform.localPosition = new Vector3(x + beamW * 0.5f, beam.transform.localPosition.y, 0f);
            }

            TickSilhouette(deltaTime, clock, arena);

            if (!titleMode) return;

            for (int i = 0; i < JellyCount; i++)
            {
                Jelly jelly = jellies[i];
                jelly.Y += jelly.DriftY * deltaTime;
                jelly.X += jelly.DriftX * deltaTime + Mathf.Sin(clock * 0.7f + jelly.Phase) * 6f * deltaTime;

                if (jelly.Y > arena.Half.y + 40f)
                {
                    jelly.Y = -arena.Half.y - 40f;
                    jelly.X = Random.Range(-arena.Half.x, arena.Half.x);
                }

                jelly.Skin.transform.localPosition = new Vector3(jelly.X, jelly.Y, 0f);
            }
        }

        void TickSilhouette(float deltaTime, float clock, ArenaBounds arena)
        {
            if (whale == null) return;

            if (silhouetteActive)
            {
                silX += silVX * deltaTime;
                bool gone = (silVX > 0f && silX > arena.Half.x + 500f) || (silVX < 0f && silX < -arena.Half.x - 500f);

                if (gone)
                {
                    silhouetteActive = false;
                    whale.gameObject.SetActive(false);
                    silhouetteTimer = Random.Range(14f, 26f);
                    return;
                }

                whale.transform.localPosition = new Vector3(silX, silY + Mathf.Sin(clock * 0.5f + silPhase) * 14f, 0f);
                return;
            }

            silhouetteTimer -= deltaTime;
            if (silhouetteTimer > 0f) return;

            silhouetteActive = true;
            silDirection = Random.value < 0.5f ? 1 : -1;
            silX = silDirection > 0 ? -arena.Half.x - 480f : arena.Half.x + 480f;
            silVX = silDirection * Random.Range(18f, 30f);
            silY = Random.Range(-0.1f * arena.Half.y, 0.7f * arena.Half.y);
            silScale = Random.Range(0.8f, 1.7f);
            silPhase = Random.Range(0f, Mathf.PI * 2f);

            whale.transform.localScale = new Vector3(silScale * silDirection, silScale, 1f);
            whale.gameObject.SetActive(true);
        }
    }
}
