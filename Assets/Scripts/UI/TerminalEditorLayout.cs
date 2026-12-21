using UnityEngine;
using UnityEngine.UI;

namespace OopLab
{
    /// <summary>Shared by saved scenes and the scene builder. Reuses controls and their persistent bindings.</summary>
    public sealed class TerminalEditorLayout
    {
        public const string OpenLabel = "BİLGİSAYARI AÇ  [E]";
        public const string PlaceholderLabel = "C# kodunu yaz…";
        public const float Width = 1360, PanelHeight = 736;
        public static readonly Color Mint = Hex(0x63E6BD), Ink = Hex(0x0C1724), Soft = Hex(0xABC0D4),
            White = Hex(0xEDF5FD), Slate = Hex(0x263B51), Error = Hex(0xFFAC84);
        private static readonly Color[] Accents = { Hex(0xCAB1FF), Hex(0x80CDFF), Mint, Error };
        private static readonly string[] Formats = { "KISA KOD", "ÇIKTIYI BUL", "KODU TAMAMLA", "HATA AYIKLA" };
        private static readonly string[] Placeholders = { PlaceholderLabel, "Ekrandaki çıktıyı tırnaksız yaz…",
            "Sadece boşluğa gelecek kısmı yaz…", "Düzeltilmiş kodu yaz…" };
        private readonly RectTransform panel;
        private readonly Font font;
        private readonly Text course, topic, level, title, badge, editorTitle, sourceTitle, source, prompt, helper;
        private readonly Image stripe, chip, sourcePanel;
        private readonly Image[] progress = new Image[12];
        private string submitted, sample;
        private bool showingSample;
        public readonly InputField Input;
        public readonly Text Feedback;
        private readonly Image board;
        private readonly Text boardLine;
        public readonly Button Run, Close, Hint, Reset;
        public readonly Button[] Choices = new Button[3];

        public TerminalEditorLayout(RectTransform root, Font face)
        {
            panel = root; font = face;
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0);
            panel.anchoredPosition = new Vector2(0, 18);
            panel.sizeDelta = new Vector2(Width, PanelHeight);
            panel.GetComponent<Image>().color = Hex(0x122133);
            foreach (var child in panel.GetComponentsInChildren<RectTransform>(true))
            {
                if (child == null || child == panel || (child.name != "Deadline" && child.name != "Countdown" &&
                    !child.name.StartsWith("Answer "))) continue;
                child.gameObject.SetActive(false);
                if (Application.isPlaying) { child.SetParent(null); Object.Destroy(child.gameObject); }
                else Object.DestroyImmediate(child.gameObject);
            }

            Box("Title bar", 0, 0, Width, 64, Hex(0x1B3046));
            stripe = Box("Accent", 0, 0, Width, 4, Mint);
            Box("Terminal icon", 24, 17, 40, 32, Mint);
            Label("Shell", ">_", 24, 16, 40, 32, 21, Ink, true, TextAnchor.MiddleCenter);
            course = Label("IDE Title", "OOP 1", 80, 12, 108, 44, 22, White, true);
            topic = Label("Topic", "", 185, 12, 478, 44, 20, Soft);
            level = Label("Level", "", 682, 12, 160, 44, 17, White, true);
            for (int i = 0; i < progress.Length; i++)
                progress[i] = Box("Step " + i, 848 + i * 27, 30, 22, 8, Slate);
            Close = ActionButton("Close", "Sınıf   [Esc]", 1196, 14, 140, 40);

            chip = Box("Type badge", 26, 86, 174, 34, Mint);
            badge = Label("Type", "", 30, 86, 166, 34, 16, Ink, true, TextAnchor.MiddleCenter);
            title = Label("Exercise", "", 218, 80, 442, 45, 27, White, true);
            prompt = Label("Prompt", "", 26, 134, 640, 100, 22, White, false, TextAnchor.UpperLeft);
            Box("Divider", 686, 85, 1, 476, Slate);
            sourcePanel = Box("Source well", 26, 244, 640, 318, Ink);
            sourceTitle = Label("Source title", "KAYNAK   /   C#", 44, 250, 600, 29, 15, Soft, true);
            source = Label("Code", "", 44, 286, 604, 263, 20, White, false, TextAnchor.UpperLeft);
            source.supportRichText = true;

