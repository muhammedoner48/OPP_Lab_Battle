using UnityEngine;
using UnityEngine.UI;
using static OopLab.TerminalEditorLayout;

namespace OopLab
{
    // Both panels use the same portrait and pixel lettering from the supplied reference.
    internal static partial class AlperDialogueLayout
    {
        private static readonly Color Navy = new Color32(24, 38, 65, 255);
        private static readonly Color Rim = new Color32(77, 107, 146, 255);
        private static readonly Color Shadow = new Color32(3, 9, 22, 180);

        public static RectTransform Menu(RectTransform canvas, Texture2D sheet, out RectTransform group,
            out Text message, out Button finishText, out Button play)
        {
            var screen = Box(canvas, "Start menu", 0, 0, 0, 0, new Color32(4, 10, 24, 188));
            screen.raycastTarget = true;
            var overlay = screen.rectTransform;
            overlay.anchorMin = Vector2.zero;
            overlay.anchorMax = Vector2.one;
            group = Center(overlay, "Welcome", 1416, 404);
            var panel = Frame(group, "Opening dialogue", 1416, 300);
            // The marked area on the right is deliberately outside both UV rectangles.
            Artwork(panel, sheet, false, 1, 5, 308, 289);
            Artwork(panel, sheet, true, 317, 121, 404, 58);
            Box(panel, "Divider", 755, 34, 2, 232, Rim);
            message = Label(panel, "Opening text", 795, 37, 604, 236, 27);
            message.lineSpacing = 1.16f;
            Box(panel, "Accent", 2, 2, 1412, 4, Mint);
            finishText = Clickable(panel.GetComponent<Image>());
            finishText.transition = Selectable.Transition.None;
            finishText.navigation = new Navigation { mode = Navigation.Mode.None };

            var face = Box(group, "Start", 568, 330, 280, 66, Mint);
            var shadow = face.gameObject.AddComponent<UnityEngine.UI.Shadow>();
            shadow.effectColor = Shadow; shadow.effectDistance = new Vector2(3, -7);
            play = Clickable(face);
            var colors = play.colors;
            colors.highlightedColor = Color.white;
            colors.pressedColor = new Color(.73f, .8f, .84f);
            colors.selectedColor = Color.white;
            play.colors = colors;
            var label = Label(play.transform, "Label", 0, 0, 280, 62, 29);
            label.fontStyle = FontStyle.Bold; label.alignment = TextAnchor.MiddleCenter;
            label.color = Ink; label.text = "Başla";
            Box(face.transform, "Base", 0, 61, 280, 5, new Color32(38, 156, 140, 255));
            return overlay;
        }

        public static RectTransform VolumeControls(RectTransform group, out Slider music, out Slider effects,
            out Text musicLabel, out Text effectsLabel)
        {
            var controls = Place(group, "Volume", 0, 320, 408, 84);
            music = AddSlider("Müzik", 0, out musicLabel);
            effects = AddSlider("Efekt", 44, out effectsLabel);
            return controls;

            Slider AddSlider(string title, int y, out Text value)
            {
                var row = Box(controls, title, 0, y, 408, 40, Navy);
                var caption = Label(row.transform, "Title", 14, 0, 90, 40, 19);
                caption.text = title;
                caption.alignment = TextAnchor.MiddleLeft;
                value = Label(row.transform, "Value", 330, 0, 62, 40, 18);
                value.alignment = TextAnchor.MiddleRight;
                var track = Box(row.transform, "Track", 106, 16, 216, 8, Rim);
                var fill = Box(track.transform, "Level", 0, 0, 0, 0, Mint);
                var knob = Box(track.transform, "Handle", 0, 0, 12, 14, White);
                knob.rectTransform.pivot = Vector2.one * .5f;
                var touch = Box(row.transform, "Slider", 99, 0, 230, 40, Color.clear);
                touch.raycastTarget = true;
                var slider = touch.gameObject.AddComponent<Slider>();
                slider.targetGraphic = knob;
                slider.fillRect = fill.rectTransform;
                slider.handleRect = knob.rectTransform;
                return slider;
            }
        }

        public static Button SoundButton(RectTransform group, out Text label)
        {
            var face = Box(group, "Sound", 1172, 336, 244, 54, Navy);
            Box(face.transform, "Base", 0, 50, 244, 4, Rim);
            label = Label(face.transform, "Label", 0, 0, 244, 50, 21);
            label.alignment = TextAnchor.MiddleCenter;
            return Clickable(face);
        }

