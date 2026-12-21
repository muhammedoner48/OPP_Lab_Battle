using UnityEngine;
using UnityEngine.UI;

namespace OopLab
{
    [DisallowMultipleComponent]
    public sealed class ProfessorSpeechUI : MonoBehaviour
    {
        // Fixed line breaks keep the words already on screen still as the next letters appear.
        private const string Welcome = "Evet arkadaşlar, bu kadar anlatım yeterli.\n" +
            "Şimdi sıra sizde! Bakalım neler anlamışsınız,\n" +
            "neler anlamamışsınız.\n\n" +
            "Bu testi geçebileceğinizi sanmıyorum.\nUmarım beni yanıltırsınız!";
        private static readonly string[] Messages =
        {
            "Arkadaşlar, yapay zekâ kullanmayalım.",
            "Siz yazılım mühendisi olacaksınız.\nBu sorular sizin için çok kolay!"
        };
        private const float ReminderInterval = 20f;
        private const float ReadingTime = 4.5f;
        private CodingCombatController combat;
        private QuizPanelUI terminal;
        private LabAudio effects;
        private Button soundButton;
        private Text soundLabel;
        private RectTransform canvas, window, menu, welcome, bubble;
        private Transform status, open;
        private Text introText, reminderText;
        private Button finishText, play;
        private float originalSpeed, questionTime, remaining, nextLetter;
        private int written, sent, nextMessage;
        private string line;
        private bool sideBubble;

        public bool InMenu { get; private set; }
        internal bool IsSpeaking => InMenu || (bubble != null && bubble.gameObject.activeSelf);

        internal void Initialize(CodingCombatController controller, QuizPanelUI quiz, RectTransform editor, LabAudio audio)
        {
            combat = controller; terminal = quiz; window = editor; effects = audio;
            InMenu = true;
        }

        private void Start()
        {
            if (terminal == null) return;
            canvas = (RectTransform)transform;
            status = transform.Find("Lab status");
            open = transform.Find("Open Terminal");
            transform.Find("Professor Speech")?.gameObject.SetActive(false);
            var sheet = Resources.Load<Texture2D>("Lab/AlperDialogue");
            if (sheet == null)
            {
                Debug.LogError("Alper Hoca görseli yüklenemedi.", this);
                InMenu = false;
                enabled = false;
                return;
            }

            menu = AlperDialogueLayout.Menu(canvas, sheet, out welcome, out introText, out finishText, out play);
            soundButton = AlperDialogueLayout.SoundButton(welcome, out soundLabel);
            bubble = AlperDialogueLayout.Reminder(canvas, sheet, out reminderText);
            bubble.gameObject.SetActive(false);
            play.gameObject.SetActive(false);
            if (status != null) status.gameObject.SetActive(false);
            if (open != null) open.gameObject.SetActive(false);
            originalSpeed = Time.timeScale;
            ResumeMenu();
            Fit();
        }

        private void OnEnable()
        {
            if (InMenu && menu != null) ResumeMenu();
        }
        private void ResumeMenu()
        {
            Time.timeScale = 0;
            finishText.onClick.AddListener(FinishIntroduction);
            play.onClick.AddListener(StartGame);
            soundButton.onClick.AddListener(effects.Toggle);
            effects.MuteChanged += ShowMute;
            ShowMute(effects.Muted);
        }
        private void ShowMute(bool muted)
        {
            soundLabel.text = muted ? "Ses kapalı   [F8]" : "Ses açık   [F8]";
            soundLabel.color = muted ? TerminalEditorLayout.Soft : TerminalEditorLayout.Mint;
        }
        private void OnDisable()
        {
            if (InMenu && menu != null) LeaveMenu();
        }
        private void LeaveMenu()
        {
            Time.timeScale = originalSpeed;
            finishText.onClick.RemoveListener(FinishIntroduction);
            play.onClick.RemoveListener(StartGame);
            soundButton.onClick.RemoveListener(effects.Toggle);
            effects.MuteChanged -= ShowMute;
        }

