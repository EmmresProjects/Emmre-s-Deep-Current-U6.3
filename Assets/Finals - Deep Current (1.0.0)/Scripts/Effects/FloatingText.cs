using TMPro;
using UnityEngine;

namespace DeepCurrent
{
    // Things to remember:
    //  The world-space number that rises out of a kill.
    //  It climbs 30 units a second and fades at 0.9 of that rate, exactly like the canvas text it replaces.
    public class FloatingText : MonoBehaviour
    {
        TextMeshPro label;
        Color tint;
        float life;

        public static FloatingText Build(Transform parent)
        {
            var host = new GameObject("FloatingText");
            host.transform.SetParent(parent, false);
            return host.AddComponent<FloatingText>();
        }

        void Awake()
        {
            label = GetComponent<TextMeshPro>();
            if (label == null) label = gameObject.AddComponent<TextMeshPro>();

            label.font = FontLib.ChakraBold;
            label.fontSize = 14f;
            label.alignment = TextAlignmentOptions.Center;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.rectTransform.sizeDelta = new Vector2(60f, 20f);

            MeshRenderer skin = GetComponent<MeshRenderer>();
            if (skin != null) skin.sortingOrder = 45;
        }

        public void Play(string text, Vector2 position, Color color, float size, float seconds)
        {
            if (label == null) Awake();

            transform.localPosition = new Vector3(position.x, position.y, 0f);
            life = seconds;
            tint = color;

            label.fontSize = size;
            label.text = text;
            label.color = color;
        }

        // Returns true when the popup is done.
        public bool Step(float deltaTime)
        {
            transform.localPosition += new Vector3(0f, 30f * deltaTime, 0f);
            life -= deltaTime * 0.9f;

            if (label != null) label.color = new Color(tint.r, tint.g, tint.b, Mathf.Clamp01(life));
            return life <= 0f;
        }
    }
}
