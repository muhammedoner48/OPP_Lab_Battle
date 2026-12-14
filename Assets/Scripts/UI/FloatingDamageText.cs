using UnityEngine;

namespace OopLab
{
    public sealed class FloatingDamageText : MonoBehaviour
    {
        private TextMesh label;
        private float age;
        private Color color;
        public void Initialize(string text, Color tint, Font font)
        {
            label = gameObject.AddComponent<TextMesh>(); label.text = text;
            if (font == null) font = TurkishFontSupport.DefaultFont();
            if (font.dynamic) font.RequestCharactersInTexture(text, 48, FontStyle.Normal);
            label.font = font; label.fontSize = 48; label.characterSize = 0.11f;
            label.anchor = TextAnchor.MiddleCenter; label.color = color = tint;
            var renderer = GetComponent<MeshRenderer>(); renderer.sharedMaterial = font.material;
            renderer.sortingOrder = 200;
        }
        private void Update()
        {
            age += Time.deltaTime; transform.position += Vector3.up * (0.9f * Time.deltaTime);
            if (label != null) label.color = new Color(color.r, color.g, color.b, Mathf.Clamp01(2f - age * 1.5f));
            if (age >= 1.6f) Destroy(gameObject);
        }
    }
}
