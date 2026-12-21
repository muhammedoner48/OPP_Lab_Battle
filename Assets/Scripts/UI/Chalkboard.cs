using UnityEngine;
using UnityEngine.UI;

namespace OopLab
{
    // A world-space surface over the painted green area in the 24 px/unit campus.
    public sealed class Chalkboard : MonoBehaviour
    {
        private HocaVolta teacher;
        private LabAudio effects;
        private Text chalk;
        private string line;
        private float elapsed;
        private int written;
        private bool waiting;

        private void Build(LabRoomLayout room)
        {
            var surface = new GameObject("Classroom board", typeof(RectTransform), typeof(Canvas), typeof(Image));
            var rect = (RectTransform)surface.transform;
            rect.SetParent(room.transform, false);
            rect.localPosition = new Vector3(0, 277f / 24, 0);
            rect.localScale = Vector3.one / 96f;
            rect.sizeDelta = new Vector2(872, 148);
            var canvas = surface.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = -17;
            var green = surface.GetComponent<Image>();
            green.color = new Color32(25, 80, 86, 255);
            green.raycastTarget = false;
            chalk = new GameObject("Chalk", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            var text = chalk.rectTransform;
            text.SetParent(rect, false);
            text.anchorMin = Vector2.zero;
            text.anchorMax = Vector2.one;
            text.sizeDelta = new Vector2(-32, -12);
            chalk.font = TurkishFontSupport.DefaultFont();
            chalk.color = new Color32(231, 251, 223, 255);
            chalk.supportRichText = false;
            chalk.raycastTarget = false;
            chalk.alignment = TextAnchor.MiddleLeft;
            chalk.resizeTextForBestFit = true;
            chalk.fontSize = chalk.resizeTextMaxSize = 52;
            chalk.resizeTextMinSize = 18;
            surface.SetActive(false);
        }

        internal void Write(string example, HocaVolta mover, LabAudio audio)
        {
            Erase();
            if (string.IsNullOrWhiteSpace(example)) return;
            if (chalk == null)
            {
                var room = FindAnyObjectByType<LabRoomLayout>();
                if (room == null) return;
                Build(room);
            }
            line = example;
            chalk.fontSize = chalk.resizeTextMaxSize = Mathf.Clamp(1400 / line.Length, 32, 52);
            effects = audio;
            teacher = mover;
            waiting = teacher != null && teacher.VisitBoard();
            elapsed = 0;
            written = 0;
        }

        private void Update()
        {
            if (string.IsNullOrEmpty(line) || chalk == null) return;
            if (waiting && teacher != null && !teacher.AtBoard) return;
            if (written == 0)
            {
                chalk.transform.parent.gameObject.SetActive(true);
                if (effects != null) effects.WriteChalk();
            }
            elapsed += Time.deltaTime;
            int count = Mathf.Min(line.Length, 1 + (int)(elapsed * 24));
            if (written != count)
            {
                written = count;
                chalk.text = line.Substring(0, count);
            }
            if (count < line.Length || elapsed < line.Length / 24f + 1.2f) return;
            if (teacher != null) teacher.LeaveBoard();
            line = null;
        }

        internal void Erase()
        {
            line = null;
            if (teacher != null) teacher.LeaveBoard();
            teacher = null;
            if (chalk == null) return;
            chalk.text = "";
            chalk.transform.parent.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (chalk != null) Destroy(chalk.transform.parent.gameObject);
        }
    }
}