        private void FinishIntroduction()
        {
            introText.text = Welcome;
            written = Welcome.Length;
            finishText.interactable = false;
            play.gameObject.SetActive(true);
            play.Select();
        }
        private void StartGame()
        {
            if (!InMenu || written < Welcome.Length) return;
            LeaveMenu();
            InMenu = false;
            menu.gameObject.SetActive(false);
            effects.BeginGame();
            if (status != null) status.gameObject.SetActive(true);
            if (open != null) open.gameObject.SetActive(true);
            NewQuestion();
        }

        internal void NewQuestion()
        {
            questionTime = 0;
            sent = 0;
            if (bubble != null) bubble.gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            if (InMenu)
            {
                if (written < Welcome.Length && Type(introText, Welcome, Mathf.Min(.1f, Time.unscaledDeltaTime)))
                    FinishIntroduction();
                return;
            }
            if (terminal == null) return;
            // Only time spent looking at an unanswered question counts. Esc preserves the draft and clock.
            if (!terminal.IsSolving || !combat.AcceptingAnswers || combat.IsShowingAttack)
            {
                bubble.gameObject.SetActive(false);
                return;
            }
            float dt = Time.deltaTime;
            questionTime += dt;
            if (sent < Messages.Length && questionTime > (sent + 1) * ReminderInterval)
            {
                line = Messages[nextMessage];
                nextMessage = (nextMessage + 1) % Messages.Length;
                sent++;
                written = 0; nextLetter = 0; remaining = ReadingTime;
                reminderText.text = "";
                Fit();
                bubble.gameObject.SetActive(true);
            }
            if (!bubble.gameObject.activeSelf) return;
            if (written < line.Length) Type(reminderText, line, dt);
            else if ((remaining -= dt) <= 0) bubble.gameObject.SetActive(false);
        }

        private bool Type(Text label, string text, float dt)
        {
            nextLetter -= dt;
            if (nextLetter > 0) return false;
            while (nextLetter <= 0 && written < text.Length)
            {
                char c = text[written++];
                nextLetter += c == '.' || c == '!' ? .23f : c == ',' ? .14f : c == ' ' ? .02f : .045f;
            }
            // Invisible trailing characters reserve word wraps in the narrower side panel.
            label.text = written == text.Length ? text : text.Substring(0, written) +
                (sideBubble && label == reminderText ? "<color=#00000000>" + text.Substring(written) + "</color>" :
                "<color=#63E6BD>_</color>");
            return written == text.Length;
        }

        private void OnRectTransformDimensionsChange() => Fit();

        private void Fit()
        {
            if (welcome == null || bubble == null) return;
            var area = canvas.rect;
            float size = Mathf.Min(1, (area.width - 56) / welcome.rect.width, (area.height - 52) / welcome.rect.height);
            welcome.localScale = Vector3.one * Mathf.Max(.1f, size);
            float free = area.height - window.rect.height * window.localScale.y - window.anchoredPosition.y;
            const float top = 102;
            bool side = free - top < 104;
            if (side != sideBubble)
            {
                sideBubble = side;
                AlperDialogueLayout.ArrangeReminder(bubble, reminderText, side);
            }
            if (side)
            {
                float gap = (area.width - window.rect.width * window.localScale.x) * .5f;
                float scale = Mathf.Min(1, (gap - 24) / bubble.rect.width, (area.height - top - 24) / bubble.rect.height);
                bubble.localScale = Vector3.one * Mathf.Max(.1f, scale);
                bubble.anchoredPosition = new Vector2((gap - area.width) * .5f, (area.height * .5f - free) * .5f);
                return;
            }
            float factor = Mathf.Min(1, (area.width - 32) / bubble.rect.width, (free - top - 10) / bubble.rect.height);
            bubble.localScale = Vector3.one * Mathf.Max(.1f, factor);
            bubble.anchoredPosition = Vector2.up * ((area.height - free - top) * .5f);
        }
    }
}
