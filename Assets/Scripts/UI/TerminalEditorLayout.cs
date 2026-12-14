using UnityEngine;
using UnityEngine.UI;

namespace OopLab
{
    /// <summary>Shared terminal controls for Editor generation and migration of saved legacy scenes.</summary>
    public static class TerminalEditorLayout
    {
        public const string OpenLabel = "TERMİNALİ AÇ [E]";
        public const string HeaderLabel = "YAZILIM MÜHENDİSLİĞİ / LAB TERMİNALİ";
        public const string PlaceholderLabel = "Çok satırlı C# kodunuzu buraya yazın...";
        public const string RunLabel = "KODU ÇALIŞTIR [CTRL+ENTER]";
        public const string HelperLabel = "Alt satıra geçmek için Enter, kodu göndermek için Ctrl+Enter veya butona basın.";
        public const float PanelHeight = 610f;
        private static readonly Color Green = new Color(0.3f, 1f, 0.65f, 1f);

        public static void RemoveTimedControls(Transform panel)
        {
            foreach (string name in new[] { "Deadline", "Countdown" })
            {
                var old = panel.Find(name);
                if (old == null) continue;
                old.gameObject.SetActive(false);
                if (Application.isPlaying) { old.SetParent(null); Object.Destroy(old.gameObject); }
                else Object.DestroyImmediate(old.gameObject);
            }
        }

        public static void RemoveLegacyAnswers(Transform panel)
        {
            foreach (var button in panel.GetComponentsInChildren<Button>(true))
            {
                if (button == null) continue;
                bool legacy = button.name == "Answer 1" || button.name == "Answer 2" ||
                    button.name == "Answer 3" || button.name == "Answer 4";
                if (!legacy) continue;
                var old = button.transform;
                old.gameObject.SetActive(false);
                if (Application.isPlaying) { old.SetParent(null); Object.Destroy(old.gameObject); }
                else Object.DestroyImmediate(old.gameObject);
            }
        }

        public static void Create(Transform panel, Font font, out InputField input, out Button run)
        {
            RemoveLegacyAnswers(panel);
            RemoveTimedControls(panel);
            var rect = Rect("Code Input", panel, new Vector2(20, -165), new Vector2(1080, 240));
            var background = rect.gameObject.AddComponent<Image>(); background.color = new Color(0.015f, 0.035f, 0.055f, 1f);
            var outline = rect.gameObject.AddComponent<Outline>(); outline.effectColor = Green;
            outline.effectDistance = new Vector2(2, -2); outline.useGraphicAlpha = false;
            var text = Text("Input Text", rect, font, "", new Vector2(14, -12), new Vector2(1052, 216));
            text.color = new Color(0.87f, 1f, 0.91f);
            var placeholder = Text("Placeholder", rect, font, PlaceholderLabel, new Vector2(14, -12), new Vector2(1052, 216));
            placeholder.color = new Color(0.6f, 0.78f, 0.72f); placeholder.fontStyle = FontStyle.Italic;
            input = rect.gameObject.AddComponent<InputField>(); input.targetGraphic = background;
            input.textComponent = text; input.placeholder = placeholder;
            input.contentType = InputField.ContentType.Standard; input.lineType = InputField.LineType.MultiLineNewline;
            input.characterLimit = CodeValidator.MaxCodeLength; input.caretWidth = 3; input.caretBlinkRate = 0.85f;
            input.customCaretColor = true; input.caretColor = Green;
            input.selectionColor = new Color(0.2f, 0.7f, 0.5f, 0.5f);
            input.navigation = new Navigation { mode = Navigation.Mode.None };

            var runRect = Rect("Run Code", panel, new Vector2(20, -460), new Vector2(1080, 48));
            var graphic = runRect.gameObject.AddComponent<Image>(); graphic.color = new Color(0.06f, 0.44f, 0.24f);
            run = runRect.gameObject.AddComponent<Button>(); run.targetGraphic = graphic;
            run.navigation = new Navigation { mode = Navigation.Mode.None };
            var label = Text("Label", runRect, font, RunLabel, new Vector2(12, -6), new Vector2(1056, 36));
            label.alignment = TextAnchor.MiddleCenter; label.color = Color.white;
            Configure(input, run);
        }

        public static void Configure(InputField input, Button run)
        {
            input.lineType = InputField.LineType.MultiLineNewline;
            Position(input.GetComponent<RectTransform>(), new Vector2(20, -165), new Vector2(1080, 240));
            input.textComponent.alignment = TextAnchor.UpperLeft;
            Position(input.textComponent.rectTransform, new Vector2(14, -12), new Vector2(1052, 216));
            if (input.placeholder is Text placeholder)
            {
                placeholder.text = PlaceholderLabel; placeholder.alignment = TextAnchor.UpperLeft;
                Position(placeholder.rectTransform, new Vector2(14, -12), new Vector2(1052, 216));
            }
            Position(run.GetComponent<RectTransform>(), new Vector2(20, -460), new Vector2(1080, 48));
            var label = run.GetComponentInChildren<Text>(true); if (label != null) label.text = RunLabel;
            var parent = input.transform.parent;
            var helper = parent.Find("Editor Help");
            if (helper == null)
            {
                var help = Text("Editor Help", parent, input.textComponent.font, HelperLabel,
                    new Vector2(20, -418), new Vector2(1080, 34));
                help.fontSize = 17; help.color = Green;
            }
            else if (helper.TryGetComponent<Text>(out var help)) help.text = HelperLabel;
        }
        private static void Position(RectTransform rect, Vector2 at, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = at; rect.sizeDelta = size;
        }

        private static RectTransform Rect(string name, Transform parent, Vector2 at, Vector2 size)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false); rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = at; rect.sizeDelta = size; return rect;
        }
        private static Text Text(string name, Transform parent, Font font, string value, Vector2 at, Vector2 size)
        {
            var text = Rect(name, parent, at, size).gameObject.AddComponent<Text>();
            text.font = font; text.fontSize = 24; text.text = value; text.supportRichText = false;
            text.raycastTarget = false; text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.alignment = TextAnchor.UpperLeft;
            text.verticalOverflow = VerticalWrapMode.Truncate; return text;
        }
    }
}
