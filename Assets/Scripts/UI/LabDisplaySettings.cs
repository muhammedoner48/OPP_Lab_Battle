using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static OopLab.TerminalEditorLayout;

namespace OopLab
{
    internal static partial class AlperDialogueLayout
    {
        internal static Text Selector(Transform page, string name, string caption, int y, Action<int> change)
        {
            var title = Label(page, name + " title", 58, y, 408, 28, 19);
            title.text = caption;
            title.color = Soft;
            var row = Box(page, name, 58, y + 33, 408, 52, Navy).transform;
            var value = Label(row, "Value", 56, 0, 296, 52, 23);
            value.alignment = TextAnchor.MiddleCenter;
            value.fontStyle = FontStyle.Bold;
            Arrow("Prev", "<", 0, -1);
            Arrow("Next", ">", 354, 1);
            return value;

            void Arrow(string id, string glyph, int x, int delta)
            {
                var face = Box(row, id, x, 0, 54, 52, new Color32(45, 70, 102, 255));
                var label = Label(face.transform, "Arrow", 0, 0, 54, 52, 28);
                label.text = glyph;
                label.alignment = TextAnchor.MiddleCenter;
                label.color = Mint;
                Clickable(face).onClick.AddListener(() => change(delta));
            }
        }

        internal static Button ApplyDisplay(Transform page)
        {
            var face = Box(page, "Apply", 58, 303, 408, 57, Mint);
            var label = Label(face.transform, "Label", 0, 0, 408, 57, 23);
            label.alignment = TextAnchor.MiddleCenter;
            label.fontStyle = FontStyle.Bold;
            label.color = Ink;
            Box(page, "Divider", 58, 388, 408, 2, Rim);
            return Clickable(face);
        }
    }

    internal sealed class LabDisplaySettings
    {
        private static readonly FullScreenMode[] Modes = {
            FullScreenMode.Windowed, FullScreenMode.FullScreenWindow,
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            FullScreenMode.ExclusiveFullScreen
#endif
        };
        private readonly List<Vector2Int> sizes = new List<Vector2Int>();
        private readonly Text modeText, sizeText, applyText, backText;
        private readonly Button apply;
        private readonly Action click;
        private FullScreenMode originalMode;
        private Vector2Int originalSize;
        private Vector2Int lastWindow, lastFullscreen;
        private FullScreenMode fullscreen = FullScreenMode.FullScreenWindow;
        private int sizeIndex, modeIndex, lastSecond;
        private float deadline;
        private bool Previewing => deadline > 0;
        private static Vector2Int CurrentSize => new Vector2Int(Screen.width, Screen.height);

        public LabDisplaySettings(RectTransform page, Action click)
        {
            this.click = click;
            modeText = AlperDialogueLayout.Selector(page, "Mode", "Ekran modu    [F11]", 90, step =>
            {
                if (Previewing) return;
                modeIndex = (modeIndex + Modes.Length + step) % Modes.Length;
                click(); Paint();
            });
            sizeText = AlperDialogueLayout.Selector(page, "Resolution", "Çözünürlük", 195, step =>
            {
                if (Previewing) return;
                sizeIndex = (sizeIndex + sizes.Count + step) % sizes.Count;
                click(); Paint();
            });
            apply = AlperDialogueLayout.ApplyDisplay(page);
            applyText = apply.GetComponentInChildren<Text>(true);
            backText = page.Find("Back/Label").GetComponent<Text>();
            apply.onClick.AddListener(Apply);
        }

        // Unity remembers the active Windows display mode and size between launches.
        // Read them again so native Alt+Enter changes are reflected in the menu.
        public void Refresh()
        {
            originalMode = Screen.fullScreenMode;
            originalSize = CurrentSize;
            modeIndex = Mathf.Max(0, Array.IndexOf(Modes, originalMode));
            sizes.Clear();
            foreach (var r in Screen.resolutions)
            {
                var size = new Vector2Int(r.width, r.height);
                if (r.width >= 1024 && r.height >= 600 && !sizes.Contains(size)) sizes.Add(size);
            }
            if (!sizes.Contains(originalSize)) sizes.Add(originalSize);
            sizes.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
            sizeIndex = sizes.IndexOf(originalSize);
            Paint();
        }

        private void Paint()
        {
            var mode = Modes[modeIndex];
            modeText.text = mode == FullScreenMode.Windowed ? "Pencereli" :
                mode == FullScreenMode.ExclusiveFullScreen ? "Özel tam ekran" : "Tam ekran (kenarlıksız)";
            var size = sizes[sizeIndex];
            sizeText.text = size.x + " × " + size.y;
            apply.interactable = Previewing || mode != originalMode || size != originalSize;
            applyText.text = Previewing ? $"Koru  ({lastSecond} sn)" : "Uygula";
            backText.text = Previewing ? "Geri al" : "Geri";
            foreach (var row in new[] {modeText, sizeText})
                foreach (var button in row.transform.parent.GetComponentsInChildren<Button>(true))
                    button.interactable = !Previewing;
        }

        private void Apply()
        {
            click();
            if (Previewing)
            {
                deadline = 0;
                Refresh();
                return;
            }
            var size = sizes[sizeIndex];
            lastSecond = 12;
            deadline = Time.unscaledTime + lastSecond;
            Screen.SetResolution(size.x, size.y, Modes[modeIndex]);
            Paint();
        }

        public void CancelPreview()
        {
            if (!Previewing) return;
            deadline = 0;
            Screen.SetResolution(originalSize.x, originalSize.y, originalMode);
            modeIndex = Mathf.Max(0, Array.IndexOf(Modes, originalMode));
            sizeIndex = sizes.IndexOf(originalSize);
            Paint();
        }

        public void Tick()
        {
            if (!Previewing)
            {
                if (Screen.fullScreenMode != originalMode || CurrentSize != originalSize) Refresh();
                return;
            }
            int seconds = Mathf.CeilToInt(deadline - Time.unscaledTime);
            if (seconds <= 0) CancelPreview();
            else if (seconds != lastSecond)
            {
                lastSecond = seconds;
                applyText.text = $"Koru  ({seconds} sn)";
            }
        }

        public void Toggle()
        {
            if (Previewing) { CancelPreview(); return; }
            if (Screen.fullScreen)
            {
                lastFullscreen = CurrentSize;
                fullscreen = Screen.fullScreenMode;
                if (lastWindow == Vector2Int.zero)
                {
                    var desktop = Screen.currentResolution;
                    int width = Mathf.Min(1280, desktop.width * 4 / 5, desktop.height * 64 / 45);
                    lastWindow = new Vector2Int(width, width * 9 / 16);
                }
                Screen.SetResolution(lastWindow.x, lastWindow.y, FullScreenMode.Windowed);
            }
            else
            {
                lastWindow = CurrentSize;
                var desktop = Screen.currentResolution;
                if (lastFullscreen == Vector2Int.zero) lastFullscreen = new Vector2Int(desktop.width, desktop.height);
                Screen.SetResolution(lastFullscreen.x, lastFullscreen.y, fullscreen);
            }
        }
    }

    public sealed partial class ProfessorSpeechUI
    {
        private LabDisplaySettings display;
        internal void ToggleDisplay() => display?.Toggle();
    }
}