            editorTitle = Label("Answer title", "YANIT", 710, 84, 328, 40, 19, Mint, true);
            Hint = ActionButton("Hint", "İpucu", 1090, 82, 112, 40);
            Reset = ActionButton("Reset", "Temizle", 1212, 82, 122, 40);
            for (int i = 0; i < Choices.Length; i++)
            {
                var choice = ActionButton("Cause " + i, "", 710, 136 + i * 48, 624, 42);
                LabelOf(choice).alignment = TextAnchor.MiddleLeft;
                Choices[i] = choice;
            }

            var inputBox = Box("Code Input", 710, 140, 624, 380, Ink);
            inputBox.raycastTarget = true;
            var border = Get<Outline>(inputBox.transform);
            border.effectDistance = new Vector2(2, -2); border.effectColor = Mint; border.useGraphicAlpha = false;
            var text = Label("Input Text", "", 16, 14, 592, 352, 22, White, false, TextAnchor.UpperLeft, inputBox.transform);
            text.resizeTextForBestFit = false;
            var placeholder = Label("Placeholder", PlaceholderLabel, 16, 14, 592, 352, 21, Soft, false, TextAnchor.UpperLeft, inputBox.transform);
            Input = Get<InputField>(inputBox.transform);
            // Fading the input exposes the opaque question-coloured outline behind it.
            Input.transition = Selectable.Transition.None;
            Input.targetGraphic = inputBox;
            inputBox.canvasRenderer.SetColor(Color.white);
            Input.textComponent = text; Input.placeholder = placeholder;
            Input.contentType = InputField.ContentType.Standard;
            Input.lineType = InputField.LineType.MultiLineNewline;
            Input.characterLimit = CodeValidator.MaxCodeLength;
            Input.caretWidth = 3; Input.caretBlinkRate = 0.85f;
            Input.customCaretColor = true; Input.caretColor = Mint;
            Input.selectionColor = new Color(0.22f, 0.66f, 0.7f, 0.5f);
            Input.navigation = new Navigation { mode = Navigation.Mode.None };
            helper = Label("Editor Help", "", 710, 531, 624, 32, 17, Soft);
            Box("Status bar", 0, 582, Width, 92, Hex(0x0D1A29));
            Feedback = Label("Compiler Output", "", 26, 590, 961, 76, 19, Soft);
            board = Box("Board preview", 22, 590, 464, 76, Hex(0x164747));
            Box("Chalk rail", 0, 73, 464, 3, Hex(0xDCAF79), board.transform);
            Label("Heading", "TAHTA", 14, 5, 105, 22, 15, Mint, true, TextAnchor.MiddleLeft, board.transform);
            Label("View class", "Sınıfı izle   [Esc]", 134, 5, 315, 22, 15, Soft, false, TextAnchor.MiddleRight, board.transform);
            boardLine = Label("Example", "", 14, 26, 435, 42, 21, White, false, TextAnchor.MiddleLeft, board.transform);
            ShowBoard(null);
            Run = ActionButton("Run Code", "Gönder    Ctrl + Enter", 1010, 601, 324, 54);
            Run.image.color = Mint; LabelOf(Run).color = Ink;
            Fit();
        }

        public void ShowBoard(string example)
        {
            bool visible = !string.IsNullOrWhiteSpace(example);
            board.gameObject.SetActive(visible);
            boardLine.text = example ?? "";
            Position(Feedback.rectTransform, visible ? 506 : 26, 590, visible ? 481 : 961, 76);
        }

        public void Fit()
        {
            var area = ((RectTransform)panel.parent).rect;
            float factor = Mathf.Clamp(Mathf.Min((area.width - 32) / Width, (area.height - 152) / PanelHeight), 0.1f, 1f);
            panel.localScale = new Vector3(factor, factor, 1f);
        }

