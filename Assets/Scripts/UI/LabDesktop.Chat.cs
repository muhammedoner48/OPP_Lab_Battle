using UnityEngine;
using UnityEngine.UI;
using static OopLab.TerminalEditorLayout;
using Author = OopLab.ClassChat.Author;

namespace OopLab
{
    internal sealed partial class LabDesktop
    {
        internal readonly ClassChat Chat = new ClassChat();
        private const int PageSize = 6;
        private static readonly string[] Members = { "Mert", "Ece", "Deniz", "Alper Hoca", "Sen" };
        private static readonly Color[] MemberColors = { new Color32(202, 172, 255, 255), new Color32(255, 209, 126, 255),
            new Color32(137, 216, 255, 255), Mint, White };
        private sealed class Row
        {
            public RectTransform Root;
            public Image Card;
            public RawImage Avatar;
            public Text Name, Body, Event;
        }
        private readonly Row[] rows = new Row[PageSize];
        private RectTransform chatWindow;
        private Button toast, older, newer, mute, ask, wake;
        private Text toastLine, muteLabel, groupInfo, page, empty, count;
        private Image badge;
        private Texture2D teacherSheet;
        private float toastTime;
        private int historyEnd; // Zero follows new messages. Otherwise hold the page while reading.

        private void BuildChat(RectTransform panel)
        {
            teacherSheet = Resources.Load<Texture2D>("Lab/AlperDialogue");
            chatWindow = Document(panel, LabApp.Chat);
            Box(chatWindow, "Sidebar", 0, 76, 338, 598, new Color32(18, 36, 49, 255));
            Label(chatWindow, "Section", "SINIF GRUBU", 28, 102, 270, 26, 16, Mint, true);
            Label(chatWindow, "Group", "Yazılım Mühendisliği", 28, 137, 296, 36, 24, White, true);
            groupInfo = Label(chatWindow, "Members", "", 28, 177, 280, 31, 18, Soft);
            for (int i = 0; i < 4; i++)
            {
                var item = Rect(chatWindow, "Member " + i, 28, 224 + 66 * i, 280, 58);
                var art = Portrait(item, 0, 4);
                SetPortrait(art, (Author)i);
                Label(item, "Name", Members[i], 69, 0, 190, 58, 20, MemberColors[i], true);
            }
            mute = TextButton(chatWindow, "Mute", "", 28, 502, 282, () => { Chat.Muted = !Chat.Muted; RefreshChat(); });
            muteLabel = LabelOf(mute);
            Label(chatWindow, "Local", "Oyun içi sohbet", 28, 578, 270, 35, 17, Soft);
            Box(chatWindow, "Thread", 338, 76, 1022, 598, new Color32(10, 27, 37, 255));
            empty = Label(chatWindow, "Waiting", "Mert yazıyor...", 379, 118, 600, 42, 22, Soft);
            for (int i = 0; i < rows.Length; i++)
            {
                var root = Rect(chatWindow, "Message " + i, 366, 90 + i * 80, 965, 74);
                var row = rows[i] = new Row { Root = root };
                row.Avatar = Portrait(root, 0, 10);
                row.Card = Box(root, "Bubble", 68, 0, 800, 72, Slate);
                row.Name = Label(row.Card.transform, "Sender", "", 16, 5, 670, 25, 16, Mint, true);
                row.Body = Label(row.Card.transform, "Body", "", 16, 29, 760, 36, 21, White);
                row.Event = Label(root, "Event", "", 0, 12, 965, 48, 19, Mint);
                row.Event.alignment = TextAnchor.MiddleCenter;
            }
            older = TextButton(chatWindow, "Older", "Önceki", 366, 593, 124, () => Navigate(true));
            page = Label(chatWindow, "Range", "", 495, 593, 122, 60, 16, Soft);
            page.alignment = TextAnchor.MiddleCenter;
            newer = TextButton(chatWindow, "Newer", "Sonraki", 622, 593, 124, () => Navigate(false));
            ask = TextButton(chatWindow, "Ask", "Notlar kimde?", 773, 593, 241, () => Reply(true));
            wake = TextButton(chatWindow, "Wake", "Mert, uyandın mı?", 1028, 593, 300, () => Reply(false));

            badge = Box(tabs[(int)LabApp.Chat].transform, "Unread", 148, 10, 32, 30, Mint);
            count = Label(badge.transform, "Count", "", 0, 0, 32, 30, 16, Ink, true);
            count.alignment = TextAnchor.MiddleCenter;
            toast = Control(home, "Chat notification", 762, 26, 565, 102, () => open(LabApp.Chat));
            toast.image.color = new Color32(16, 42, 51, 249);
            Icon(toast.transform, LabApp.Chat, 18, 25, 52);
            Label(toast.transform, "Group", "Yazılım Mühendisliği", 84, 12, 450, 31, 19, Mint, true);
            toastLine = Label(toast.transform, "Preview", "", 84, 43, 455, 46, 19, White);
            toast.gameObject.SetActive(false);
        }

