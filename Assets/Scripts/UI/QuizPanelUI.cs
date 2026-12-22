using System.Collections;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace OopLab
{
    public sealed class QuizPanelUI : MonoBehaviour
    {
        [SerializeField] private CodingCombatController combat;
        [SerializeField] private GameObject panel;
        [SerializeField] private InputField codeInput;
        [SerializeField] private Button runButton;
        private TerminalEditorLayout editor;
        private LabDesktop desktop;
        private int caret, anchor;
        private ProfessorSpeechUI dialogue;
        private LabAudio effects;
        private Chalkboard board;
        private Transform openButton;
        private CanvasGroup visibility;
        private RectTransform window;
        private float reveal = 1;
        private Coroutine focus;
        private readonly int[] causeOrder = { 0, 1, 2 };
        private int selection = -1;
        private bool hintVisible, reviewing;
        private string draft;
        private CodingQuestionSO shown;
        public bool IsOpen => panel != null && panel.activeSelf;
        public bool IsSolving => IsOpen && (desktop == null || desktop.InWorkspace);
        public bool InMenu => dialogue != null && dialogue.InMenu;
        public bool IsTyping => IsOpen && codeInput != null && codeInput.isFocused;

        private void Awake()
        {
            EnsureEditor();
            if (!Application.isPlaying || combat == null || panel == null) return;
            // Older saved classrooms have the terminal, but no dialogue component.
            if (!TryGetComponent(out dialogue)) dialogue = gameObject.AddComponent<ProfessorSpeechUI>();
            if (!TryGetComponent(out effects)) effects = gameObject.AddComponent<LabAudio>();
            if (!TryGetComponent(out board)) board = gameObject.AddComponent<Chalkboard>();
            dialogue.Initialize(combat, this, window, effects);
        }
        private void OnRectTransformDimensionsChange() => editor?.Fit();

        private void EnsureEditor()
        {
            if (panel == null || editor != null) return;
            editor = new TerminalEditorLayout((RectTransform)panel.transform, TurkishFontSupport.DefaultFont());
            window = (RectTransform)panel.transform;
            visibility = panel.GetComponent<CanvasGroup>();
            if (visibility == null) visibility = panel.AddComponent<CanvasGroup>();
            codeInput = editor.Input; runButton = editor.Run;
            if (runButton.onClick.GetPersistentEventCount() == 0) runButton.onClick.AddListener(SubmitCode);
            if (editor.Close.onClick.GetPersistentEventCount() == 0) editor.Close.onClick.AddListener(Hide);
            editor.Hint.onClick.AddListener(ToggleHint);
            editor.Reset.onClick.AddListener(ClearAnswer);
            for (int i = 0; i < editor.Choices.Length; i++)
            {
                int index = i;
                editor.Choices[i].onClick.AddListener(() => SelectCause(index));
            }
            openButton = transform.Find("Open Terminal");
            var open = openButton != null ? openButton.Find("Label") : null;
            if (open != null && open.TryGetComponent<Text>(out var label))
            {
                label.text = TerminalEditorLayout.OpenLabel;
                label.alignment = TextAnchor.MiddleCenter;
            }
        }

        private void OnEnable()
        {
            if (combat == null) return;
            combat.QuestionChanged += Display; combat.AnswerResolved += Resolved;
            combat.GameEnded += Ended; combat.TransitionStarted += Transition;
            combat.StageChanged += StageChanged;
            if (effects != null) effects.Connect(combat);
        }
        private void OnDisable()
        {
            ClearBoard();
            CancelFocus();
            if (effects != null) effects.Disconnect();
            if (combat == null) return;
            combat.QuestionChanged -= Display; combat.AnswerResolved -= Resolved;
            combat.GameEnded -= Ended; combat.TransitionStarted -= Transition;
            combat.StageChanged -= StageChanged;
        }
        private void Update()
        {
            if (!IsOpen || combat == null) return;
            if (combat.IsShowingAttack || reveal < 1)
            {
                reveal = Mathf.MoveTowards(reveal, combat.IsShowingAttack ? 0 : 1,
                    Time.deltaTime * (combat.IsShowingAttack ? 10 : 5));
                SetVisibility(reveal);
                if (combat.IsShowingAttack || reveal < 1) return;
            }
            if (!IsSolving) return;
            if (reviewing && combat.CanContinue && !runButton.interactable)
            {
                runButton.interactable = true;
                TerminalEditorLayout.LabelOf(runButton).text = "Devam et    Ctrl + Enter";
            }
            if (!combat.AcceptingAnswers && !combat.CanContinue) return;
#if ENABLE_INPUT_SYSTEM
            var keyboard = Keyboard.current;
            if (keyboard != null && (keyboard.leftCtrlKey.isPressed || keyboard.rightCtrlKey.isPressed) &&
                (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)) SubmitCode();
#elif ENABLE_LEGACY_INPUT_MANAGER
            if ((Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) &&
                (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))) SubmitCode();
#endif
        }

        private void LateUpdate()
        {
            if (desktop != null && IsOpen && reveal >= 1 && !combat.IsShowingAttack &&
                !combat.IsTransitioning && !combat.IsFinished && (dialogue == null || !dialogue.IsSpeaking) &&
                desktop.TickChat(Time.deltaTime) && effects != null)
                effects.Message();

            // A taskbar click can deselect the input before Button.onClick runs.
            if (IsSolving && !reviewing && focus == null && codeInput != null && codeInput.isFocused)
            {
                caret = codeInput.selectionFocusPosition;
                anchor = codeInput.selectionAnchorPosition;
            }
        }

        private void OpenApp(LabApp app)
        {
            if (combat.IsShowingAttack || reveal < 1) return;
            CancelFocus();
            codeInput.DeactivateInputField();
            desktop.Show(app);
            codeInput.interactable = desktop.InWorkspace;
            if (!desktop.InWorkspace) return;
            RequestFocus();
        }

        private void SetVisibility(float fraction)
        {
            float opacity = Mathf.SmoothStep(0, 1, fraction);
            visibility.alpha = opacity;
            visibility.interactable = visibility.blocksRaycasts = fraction >= 1;
            window.anchoredPosition = new Vector2(0, Mathf.Lerp(-110, editor.BottomOffset, opacity));
        }

        private void EnsureDesktop()
        {
            if (desktop != null) return;
            desktop = new LabDesktop(window, OpenApp, Hide, () => effects?.WindowClick());
            if (shown != null) desktop.Present(shown);
            codeInput.interactable = false;
        }

        public void Show()
        {
            if (InMenu || combat == null || panel == null || combat.IsFinished || combat.IsTransitioning || combat.IsShowingAttack) return;
            if (!IsOpen && effects != null) effects.OpenTerminal();
            EnsureEditor();
            if (Application.isPlaying) EnsureDesktop();
            reveal = 1; SetVisibility(1);
            if (openButton != null) openButton.gameObject.SetActive(false);
            panel.SetActive(true);
            editor.Fit();
            if (combat.CurrentQuestion != null && combat.CurrentQuestion != shown) Display(combat.CurrentQuestion);
            else if (!reviewing)
            {
                if (draft != null) codeInput.SetTextWithoutNotify(draft);
                draft = null;
                RequestFocus();
            }
        }
        public void Hide()
        {
            if (InMenu || (combat != null && combat.IsShowingAttack)) return;
            CancelFocus();
            if (codeInput != null && IsOpen)
            {
                if (!reviewing) draft = codeInput.text;
                codeInput.DeactivateInputField();
            }
            if (panel != null) panel.SetActive(false);
            if (openButton != null) openButton.gameObject.SetActive(combat != null && !combat.IsFinished && !combat.IsTransitioning);
        }
        private void Display(CodingQuestionSO q)
        {
            ClearBoard();
            if (q == null || !q.IsValid) return;
            if (dialogue != null) dialogue.NewQuestion();
            EnsureEditor();
            shown = q; reviewing = false; hintVisible = false; draft = null; selection = -1;
            caret = anchor = 0;
            codeInput.SetTextWithoutNotify("");
            editor.Present(q);
            desktop?.Present(q);
            if (q.Kind == QuestionKind.Debug)
            {
                for (int i = 2; i > 0; i--)
                {
                    int j = Random.Range(0, i + 1);
                    (causeOrder[i], causeOrder[j]) = (causeOrder[j], causeOrder[i]);
                }
                PaintCauses();
            }
            RequestFocus();
        }
        private void SelectCause(int i)
        {
            if (reviewing || shown == null || shown.Kind != QuestionKind.Debug) return;
            selection = causeOrder[i];
            PaintCauses(); ShowGuide(); RequestFocus();
        }
        private void PaintCauses()
        {
            for (int i = 0; i < causeOrder.Length; i++)
            {
                var button = editor.Choices[i];
                var text = TerminalEditorLayout.LabelOf(button);
                bool selected = selection == causeOrder[i];
                bool correct = reviewing && causeOrder[i] == 0;
                text.text = (char)('A' + i) + "    " + shown.Causes[causeOrder[i]];
                button.image.color = correct || (selected && !reviewing) ? TerminalEditorLayout.Mint :
                    selected ? TerminalEditorLayout.Error : TerminalEditorLayout.Slate;
                text.color = selected || correct ? TerminalEditorLayout.Ink : TerminalEditorLayout.White;
                button.image.raycastTarget = !reviewing;
            }
        }
        private void ClearAnswer()
        {
            if (!combat.AcceptingAnswers) return;
            codeInput.SetTextWithoutNotify(""); selection = -1;
            caret = anchor = 0;
            if (shown.Kind == QuestionKind.Debug) PaintCauses();
            ShowGuide(); RequestFocus();
        }
        private void ToggleHint()
        {
            if (reviewing) { editor.ToggleSolution(); return; }
            if (!combat.AcceptingAnswers) return;
            hintVisible = !hintVisible;
            if (hintVisible)
            {
                desktop?.Chat.Hint();
                string example = string.IsNullOrWhiteSpace(shown.BoardExample) ? shown.CompilerHint : shown.BoardExample;
                editor.ShowBoard(example);
                if (board != null) board.Write(example, combat.Professor.VisualController, effects);
            }
            else ClearBoard();
            ShowGuide(); RequestFocus();
        }
        private void ClearBoard()
        {
            hintVisible = false;
            if (board != null) board.Erase();
            editor?.ShowBoard(null);
        }
        private void ShowGuide()
        {
            TerminalEditorLayout.LabelOf(editor.Hint).text = hintVisible ? "Gizle" : "İpucu";
            editor.Feedback.color = hintVisible ? TerminalEditorLayout.Mint : TerminalEditorLayout.Soft;
            editor.Feedback.text = hintVisible ? shown.CompilerHint : "Hazır. Takılırsan ipucu alabilirsin.";
        }
        public void SubmitCode()
        {
            if (!IsSolving || codeInput == null || combat == null || shown == null || combat.IsShowingAttack || reveal < 1) return;
            if (reviewing) { combat.ContinueAfterAnswer(); return; }
            if (!combat.AcceptingAnswers) return;
            if (shown.Kind == QuestionKind.Debug && selection < 0)
            {
                editor.Feedback.color = TerminalEditorLayout.Error;
                editor.Feedback.text = "Önce hatanın nedenini seç.";
                return;
            }
            if (string.IsNullOrWhiteSpace(codeInput.text))
            {
                editor.Feedback.color = TerminalEditorLayout.Error;
                editor.Feedback.text = "Yanıt alanı boş. Göndermeden önce yanıtını yaz.";
                RequestFocus(); return;
            }
            // Review replaces the input with the example before SubmitCode returns.
            string submitted = codeInput.text;
            if (combat.SubmitCode(submitted, selection, true) && !combat.LastAnswerCorrect)
                desktop?.RecordMistake(shown, submitted, selection);
        }
        private void Resolved(bool correct, int damage, string message)
        {
            desktop?.Chat.Answer(correct, combat.ComboMultiplier);
            ClearBoard();
            CancelFocus();
            reviewing = true; draft = null;
            codeInput.DeactivateInputField();
            if (combat.IsShowingAttack)
            {
                visibility.interactable = visibility.blocksRaycasts = false;
            }
            editor.Review(correct, damage, message, shown);
            if (shown.Kind == QuestionKind.Debug) PaintCauses();
        }
        private void CancelFocus()
        {
            if (focus == null) return;
            StopCoroutine(focus); focus = null;
        }
        private void RequestFocus()
        {
            if (!IsSolving || reviewing || !Application.isPlaying || !isActiveAndEnabled) return;
            CancelFocus(); focus = StartCoroutine(FocusNextFrame());
        }
        private IEnumerator FocusNextFrame()
        {
            yield return null;
            if (IsSolving && !reviewing && codeInput != null && !codeInput.isFocused)
            {
                codeInput.Select(); codeInput.ActivateInputField();
                // Unity selects the whole field on activation in LateUpdate.
                yield return null;
                if (IsSolving && !reviewing && codeInput.isFocused)
                {
                    codeInput.selectionAnchorPosition = Mathf.Min(anchor, codeInput.text.Length);
                    codeInput.selectionFocusPosition = Mathf.Min(caret, codeInput.text.Length);
                    codeInput.ForceLabelUpdate();
                }
            }
            focus = null;
        }
        private void Transition(string message) => Hide();
        private void StageChanged(CourseLevel stage) => Show();
        private void Ended(bool won) => Hide();
    }
}
