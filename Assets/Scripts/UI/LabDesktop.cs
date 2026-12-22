using System;
using UnityEngine;
using UnityEngine.UI;
using static OopLab.TerminalEditorLayout;

namespace OopLab
{
    internal enum LabApp { Home, Terminal, Notes, Trash, Chat, Mistakes }

    /// <summary>One desktop per terminal, with a shared workspace for the two C# views.</summary>
    internal sealed partial class LabDesktop
    {
        private static readonly string[] Titles = { "Masaüstü", "Terminal", "Ders Notları", "Çöp Kutusu", "WhatsApp", "Yanlışlarım" };
        private static readonly Color[] Accents = { Mint, Mint,
            new Color32(255, 205, 127, 255), new Color32(159, 206, 255, 255), Mint, Error };
        private const string Filename = "final_kesin_cikacaklar.txt";
        private readonly RectTransform home, notes, trash;
        private readonly Button[] tabs = new Button[Titles.Length];
        private readonly Text task, course, heading, content, example, trashStatus, restoredStatus;
        private readonly Button restore, recoveredFile, currentLesson;
        private readonly Action<LabApp> open;
        private readonly Action notify;
        private readonly Texture2D icons;
        private readonly Font font = TurkishFontSupport.DefaultFont();
        private CodingQuestionSO question;
        private bool recovered, readingFile;
        public LabApp Active { get; private set; } = LabApp.Home;
        public bool InWorkspace => Active == LabApp.Terminal;

        public LabDesktop(RectTransform panel, Action<LabApp> switchTo, Action hide, Action click)
        {
            open = switchTo;
            notify = click;
            // The editor can reload scripts while keeping the runtime UI hierarchy.
            foreach (var name in new[] { "Desktop", "Notes", "Trash", "Chat", "Mistakes", "Taskbar" })
            {
                var previous = panel.Find(name);
                if (previous == null) continue;
                previous.gameObject.SetActive(false);
                previous.SetParent(null);
                UnityEngine.Object.Destroy(previous.gameObject);
            }
            icons = Resources.Load<Texture2D>("Lab/DesktopIcons");
            home = Surface(panel, "Desktop");
            var picture = Rect(home, "Lake", 0, 0, 1360, 674).gameObject.AddComponent<RawImage>();
            picture.texture = Resources.Load<Texture2D>("Lab/Desktop");
            picture.raycastTarget = false;
            for (int i = 1; i < Titles.Length; i++)
            {
                var app = (LabApp)i;
                var shortcut = Control(home, app.ToString(), 28, 12 + (i - 1) * 131, 174, 122, () => open(app));
                shortcut.image.color = new Color32(8, 17, 38, 45);
                Icon(shortcut.transform, app, 52, 7, 70);
                var caption = Label(shortcut.transform, "Caption", Titles[(int)app], 0, 81, 174, 32, 21, White, true);
                caption.alignment = TextAnchor.MiddleCenter;
                caption.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(1, -2);
            }
            var widget = Control(home, "Current exercise", 861, 525, 465, 118, () => open(LabApp.Terminal));
            widget.image.color = new Color32(10, 22, 46, 225);
            Box(widget.transform, "Accent", 0, 0, 5, 118, Mint);
            course = Label(widget.transform, "Course", "", 24, 14, 410, 25, 17, Mint, true);
            task = Label(widget.transform, "Question", "", 24, 43, 416, 37, 25, White, true);
            Label(widget.transform, "Launch", "Terminalde aç   >", 24, 82, 400, 25, 16, Soft);

            notes = Document(panel, LabApp.Notes);
            currentLesson = TextButton(notes, "Current lesson", "Bu ders", 40, 132, 344, () => Read(false));
            recoveredFile = TextButton(notes, "Recovered file", Filename, 40, 204, 344, () => Read(true));
            Box(notes, "Page", 422, 106, 904, 526, new Color32(250, 241, 214, 255));
            Box(notes, "Margin", 454, 106, 3, 526, new Color32(223, 149, 132, 255));
            heading = Label(notes, "Title", "", 488, 138, 790, 61, 35, Ink, true);
            content = Label(notes, "Summary", "", 488, 218, 780, 220, 25, Ink);
            content.alignment = TextAnchor.UpperLeft;
            content.lineSpacing = 1.16f;
            Box(notes, "Sample", 488, 452, 792, 130, Ink);
            Label(notes, "Example title", "HATIRLATMA", 512, 467, 710, 28, 16, Mint, true);
            example = Label(notes, "Example", "", 512, 500, 738, 65, 24, White);

            trash = Document(panel, LabApp.Trash);
            Box(trash, "File row", 55, 157, 1250, 134, new Color32(30, 48, 75, 255));
            Icon(trash, LabApp.Notes, 82, 188, 68);
            Label(trash, "Filename", Filename, 182, 176, 710, 52, 27, White, true);
            restoredStatus = Label(trash, "Location", "", 182, 228, 710, 32, 19, Soft);
            restore = TextButton(trash, "Restore", "Geri yükle", 985, 194, 275, Restore);
            trashStatus = Label(trash, "Status", "", 55, 319, 1230, 52, 21, Soft);

            var bar = Box(panel, "Taskbar", 0, 674, 1360, 62, new Color32(9, 17, 34, 255));
            bar.raycastTarget = true;
            for (int i = 0; i < tabs.Length; i++)
            {
                var app = (LabApp)i;
                var tab = tabs[i] = Control(bar.transform, app.ToString(), 8 + 191 * i, 6, 185, 50,
                    () => open(Active == app ? LabApp.Home : app));
                Icon(tab.transform, app, 8, 8, 34);
                Label(tab.transform, "Name", Titles[i], 48, 0, app == LabApp.Chat ? 98 : 133, 50, 18, White, true);
                Box(tab.transform, "Underline", 0, 47, 185, 3, Accents[i]);
            }
            var minimize = Control(bar.transform, "Minimize", 1154, 6, 196, 50, hide);
            Label(minimize.transform, "Label", "Sınıfı izle   [Esc]", 0, 0, 196, 50, 18, Mint, true).alignment = TextAnchor.MiddleCenter;
            BuildChat(panel);
            BuildNotebook(panel);
            Show(LabApp.Home);
        }