        public void SetEditorMode(bool wide)
        {
            // Both workspaces use the same input, choices and submission button.
            float split = wide ? 520 : 686;
            float x = split + 24, width = 1334 - x;
            ((RectTransform)panel.Find("Divider")).anchoredPosition = new Vector2(split, -85);
            title.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, split - 236);
            prompt.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, split - 46);
            sourcePanel.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, split - 46);
            sourceTitle.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, split - 82);
            source.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, split - 82);
            Position(editorTitle.rectTransform, x, 84, 1080 - x, 40);
            Position(helper.rectTransform, x, 531, width, 32);
            for (int i = 0; i < Choices.Length; i++)
            {
                Position((RectTransform)Choices[i].transform, x, 136 + i * 48, width, 42);
                LabelOf(Choices[i]).rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width - 24);
            }
            var field = (RectTransform)Input.transform;
            field.anchoredPosition = new Vector2(x, field.anchoredPosition.y);
            field.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            Input.textComponent.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width - 32);
            Input.placeholder.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width - 32);
            panel.Find("Shell").GetComponent<Text>().text = wide ? "C#" : ">_";
            Input.ForceLabelUpdate();
        }

        public void Present(CodingQuestionSO q)
        {
            int kind = (int)q.Kind;
            var accent = Accents[kind];
            int max = SampleQuestionFactory.MaxDifficulty(q.CourseLevel);
            course.text = "OOP " + ((int)q.CourseLevel + 1);
            topic.text = q.Topic;
            level.text = $"SEVİYE   {q.DifficultyLevel:00} / {max:00}";
            for (int i = 0; i < progress.Length; i++)
            {
                progress[i].gameObject.SetActive(i < max);
                progress[i].color = i < q.DifficultyLevel ? accent : Hex(0x415469);
            }
            stripe.color = chip.color = editorTitle.color = Input.caretColor = accent;
            Input.GetComponent<Outline>().effectColor = accent;
            badge.text = Formats[kind]; title.text = q.Title;
            bool hasSource = !string.IsNullOrWhiteSpace(q.CodeSnippet);
            sourcePanel.gameObject.SetActive(hasSource);
            sourceTitle.gameObject.SetActive(hasSource);
            source.gameObject.SetActive(hasSource);
            sourceTitle.text = q.Kind == QuestionKind.Debug ? "HATALI KOD   /   C#" :
                q.Kind == QuestionKind.Complete ? "EKSİK KOD   /   C#" :
                hasSource && q.Kind == QuestionKind.Write && q.CodeSnippet.StartsWith("//") ? "ÖRNEK" : "KAYNAK   /   C#";
            prompt.rectTransform.sizeDelta = new Vector2(640, hasSource ? 100 : 410);
            prompt.fontSize = hasSource ? 22 : 25;
            prompt.resizeTextMaxSize = prompt.fontSize;
            prompt.text = q.QuestionPrompt;
            source.text = CodeSyntaxHighlighter.Format(q.CodeSnippet);
            bool debug = q.Kind == QuestionKind.Debug;
            editorTitle.text = debug ? "1   /   NEDENİ SEÇ" : q.Kind == QuestionKind.Output ? "KONSOL ÇIKTISI" :
                q.Kind == QuestionKind.Complete ? "EKSİK PARÇA" : "YANIT   /   C#";
            foreach (var choice in Choices) choice.gameObject.SetActive(debug);
            Position((RectTransform)Input.transform, 710, debug ? 294 : 140, 624, debug ? 226 : 380);
            Input.textComponent.rectTransform.sizeDelta = Input.placeholder.rectTransform.sizeDelta =
                new Vector2(592, debug ? 198 : 352);
            ((Text)Input.placeholder).text = Placeholders[kind];
            helper.text = debug ? "2   /   Düzeltmeyi yaz ve iki yanıtı birlikte gönder." :
                q.Kind == QuestionKind.Output ? "Boşluklara ve büyük harflere dikkat et." :
                q.Kind == QuestionKind.Complete ? "Altı çizili boşluğa gelecek ifadeyi yaz." :
                "Enter   Yeni satır      /      Ctrl + Enter   Gönder";
            Hint.gameObject.SetActive(true); Reset.gameObject.SetActive(true);
            LabelOf(Hint).text = "İpucu";
            LabelOf(Run).text = "Gönder    Ctrl + Enter";
            Run.interactable = true; Input.readOnly = false;
            Feedback.color = Soft;
            Feedback.text = "Hazır. Takılırsan ipucu alabilirsin.";
        }

        public void Review(bool correct, int damage, string message, CodingQuestionSO q)
        {
            Feedback.text = message;
            Feedback.color = correct ? Mint : Error;
            editorTitle.text = correct ? $"DOĞRU    /    {damage} HASAR" : $"YANLIŞ    /    -{damage} MOTİVASYON";
            editorTitle.color = Feedback.color;
            Reset.gameObject.SetActive(false);
            Input.readOnly = true;
            submitted = Input.text;
            sample = q.AcceptedExamples != null && q.AcceptedExamples.Length > 0 ? q.AcceptedExamples[0] : submitted;
            showingSample = false;
            ToggleSolution();
            Run.interactable = false; LabelOf(Run).text = "Sonuç işleniyor…";
        }

        public void ToggleSolution()
        {
            showingSample = !showingSample;
            LabelOf(Hint).text = showingSample ? "Yanıtım" : "Örnek";
            helper.text = showingSample ? "Örnek yanıt" : "Gönderdiğin yanıt";
            Input.SetTextWithoutNotify(showingSample ? sample : submitted);
            Input.caretPosition = 0;
            Input.ForceLabelUpdate();
        }

        public static Text LabelOf(Button button) => button.transform.Find("Label").GetComponent<Text>();
        private static Color Hex(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
        private static T Get<T>(Transform t) where T : Component => t.TryGetComponent<T>(out var c) ? c : t.gameObject.AddComponent<T>();
        private static void Position(RectTransform r, float x, float y, float w, float h)
        {
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, 1);
            r.anchoredPosition = new Vector2(x, -y); r.sizeDelta = new Vector2(w, h);
        }
        private RectTransform Rect(string name, float x, float y, float w, float h, Transform parent = null)
        {
            if (parent == null) parent = panel;
            var r = parent.Find(name) as RectTransform;
            if (r == null)
            {
                r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
                r.SetParent(parent, false);
            }
            r.SetAsLastSibling(); Position(r, x, y, w, h); return r;
        }
        private Image Box(string name, float x, float y, float w, float h, Color color, Transform parent = null)
        {
            var img = Get<Image>(Rect(name, x, y, w, h, parent)); img.color = color; img.raycastTarget = false;
            return img;
        }
        private Text Label(string name, string value, float x, float y, float w, float h, int size, Color color,
            bool bold = false, TextAnchor alignment = TextAnchor.MiddleLeft, Transform parent = null)
        {
            var text = Get<Text>(Rect(name, x, y, w, h, parent));
            text.font = font; text.fontSize = size; text.text = value; text.color = color;
            text.supportRichText = false; text.raycastTarget = false; text.alignment = alignment;
            text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            text.horizontalOverflow = HorizontalWrapMode.Wrap; text.verticalOverflow = VerticalWrapMode.Truncate;
            text.resizeTextForBestFit = true; text.resizeTextMinSize = 13; text.resizeTextMaxSize = size;
            return text;
        }
        private Button ActionButton(string name, string value, float x, float y, float w, float h)
        {
            var bg = Box(name, x, y, w, h, Slate); bg.raycastTarget = true;
            var button = Get<Button>(bg.transform); button.targetGraphic = bg;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            Label("Label", value, 12, 0, w - 24, h, 18, White, true, TextAnchor.MiddleCenter, bg.transform);
            return button;
        }
    }
}