        public static RectTransform ClassmateBubble(RectTransform canvas, out Text speaker, out Text message)
        {
            var group = Center(canvas, "Classmate bubble", 336, 102);
            var card = Frame(group, "Message", 336, 86);
            speaker = Label(card, "Speaker", 14, 7, 302, 26, 18);
            speaker.fontStyle = FontStyle.Bold;
            message = Label(card, "Line", 14, 35, 302, 37, 21);
            message.resizeTextForBestFit = true;
            message.resizeTextMinSize = 16;
            message.resizeTextMaxSize = 21;
            for (int i = 0; i < 3; i++)
            {
                Box(group, "Tail edge", 153 + i * 5, 85 + i * 5, 30 - i * 10, 5, Rim);
                Box(group, "Tail", 156 + i * 5, 82 + i * 5, 24 - i * 10, 5, Navy);
            }
            group.gameObject.SetActive(false);
            return group;
        }

        public static RectTransform Reminder(RectTransform canvas, Texture2D sheet, out Text message)
        {
            var group = Center(canvas, "Alper reminder", 660, 130);
            var panel = Frame(group, "Speech bubble", 660, 114);
            var tail = Place(group, "Tail", 59, 110, 30, 18);
            for (int i = 0; i < 3; i++)
            {
                Box(tail, "Edge", i * 5, 3 + i * 5, 30 - i * 10, 5, Rim);
                Box(tail, "Fill", 3 + i * 5, i * 5, 24 - i * 10, 5, Navy);
            }
            Artwork(panel, sheet, false, 2, 3, 112, 105);
            Artwork(panel, sheet, true, 136, 14, 152, 22);
            message = Label(panel, "Reminder text", 138, 43, 509, 66, 24);
            return group;
        }

        // A tall bubble fits the spare column beside the editor on ultrawide displays.
        public static void ArrangeReminder(RectTransform group, Text message, bool side)
        {
            var card = (RectTransform)message.transform.parent;
            var size = side ? new Vector2(276, 228) : new Vector2(660, 114);
            group.sizeDelta = size + Vector2.up * 16;
            ((RectTransform)group.Find("Shadow")).sizeDelta = size;
            ((RectTransform)group.Find("Edge")).sizeDelta = size;
            card.sizeDelta = size - Vector2.one * 6;
            ((RectTransform)group.Find("Tail")).anchoredPosition = new Vector2(59, 4 - size.y);
            var portrait = (RectTransform)card.Find("Portrait");
            portrait.anchoredPosition = side ? new Vector2(8, -7) : new Vector2(2, -3);
            portrait.sizeDelta = side ? new Vector2(90, 84) : new Vector2(112, 105);
            ((RectTransform)card.Find("Alper Hoca")).anchoredPosition =
                side ? new Vector2(105, -36) : new Vector2(136, -14);
            message.rectTransform.anchoredPosition = side ? new Vector2(14, -103) : new Vector2(138, -43);
            message.rectTransform.sizeDelta = side ? new Vector2(242, 112) : new Vector2(509, 66);
            message.fontSize = side ? 21 : 24;
        }

        private static void Artwork(Transform parent, Texture2D sheet, bool name, int x, int y, int w, int h)
        {
            var art = Place(parent, name ? "Alper Hoca" : "Portrait", x, y, w, h).gameObject.AddComponent<RawImage>();
            art.texture = sheet;
            var pixels = name ? new Rect(308, 109, 404, 58) : new Rect(1, 0, 308, 289);
            art.uvRect = new Rect(pixels.x / sheet.width, pixels.y / sheet.height,
                pixels.width / sheet.width, pixels.height / sheet.height);
            art.raycastTarget = false;
        }

        private static RectTransform Frame(Transform parent, string name, int width, int height)
        {
            Box(parent, "Shadow", 5, 7, width, height, Shadow);
            Box(parent, "Edge", 0, 0, width, height, Rim);
            return Box(parent, name, 3, 3, width - 6, height - 6, Navy).rectTransform;
        }

        private static Button Clickable(Image face)
        {
            face.raycastTarget = true;
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            return button;
        }

        private static RectTransform Center(Transform parent, string name, int width, int height)
        {
            var rt = Place(parent, name, 0, 0, width, height);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, .5f);
            rt.anchoredPosition = Vector2.zero;
            return rt;
        }

        private static RectTransform Place(Transform parent, string name, int x, int y, int width, int height)
        {
            var rt = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = Vector2.up;
            rt.sizeDelta = new Vector2(width, height);
            rt.anchoredPosition = new Vector2(x, -y);
            return rt;
        }

        private static Image Box(Transform parent, string name, int x, int y, int width, int height, Color color)
        {
            var image = Place(parent, name, x, y, width, height).gameObject.AddComponent<Image>();
            image.raycastTarget = false; image.color = color;
            return image;
        }

        private static Text Label(Transform parent, string name, int x, int y, int width, int height, int size)
        {
            var text = Place(parent, name, x, y, width, height).gameObject.AddComponent<Text>();
            text.font = TurkishFontSupport.DefaultFont();
            text.fontSize = size; text.color = White;
            text.alignment = TextAnchor.UpperLeft;
            text.raycastTarget = false;
            return text;
        }
    }
}
