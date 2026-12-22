using UnityEngine;
using UnityEngine.UI;
using static OopLab.TerminalEditorLayout;

namespace OopLab
{
    /// <summary>Drawn once over the original Canvas at play time, including in pre-terminal scenes.</summary>
    internal sealed class BattleBar : MonoBehaviour
    {
        private RectTransform canvas, root;
        private Font face;
        private Text status, result, openLabel;
        private bool refreshText;
        private Image[] chain = new Image[9];
        private Image playerTrail, bossTrail;
        private Image player, boss;
        private GameObject banner;
        private Sprite portrait;
        private readonly Color gold = new Color32(255, 211, 100, 255);
        private readonly Color edge = new Color32(61, 84, 112, 255);
        private readonly Color baseColor = new Color32(11, 21, 38, 255);
        private readonly Color card = new Color32(23, 39, 61, 255);

        public void Build(RectTransform parent, CodingCombatController combat, Transform open,
            out Image studentFill, out Image bossFill, out Text studentLabel, out Text bossLabel,
            out Text combo, out Text stage)
        {
            canvas = parent;
            face = TurkishFontSupport.DefaultFont();
            root = Rect(parent, "Lab status", 0, 0, 1512, 92);
            root.anchorMin = root.anchorMax = root.pivot = new Vector2(.5f, 1);
            root.anchoredPosition = Vector2.down * 12;
            root.SetAsFirstSibling();
            var sheet = combat.Professor.GetComponent<SpriteRenderer>().sprite;
            if (sheet != null && sheet.texture.width == 512 && sheet.texture.height == 640)
                portrait = Sprite.Create(sheet.texture, new Rect(31, 446, 66, 66), new Vector2(.5f, .5f), 66, 0, SpriteMeshType.FullRect);

            player = Gauge(false, LabArt.Portrait, Mint, out studentLabel, out playerTrail);
            boss = Gauge(true, portrait != null ? portrait : sheet, Error, out bossLabel, out bossTrail);
            studentFill = player; bossFill = boss;
            var center = Card(root, "Combo", 612, 0, 288, 84, edge);
            var pear = combat.Professor.VisualController?.PearPrefab;
            if (pear != null) Icon(center, pear.GetComponent<SpriteRenderer>().sprite, 14, 10, 48);
            combo = Label(center, "Multiplier", 66, 9, 210, 42, 24, gold, TextAnchor.MiddleLeft);
            for (int i = 0; i < chain.Length; i++)
                chain[i] = Block(center, "Charge", 19 + 28 * i, 59, 24, 8, Slate);
            stage = Label(root, "Progress", 952, 9, 195, 32, 17, Soft, TextAnchor.MiddleLeft);

            var dock = (RectTransform)open;
            if (dock != null)
            {
                dock.anchorMin = dock.anchorMax = dock.pivot = new Vector2(.5f, 0);
                dock.sizeDelta = new Vector2(302, 55);
                dock.anchoredPosition = new Vector2(0, 12);
                dock.GetComponent<Image>().color = Mint;
                var label = openLabel = dock.Find("Label").GetComponent<Text>();
                label.font = face; label.fontStyle = FontStyle.Bold; label.fontSize = 20; label.color = Ink;
                label.resizeTextForBestFit = false;
                Place(label.rectTransform, 0, 0, 302, 55);
                Block(dock, "Base", 0, 51, 302, 4, new Color32(33, 154, 135, 255));
                Border(dock, Ink, 3);
            }
            var notice = Card(parent, "Throw feedback", 0, 0, 334, 60, gold);
            notice.anchorMin = notice.anchorMax = notice.pivot = new Vector2(.5f, 0);
            notice.anchoredPosition = Vector2.up * 26;
            banner = notice.gameObject;
            status = Label(notice, "Result", 10, 5, 314, 50, 22, White, TextAnchor.MiddleCenter);
            banner.SetActive(false);

            var transition = Card(parent, "Stage change", 0, 0, 920, 122, Mint);
            transition.anchorMin = transition.anchorMax = transition.pivot = new Vector2(.5f, .5f);
            transition.anchoredPosition = Vector2.down * 145;
            result = Label(transition, "Stage title", 24, 10, 872, 102, 26, new Color32(245, 188, 255, 255), TextAnchor.MiddleCenter);
            Transition = transition.gameObject;
            Transition.SetActive(false);
            Resize();
        }
        public GameObject Transition { get; private set; }
        public Text TransitionText => result;
        private void OnDestroy() { if (portrait != null) Destroy(portrait); }
        private void OnRectTransformDimensionsChange() => Resize();
        private void Resize()
        {
            if (root == null || Transition == null) return;
            refreshText = true;
            root.localScale = Vector3.one * Mathf.Min(1f, Mathf.Max(.1f, (canvas.rect.width - 40) / 1512f));
            Transition.transform.localScale = Vector3.one * Mathf.Clamp((canvas.rect.width - 48) / 920, .1f, 1f);
        }

