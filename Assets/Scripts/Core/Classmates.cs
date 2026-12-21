using UnityEngine;
using UnityEngine.UI;

namespace OopLab
{
    // These are the existing seated sprites. Their transforms and the player's seat stay untouched.
    [DisallowMultipleComponent]
    public sealed class Classmates : MonoBehaviour
    {
        private const int Mert = 0, Ece = 1, Deniz = 2;
        private static readonly string[] Names = { "Mert", "Ece", "Deniz" };
        private static readonly string[] Chatter = {
            "Yoklama alındı mı?", "Bu kısmı not alın.", "Sen kaçıncı sorudasın?",
            "Beş dakika daha...", "Bir örnek daha yazdım.", "Bende de aynı soru var."
        };
        private static readonly Color[] Colors = {
            new Color32(195, 168, 255, 255), new Color32(255, 202, 115, 255), new Color32(114, 232, 221, 255)
        };
        private SpriteRenderer[] students = new SpriteRenderer[3];
        private Sprite[] frames = new Sprite[12];
        private CodingCombatController combat;
        private QuizPanelUI terminal;
        private Camera view;
        private RectTransform canvas, bubble;
        private Text speaker, message;
        private float elapsed, wait = 1.4f, remaining;
        private int active = -1, nextLine = 2, pending = -1;
        private string reaction;
        private bool hadStreak;

        internal void Initialize(CodingCombatController controller)
        {
            combat = controller;
            Bind(Mert, 16, 0, 0);
            Bind(Ece, 11, 4, 0);
            Bind(Deniz, 5, 0, 1);
            combat.AnswerResolved += React;
        }

        private void Bind(int actor, int seat, int column, int row)
        {
            var child = transform.Find("Seat " + seat + "/Idle Student");
            if (child == null || !child.TryGetComponent(out SpriteRenderer student)) return;
            students[actor] = student;
            for (int i = 0; i < 4; i++) frames[4 * actor + i] = LabArt.ClassmateFrame(column + i, row);
            SetPose(actor, 0);
        }

        private void Start()
        {
            terminal = FindAnyObjectByType<QuizPanelUI>();
            view = Camera.main;
            if (terminal == null || view == null) return;
            canvas = (RectTransform)terminal.transform;
            bubble = AlperDialogueLayout.ClassmateBubble(canvas, out speaker, out message);
        }

        private void OnEnable()
        {
            if (combat != null) combat.AnswerResolved += React;
        }

        private void OnDisable()
        {
            if (combat != null) combat.AnswerResolved -= React;
            Hide();
        }

        private void OnDestroy()
        {
            if (bubble != null) Destroy(bubble.gameObject);
        }

        // Keep only the latest reaction while the terminal is open.
        private void React(bool correct, int damage, string explanation)
        {
            if (!correct && hadStreak)
            {
                pending = Deniz;
                reaction = "Ben de orada takıldım.";
            }
            else if (correct && combat.LastHitCritical)
            {
                pending = Mert;
                reaction = "O ses neydi?!";
            }
            else if (correct && combat.ComboMultiplier == 1.5f)
            {
                pending = Ece;
                reaction = "İki doğru üst üste!";
            }
            else pending = -1;
            hadStreak = correct;
            if (pending >= 0) wait = .5f;
        }

        private void SetPose(int actor, int pose)
        {
            var student = students[actor];
            if (student == null) return;
            var frame = frames[4 * actor + pose];
            if (frame != null && student.sprite != frame) student.sprite = frame;
        }

        private void Update()
        {
            if (Time.deltaTime <= 0) return;
            elapsed += Time.deltaTime;
            float nap = elapsed % 7f;
            int nod = Mathf.Clamp((int)(Mathf.Min(nap, 7f - nap) * 2), 0, 3);
            SetPose(Mert, active == Mert ? 0 : nod);
            float note = elapsed % 3.2f;
            SetPose(Ece, note < 2.4f ? (int)(note * 7) % 4 : 0);
            float look = elapsed % 6f;
            int turn = Mathf.Clamp((int)(Mathf.Min(look - 1f, 3.6f - look) * 6), 0, 3);
            SetPose(Deniz, active == Deniz ? 3 : turn);
        }

        private void LateUpdate()
        {
            if (bubble == null || combat == null || terminal == null || view == null) return;
            if (combat.IsTransitioning || combat.IsFinished)
            {
                pending = -1;
                hadStreak = false;
                Hide();
                return;
            }
            if (terminal.InMenu || terminal.IsOpen || combat.IsShowingAttack)
            {
                Hide();
                return;
            }
            if (active < 0)
            {
                wait -= Time.deltaTime;
                if (wait > 0) return;
                int actor = pending >= 0 ? pending : nextLine % 3;
                string text = pending >= 0 ? reaction : Chatter[nextLine];
                if (pending < 0) nextLine = (nextLine + 1) % Chatter.Length;
                pending = -1;
                wait = 14f;
                if (students[actor] == null) return;
                active = actor;
                speaker.text = Names[actor];
                speaker.color = Colors[actor];
                message.text = text;
                remaining = 3f;
                bubble.gameObject.SetActive(true);
            }
            remaining -= Time.deltaTime;
            if (remaining <= 0) { Hide(); return; }

            var point = view.WorldToViewportPoint(students[active].transform.position + Vector3.up * 1.05f);
            var size = canvas.rect.size;
            float scale = Mathf.Clamp(size.x / 1400f, .7f, 1f);
            bubble.localScale = Vector3.one * scale;
            float limit = Mathf.Max(0, (size.x - bubble.rect.width * scale) * .5f - 8);
            bubble.anchoredPosition = new Vector2(Mathf.Clamp((point.x - .5f) * size.x, -limit, limit),
                (point.y - .5f) * size.y + bubble.rect.height * .5f * scale);
        }

        private void Hide()
        {
            if (active < 0) return;
            active = -1;
            if (bubble != null) bubble.gameObject.SetActive(false);
        }
    }
}
