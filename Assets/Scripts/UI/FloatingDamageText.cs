using UnityEngine;

namespace OopLab
{
    public sealed class FloatingDamageText : MonoBehaviour
    {
        private static readonly Vector2[] Border =
            { Vector2.up, Vector2.down, Vector2.left, Vector2.right, Vector2.down * 1.7f };
        private readonly TextMesh[] labels = new TextMesh[Border.Length + 1];
        private float age;

        public void Initialize(string text, Color tint, Font font)
        {
            if (font == null) font = TurkishFontSupport.DefaultFont();
            if (font.dynamic) font.RequestCharactersInTexture(text, 80, FontStyle.Bold);
            // A dark pixel edge keeps the numbers legible even over a glowing monitor.
            for (int i = 0; i < labels.Length; i++)
            {
                var layer = i == 0 ? gameObject : new GameObject("Stroke");
                if (i > 0)
                {
                    layer.transform.SetParent(transform, false);
                    layer.transform.localPosition = Border[i - 1] * .028f;
                }
                var label = labels[i] = layer.AddComponent<TextMesh>();
                label.text = text; label.font = font; label.fontStyle = FontStyle.Bold;
                label.fontSize = 80; label.characterSize = .069f;
                label.anchor = TextAnchor.MiddleCenter;
                label.color = i == 0 ? tint : TerminalEditorLayout.Ink;
                var renderer = layer.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = font.material;
                renderer.sortingOrder = i == 0 ? 201 : 200;
            }
        }

        private void Update()
        {
            age += Time.deltaTime;
            transform.position += Vector3.up * (.82f * Time.deltaTime);
            if (age < .68f) return;
            if (age >= 1.04f) { Destroy(gameObject); return; }
            float alpha = Mathf.Clamp01((1.04f - age) / .36f);
            foreach (var label in labels)
            {
                var tint = label.color;
                tint.a = alpha;
                label.color = tint;
            }
        }
    }
}