        private Image Gauge(bool right, Sprite avatar, Color color, out Text label, out Image delayed)
        {
            var r = Card(root, right ? "Hoca" : "Student", right ? 914 : 0, 0, 598, 84, edge);
            int iconX = right ? 518 : 10, barX = right ? 26 : 88;
            Block(r, "Portrait edge", iconX, 9, 68, 66, color);
            Block(r, "Portrait well", iconX + 2, 11, 64, 62, Slate);
            Icon(r, avatar, iconX + 3, 12, 61);
            label = Label(r, "Health", barX, 7, 484, 36, 21, White, right ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft);
            Block(r, "Meter", barX - 3, 44, 490, 23, baseColor);
            delayed = Block(r, "Recent damage", barX, 47, 484, 17, White);
            var fill = Block(r, "Remaining", barX, 47, 484, 17, color);
            foreach (var image in new[] { delayed, fill })
            {
                image.sprite = LabArt.Pixel;
                image.type = Image.Type.Filled; image.fillMethod = Image.FillMethod.Horizontal;
                image.fillOrigin = right ? 1 : 0;
            }
            Block(r, "Gloss", barX, 47, 484, 3, new Color(1,1,1,.27f));
            for (int i = 1; i < 10; i++) Block(r, "Tick", barX + Mathf.Round(i * 48.4f), 47, 3, 17, baseColor);
            return fill;
        }
        private static void Redraw(Text label)
        {
            label.cachedTextGenerator.Invalidate();
            label.SetVerticesDirty();
        }

        public void Step(float elapsed)
        {
            if (refreshText)
            {
                // The canvas scaler can change pixel density after the HUD has been built.
                refreshText = false;
                foreach (var label in root.GetComponentsInChildren<Text>()) Redraw(label);
                if (openLabel != null) Redraw(openLabel);
            }
            playerTrail.fillAmount = Mathf.MoveTowards(playerTrail.fillAmount, player.fillAmount, elapsed * .45f);
            bossTrail.fillAmount = Mathf.MoveTowards(bossTrail.fillAmount, boss.fillAmount, elapsed * .45f);
        }
        public void Combo(float multiplier)
        {
            for (int i = 0; i < chain.Length; i++)
                chain[i].color = i <= (multiplier - 1) * 4 ? gold : edge;
        }
        public void Action(bool visible, bool correct, bool critical, string multiplier, CodeEffect effect, int shot)
        {
            banner.SetActive(visible);
            if (!visible) return;
            status.color = correct ? (critical ? gold : Mint) : Error;
            status.text = correct ? (critical ? "KRİTİK!    " : "DOĞRU!    ") + multiplier : "YANLIŞ YANIT";
            if (effect == CodeEffect.Normal) return;
            status.color = PearProjectile.Tint(effect, critical ? 2 : 1);
            switch (effect)
            {
                case CodeEffect.TripleThrow: status.text = $"i = {shot - 1}     ATIŞ {shot}/3     {multiplier}"; break;
                case CodeEffect.IcePear: status.text = "BUZ ARMUDU    " + multiplier; break;
                case CodeEffect.FirePear: status.text = "ALEVLİ ARMUT    " + multiplier; break;
            }
        }
        public void StyleResult(GameObject panel, Text title, Text message)
        {
            if (panel == null) return;
            panel.GetComponent<Image>().color = card;
            Border((RectTransform)panel.transform, edge, 3);
            if (title != null) { title.alignment = TextAnchor.MiddleCenter; title.color = Mint; title.fontStyle = FontStyle.Bold; }
            if (message != null) { message.alignment = TextAnchor.MiddleCenter; message.color = White; }
            var restart = panel.transform.Find("Restart");
            if (restart == null) return;
            restart.GetComponent<Image>().color = Mint;
            var label = restart.Find("Label").GetComponent<Text>();
            label.text = "YENİDEN DENE";
            label.font = face; label.fontSize = 21;
            label.color = Ink; label.alignment = TextAnchor.MiddleCenter; label.fontStyle = FontStyle.Bold;
        }

        private static void Place(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = rt.pivot = Vector2.up;
            rt.sizeDelta = new Vector2(w, h); rt.anchoredPosition = new Vector2(x, -y);
        }
        private static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
        {
            var rt = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rt.SetParent(parent, false); Place(rt, x, y, w, h); return rt;
        }
        private static Image Block(Transform parent, string name, float x, float y, float w, float h, Color c)
        {
            var image = Rect(parent, name, x, y, w, h).gameObject.AddComponent<Image>();
            image.color = c; image.raycastTarget = false; return image;
        }
        private static void Icon(Transform r, Sprite sprite, float x, float y, float w)
        {
            if (sprite == null) return;
            var icon = Block(r, "Icon", x, y, w, w, Color.white);
            icon.sprite = sprite; icon.preserveAspect = true;
        }
        private static void Border(RectTransform r, Color c, float width)
        {
            var outline = r.gameObject.AddComponent<Outline>();
            outline.effectColor = c; outline.effectDistance = new Vector2(width, -width);
        }
        private RectTransform Card(Transform parent, string name, float x, float y, float w, float h, Color rim)
        {
            var rt = Rect(parent, name, x, y, w, h);
            Block(rt, "Shadow", 4, 6, w, h, new Color(0,0,0,.45f));
            Block(rt, "Rim", 0, 0, w, h, rim);
            Block(rt, "Inset", 2, 2, w-4, h-4, baseColor);
            Block(rt, "Face", 5, 5, w-10, h-11, card);
            return rt;
        }
        private Text Label(Transform parent, string name, int x, int y, int w, int h, int size, Color color, TextAnchor anchor)
        {
            var label = Rect(parent, name, x, y, w, h).gameObject.AddComponent<Text>();
            label.font = face; label.fontSize = size; label.color = color; label.fontStyle = FontStyle.Bold;
            label.alignment = anchor; label.raycastTarget = false;
            label.resizeTextForBestFit = true; label.resizeTextMinSize = 13; label.resizeTextMaxSize = size;
            return label;
        }
    }
}
