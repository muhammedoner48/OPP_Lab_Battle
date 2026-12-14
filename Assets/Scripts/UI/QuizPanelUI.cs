using System.Collections;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace OopLab
{
    /// <summary>Free-text editor. Focus is deferred until the EventSystem has processed the current key.</summary>
    public sealed class QuizPanelUI : MonoBehaviour
    {
        [SerializeField] private CodingCombatController combat;
        [SerializeField] private GameObject panel;
        [SerializeField] private Text prompt;
        [SerializeField] private Text code;
        [SerializeField] private Text feedback;
        [SerializeField] private InputField codeInput;
        [SerializeField] private Button runButton;
        private Coroutine focus;
        public bool IsOpen => panel != null && panel.activeSelf;
        public bool IsTyping => IsOpen && codeInput != null && codeInput.isFocused;
        private void Awake() { EnsureEditor(); }

        private void Update()
        {
            if (!IsOpen || combat == null || !combat.AcceptingAnswers) return;
#if ENABLE_INPUT_SYSTEM
            var keyboard = Keyboard.current;
            if (keyboard != null && (keyboard.leftCtrlKey.isPressed || keyboard.rightCtrlKey.isPressed) &&
                (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)) SubmitCode();
#elif ENABLE_LEGACY_INPUT_MANAGER
            if ((Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) &&
                (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))) SubmitCode();
#endif
        }

        private void EnsureEditor()
        {
            if (panel == null) return;
            TerminalEditorLayout.RemoveLegacyAnswers(panel.transform);
            TerminalEditorLayout.RemoveTimedControls(panel.transform);
            if (codeInput == null || runButton == null)
            {
                // Migrate scenes saved before the free-text editor fields existed.
                foreach (string name in new[] { "Code Input", "Run Code" })
                {
                    var old = panel.transform.Find(name);
                    if (old == null) continue;
                    old.gameObject.SetActive(false);
                    if (Application.isPlaying) { old.SetParent(null); Destroy(old.gameObject); }
                    else DestroyImmediate(old.gameObject);
                }
                TerminalEditorLayout.Create(panel.transform, TurkishFontSupport.DefaultFont(), out codeInput, out runButton);
                runButton.onClick.AddListener(SubmitCode);
            }
            var panelRect = panel.GetComponent<RectTransform>();
            TerminalEditorLayout.Configure(codeInput, runButton);
            panelRect.sizeDelta = new Vector2(1120, TerminalEditorLayout.PanelHeight);
            if (prompt != null) Layout(prompt.rectTransform, new Vector2(20, -55), new Vector2(1080, 65));
            if (code != null) Layout(code.rectTransform, new Vector2(25, -125), new Vector2(1070, 30));
            if (feedback != null) Layout(feedback.rectTransform, new Vector2(20, -520), new Vector2(1080, 70));
            SetLabel(transform.Find("Open Terminal/Label"), TerminalEditorLayout.OpenLabel);
            SetLabel(panel.transform.Find("IDE Title"), TerminalEditorLayout.HeaderLabel);
            SetLabel(panel.transform.Find("Close/Label"), "KAPAT [ESC]");
        }
        private static void Layout(RectTransform rect, Vector2 at, Vector2 size)
        {
            if (rect == null) return;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = at; rect.sizeDelta = size;
        }
        private static void SetLabel(Transform target, string value)
        { if (target != null && target.TryGetComponent<Text>(out var label)) label.text = value; }
        private void OnEnable()
        {
            if (combat == null) return;
            combat.QuestionChanged += Display;
            combat.AnswerResolved += Resolved; combat.GameEnded += Ended; combat.TransitionStarted += Transition;
            combat.StageChanged += StageChanged;
        }
        private void OnDisable()
        {
            if (focus != null) { StopCoroutine(focus); focus = null; }
            if (combat == null) return;
            combat.QuestionChanged -= Display;
            combat.AnswerResolved -= Resolved; combat.GameEnded -= Ended; combat.TransitionStarted -= Transition;
            combat.StageChanged -= StageChanged;
        }
        public void Show()
        {
            if (combat == null || panel == null || combat.IsFinished || combat.IsTransitioning) return;
            EnsureEditor();
            panel.SetActive(true);
            if (combat.CurrentQuestion != null) Display(combat.CurrentQuestion, false);
        }
        public void Hide()
        {
            if (focus != null) { StopCoroutine(focus); focus = null; }
            if (codeInput != null) codeInput.DeactivateInputField();
            if (panel != null) panel.SetActive(false);
        }
        public void SubmitCode()
        {
            if (!IsOpen || codeInput == null || combat == null || !combat.AcceptingAnswers) return;
            string submission = codeInput.text;
            if (combat.SubmitCode(submission)) codeInput.SetTextWithoutNotify("");
        }
        private void Display(CodingQuestionSO question) { Display(question, true); }
        private void Display(CodingQuestionSO question, bool clear)
        {
            if (prompt != null) prompt.text = question != null ? combat.ProfessorPrompt : "Soru hazırlanıyor...";
            if (code != null) code.text = CodeSyntaxHighlighter.Format(question != null ? question.CodeSnippet : "");
            bool ready = combat != null && combat.AcceptingAnswers && question != null && question.IsValid;
            if (codeInput != null)
            { if (clear) codeInput.SetTextWithoutNotify(""); codeInput.interactable = true; codeInput.readOnly = !ready; }
            if (runButton != null) runButton.interactable = ready;
            if (ready)
            {
                if (feedback != null) { feedback.text = "Kodunuz hazır olduğunda Ctrl+Enter ile çalıştırın."; feedback.color = Color.white; }
            }
            RequestFocus();
        }
        private void RequestFocus()
        {
            if (!IsOpen || codeInput == null || !Application.isPlaying || !isActiveAndEnabled) return;
            if (focus != null) StopCoroutine(focus);
            focus = StartCoroutine(FocusNextFrame());
        }
        private IEnumerator FocusNextFrame()
        {
            yield return null;
            if (IsOpen && codeInput != null && codeInput.interactable)
            { codeInput.Select(); codeInput.ActivateInputField(); }
            focus = null;
        }
        private void Resolved(bool correct, int damage, string message)
        {
            if (feedback != null)
            { feedback.text = message; feedback.color = correct ? new Color(0.4f, 1f, 0.7f) : new Color(1f, 0.5f, 0.4f); }
            if (codeInput != null) { codeInput.SetTextWithoutNotify(""); codeInput.interactable = true; codeInput.readOnly = true; }
            if (runButton != null) runButton.interactable = false;
            RequestFocus();
        }
        private void Transition(string message) { Hide(); }
        private void StageChanged(CourseLevel stage) { Show(); }
        private void Ended(bool won) { Hide(); }
    }
}