        public void Present(CodingQuestionSO q)
        {
            question = q;
            Chat.Course(q.CourseLevel);
            course.text = $"OOP {(int)q.CourseLevel + 1}     /     SEVİYE {q.DifficultyLevel:00}";
            task.text = q.Title;
            Read(false);
        }

        public void Show(LabApp app)
        {
            Active = app;
            notebook.gameObject.SetActive(app == LabApp.Mistakes);
            if (app == LabApp.Mistakes) RefreshNotebook();
            ShowChat(app == LabApp.Chat);
            home.gameObject.SetActive(app == LabApp.Home);
            notes.gameObject.SetActive(app == LabApp.Notes);
            trash.gameObject.SetActive(app == LabApp.Trash);
            for (int i = 0; i < tabs.Length; i++)
            {
                bool selected = i == (int)app;
                tabs[i].image.color = selected ? Slate : Ink;
                tabs[i].transform.Find("Underline").gameObject.SetActive(selected);
            }
            recoveredFile.gameObject.SetActive(recovered);
            restoredStatus.text = recovered ? "Ders Notları'na geri yüklendi" : "Önceki konum   /   Ders Notları";
            trashStatus.text = recovered ? "Çöp Kutusu boş. Son geri yüklenen dosya yukarıda." : "1 dosya";
            restore.GetComponentInChildren<Text>().text = recovered ? "Notu aç" : "Geri yükle";
            if (app == LabApp.Notes) Read(readingFile);
        }

        private void Restore()
        {
            recovered = readingFile = true;
            open(LabApp.Notes);
        }

        private void Read(bool file)
        {
            if (question == null) return;
            readingFile = file;
            currentLesson.image.color = file ? Slate : new Color32(44, 100, 100, 255);
            recoveredFile.image.color = file ? new Color32(44, 100, 100, 255) : Slate;
            heading.text = file ? "Finalden önce" : LessonNotes.Title(question);
            content.text = file ? "1. Döngüde ilk ve son değeri kâğıda yaz.\n2. Dizi indekslerini sıfırdan say.\n3. İki değişken aynı nesneyi mi gösteriyor?\n4. Çıktıda boşlukları ve satır sonlarını kontrol et." : LessonNotes.Summary(question);
            example.text = file ? "Kesin çıkacak tek şey, hocanın “Bunu derste yaptık.” demesi." :
                string.IsNullOrWhiteSpace(question.BoardExample) ? question.CompilerHint : question.BoardExample;
        }

        private RectTransform Surface(Transform parent, string name)
        {
            var background = Box(parent, name, 0, 0, 1360, 674, Ink);
            background.raycastTarget = true;
            return background.rectTransform;
        }

        private RectTransform Document(Transform parent, LabApp app)
        {
            var window = Surface(parent, app.ToString());
            Box(window, "Header", 0, 0, 1360, 76, Slate);
            Icon(window, app, 26, 13, 50);
            Label(window, "Name", Titles[(int)app], 96, 0, 920, 76, 26, White, true);
            TextButton(window, "Minimize", "Masaüstüne dön", 1112, 8, 224, () => open(LabApp.Home));
            return window;
        }

        private void Icon(Transform parent, LabApp app, int x, int y, int size)
        {
            var icon = Rect(parent, "Icon", x, y, size, size).gameObject.AddComponent<RawImage>();
            icon.texture = icons;
            icon.uvRect = IconTile((int)app);
            icon.raycastTarget = false;
        }

        private static Rect IconTile(int index) => new Rect(index / 9f, 0, 1f / 9, 1);

        private Button TextButton(Transform parent, string name, string text, int x, int y, int width, Action action)
        {
            var button = Control(parent, name, x, y, width, 60, action);
            Label(button.transform, "Label", text, 12, 0, width - 24, 60, 20, White, true).alignment = TextAnchor.MiddleCenter;
            return button;
        }

        private Button Control(Transform parent, string name, int x, int y, int w, int h, Action action)
        {
            var face = Box(parent, name, x, y, w, h, Slate);
            face.raycastTarget = true;
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            var colors = button.colors;
            colors.highlightedColor = new Color(1.5f, 1.5f, 1.5f);
            colors.colorMultiplier = 1;
            colors.pressedColor = new Color(.68f, .85f, .93f);
            button.colors = colors;
            button.onClick.AddListener(() => { notify(); action(); });
            return button;
        }

        private Text Label(Transform parent, string name, string text, int x, int y, int w, int h, int size, Color color, bool bold = false)
        {
            var label = Rect(parent, name, x, y, w, h).gameObject.AddComponent<Text>();
            label.font = font;
            label.text = text;
            label.fontSize = label.resizeTextMaxSize = size;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 14;
            label.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            label.color = color;
            label.alignment = TextAnchor.MiddleLeft;
            label.supportRichText = label.raycastTarget = false;
            return label;
        }

        private static Image Box(Transform parent, string name, int x, int y, int w, int h, Color color)
        {
            var image = Rect(parent, name, x, y, w, h).gameObject.AddComponent<Image>();
            image.raycastTarget = false;
            image.color = color;
            return image;
        }

        private static RectTransform Rect(Transform parent, string name, int x, int y, int w, int h)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.up;
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(w, h);
            return rect;
        }
    }
}