        private RawImage Portrait(Transform parent, int x, int y)
        {
            var art = Rect(parent, "Portrait", x, y, 52, 52).gameObject.AddComponent<RawImage>();
            art.raycastTarget = false;
            return art;
        }

        private void SetPortrait(RawImage image, Author author)
        {
            if (author == Author.Teacher && teacherSheet != null)
            {
                image.texture = teacherSheet;
                image.uvRect = new Rect(1f / teacherSheet.width, 0, 308f / teacherSheet.width, 289f / teacherSheet.height);
                return;
            }
            image.texture = icons;
            image.uvRect = new Rect((6 + (int)author) / 9f, 0, 1f / 9, 1);
        }

        private void ShowChat(bool visible)
        {
            chatWindow.gameObject.SetActive(visible);
            if (visible)
            {
                historyEnd = 0;
                Chat.Read();
            }
            if (Active != LabApp.Home) toast.gameObject.SetActive(false);
            RefreshChat();
        }

        private void Navigate(bool back)
        {
            int end = historyEnd == 0 ? Chat.History.Count : historyEnd;
            historyEnd = back ? Mathf.Max(PageSize, end - PageSize) : end + PageSize;
            if (historyEnd >= Chat.History.Count) { historyEnd = 0; Chat.Read(); }
            RefreshChat();
        }

        private void Reply(bool notes)
        {
            Chat.Ask(notes);
            RefreshChat();
        }

        internal bool TickChat(float dt)
        {
            if (toast.gameObject.activeSelf && (toastTime -= dt) <= 0) toast.gameObject.SetActive(false);
            bool reading = Active == LabApp.Chat && historyEnd == 0;
            if (!Chat.Tick(dt, reading, out bool sound)) return false;
            RefreshChat();
            if (Active == LabApp.Home && !Chat.Muted)
            {
                var last = Chat.History[Chat.History.Count - 1];
                toastLine.text = last.Sender == Author.System ? last.Text : Members[(int)last.Sender] + "   " + last.Text;
                toastTime = 3.4f;
                toast.gameObject.SetActive(true);
            }
            return sound;
        }

        private void RefreshChat()
        {
            badge.gameObject.SetActive(Chat.Unread > 0);
            count.text = Chat.Unread.ToString();
            if (Active != LabApp.Chat) return;
            chatWindow.Find("Member 3").gameObject.SetActive(Chat.Joined);
            groupInfo.text = Chat.Joined ? "2. sınıf   /   5 üye" : "2. sınıf   /   4 üye";
            muteLabel.text = Chat.Muted ? "Bildirimleri aç" : "Sessize al";
            int total = Chat.History.Count;
            int end = historyEnd == 0 ? total : historyEnd;
            int start = Mathf.Max(0, end - PageSize);
            empty.gameObject.SetActive(total == 0);
            page.text = total == 0 ? "" : $"{start+1}–{end} / {total}";
            older.interactable = start > 0;
            newer.interactable = end < total;
            ask.interactable = wake.interactable = Chat.CanAsk && historyEnd == 0;
            for (int i = 0; i < rows.Length; i++)
            {
                var row = rows[i];
                row.Root.gameObject.SetActive(start + i < end);
                if (start + i >= end) continue;
                var msg = Chat.History[start+i];
                bool system = msg.Sender == Author.System, own = msg.Sender == Author.Player;
                row.Event.gameObject.SetActive(system);
                row.Card.gameObject.SetActive(!system);
                row.Avatar.gameObject.SetActive(!system && !own);
                if (system) { row.Event.text = msg.Text; continue; }
                if (!own) SetPortrait(row.Avatar, msg.Sender);
                row.Name.text = Members[(int)msg.Sender];
                row.Name.color = MemberColors[(int)msg.Sender];
                row.Body.text = msg.Text;
                row.Body.color = msg.Deleted ? Soft : White;
                row.Body.fontStyle = msg.Deleted ? FontStyle.Italic : FontStyle.Normal;
                float width = Mathf.Clamp(row.Body.preferredWidth + 44, 220, 864);
                row.Card.color = own ? new Color32(15, 99, 84, 255) : new Color32(34, 55, 70, 255);
                row.Card.rectTransform.sizeDelta = new Vector2(width, 72);
                row.Card.rectTransform.anchoredPosition = new Vector2(own ? 960 - width : 68, 0);
                row.Body.rectTransform.sizeDelta = new Vector2(width - 32, 36);
            }
        }
    }
}
