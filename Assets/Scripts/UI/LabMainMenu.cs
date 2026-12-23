using UnityEngine;
using UnityEngine.UI;
using static OopLab.TerminalEditorLayout;

namespace OopLab
{
    internal static partial class AlperDialogueLayout
    {
        internal static RectTransform MainScreen(RectTransform menu, out RectTransform navigation,
            out RectTransform options, out RectTransform settings, out RectTransform credits)
        {
            var root = Center(menu, "Main screen", 0, 0);
            var lake = Center(root, "Backdrop", 680, 337).gameObject.AddComponent<RawImage>();
            lake.texture = Resources.Load<Texture2D>("Lab/Desktop");
            lake.raycastTarget = false;
            navigation = Center(root, "Navigation", 524, 694);
            var titleArt = Place(navigation, "Wordmark", 0, 0, 524, 220).gameObject.AddComponent<RawImage>();
            titleArt.texture = Resources.Load<Texture2D>("Lab/LabTitle");
            titleArt.raycastTarget = false;
            options = Place(navigation, "Options", 0, 265, 524, 414);
            MenuButton(options, "Play", "Oyuna Başla", 0, true);
            MenuButton(options, "Settings", "Ayarlar", 102);
            MenuButton(options, "Credits", "Yapımcılar", 204);
            MenuButton(options, "Exit", "Çıkış", 306);

            settings = MenuPage(navigation, "Settings", "Ayarlar", true);
            credits = MenuPage(navigation, "Credits", "Yapımcılar");
            string[] names = { "TURTLE", "ASTRA6.3", "OPUS5.5", "NEON", "MUHAMMED ÖNER" };
            for (int i = 0; i < names.Length; i++)
            {
                var label = Label(credits, "Creator " + i, 26, 89 + i * 48, 472, 46, 26);
                label.alignment = TextAnchor.MiddleCenter;
                label.text = names[i];
                label.fontStyle = FontStyle.Bold;
            }
            return root;
        }

        private static RectTransform MenuPage(RectTransform parent, string name, string heading, bool tall = false)
        {
            var page = Box(parent, name, 0, tall ? 0 : 249, 524, tall ? 694 : 435, new Color32(12, 23, 43, 248)).rectTransform;
            Box(page, "Edge", 0, 0, 524, 5, Mint);
            var title = Label(page, "Heading", 0, 14, 524, 65, 32);
            title.text = heading;
            title.fontStyle = FontStyle.Bold;
            title.alignment = TextAnchor.MiddleCenter;
            title.color = Mint;
            MenuButton(page, "Back", "Geri", tall ? 612 : 353);
            page.gameObject.SetActive(false);
            return page;
        }

        private static void MenuButton(Transform parent, string name, string text, int y, bool primary = false)
        {
            var face = Box(parent, name, 0, y, 524, 80, primary ? Mint : Navy);
            Box(face.transform, "Lip", 0, 76, 524, 6, primary ? (Color)new Color32(26, 139, 126, 255) : Rim);
            var label = Label(face.transform, "Label", 0, 0, 524, 76, 30);
            label.text = text;
            label.fontStyle = FontStyle.Bold;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = primary ? Ink : White;
            var button = Clickable(face);
            var colors = button.colors;
            colors.highlightedColor = colors.selectedColor = new Color(1.5f, 1.5f, 1.5f);
            button.colors = colors;
        }
    }

    public sealed partial class ProfessorSpeechUI
    {
        private RectTransform mainScreen, navigation, options, settings, credits;
        private Material dusk;
        private float menuSeconds;
        private static readonly int MenuTime = Shader.PropertyToID("_MenuTime");

        private void BuildMainMenu()
        {
            welcome.gameObject.SetActive(false);
            mainScreen = AlperDialogueLayout.MainScreen(menu, out navigation, out options, out settings, out credits);
            display = new LabDisplaySettings(settings, effects.WindowClick);
            var shader = Resources.Load<Shader>("Lab/MenuDusk");
            if (shader != null && shader.isSupported)
            {
                dusk = new Material(shader);
                mainScreen.Find("Backdrop").GetComponent<RawImage>().material = dusk;
            }
            play.GetComponentInChildren<Text>(true).text = "Derse gir";
        }

        private void OnDestroy()
        {
            if (dusk != null) Destroy(dusk);
        }

        private void FitMainMenu(Vector2 area)
        {
            if (mainScreen == null) return;
            float cover = Mathf.Max(area.x / 680f, area.y / 337f);
            ((RectTransform)mainScreen.Find("Backdrop")).sizeDelta = new Vector2(680, 337) * cover;
            float scale = Mathf.Min(area.x / 1140, area.y / 830);
            navigation.localScale = Vector3.one * scale;
            navigation.anchoredPosition = Vector2.left * Mathf.Min(area.x * .24f, 430 * scale);
        }

        private void BindMainMenu(bool attach)
        {
            void Bind(Transform parent, string name, UnityEngine.Events.UnityAction action)
            {
                var button = parent.Find(name).GetComponent<Button>();
                if (attach) button.onClick.AddListener(action);
                else button.onClick.RemoveListener(action);
            }
            Bind(options, "Play", ShowIntro);
            Bind(options, "Settings", ShowSettings);
            Bind(options, "Credits", ShowCredits);
            Bind(options, "Exit", QuitGame);
            Bind(settings, "Back", ShowOptions);
            Bind(credits, "Back", ShowOptions);
        }

        private void ShowSettings() => ShowPage(settings);
        private void ShowCredits() => ShowPage(credits);
        private void ShowOptions() => ShowPage(options);
        private void ShowPage(RectTransform page)
        {
            effects.WindowClick();
            if (page == settings) display.Refresh();
            else display.CancelPreview();
            navigation.Find("Wordmark").gameObject.SetActive(page != settings);
            options.gameObject.SetActive(page == options);
            settings.gameObject.SetActive(page == settings);
            credits.gameObject.SetActive(page == credits);
        }

        internal void BackToMenu()
        {
            if (!InMenu || mainScreen == null) return;
            welcome.gameObject.SetActive(false);
            mainScreen.gameObject.SetActive(true);
            ShowOptions();
        }

        private void ShowIntro()
        {
            effects.WindowClick();
            mainScreen.gameObject.SetActive(false);
            welcome.gameObject.SetActive(true);
            if (written < Welcome.Length) finishText.Select();
            else play.Select();
        }

        private static void QuitGame()
        {
            PlayerPrefs.Save();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
