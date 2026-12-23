using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace OopLab
{
    /// <summary>Terminal open/close shortcuts. QuizPanelUI exclusively owns Enter submission.</summary>
    [DefaultExecutionOrder(-100)]
    public sealed class LabInput : MonoBehaviour
    {
        [SerializeField] private StudentPlayer student;
        [SerializeField] private QuizPanelUI quiz;
        private void Update()
        {
            if (student == null || quiz == null) return;
#if ENABLE_INPUT_SYSTEM
            var keyboard = Keyboard.current;
            if (keyboard == null) return;
            bool open = keyboard.eKey.wasPressedThisFrame;
            bool close = keyboard.escapeKey.wasPressedThisFrame;
            bool toggleDisplay = keyboard.f11Key.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
            bool open = Input.GetKeyDown(KeyCode.E);
            bool close = Input.GetKeyDown(KeyCode.Escape);
            bool toggleDisplay = Input.GetKeyDown(KeyCode.F11);
#else
            bool open = false, close = false, toggleDisplay = false;
#endif
            if (toggleDisplay) quiz.GetComponent<ProfessorSpeechUI>()?.ToggleDisplay();
            if (close && quiz.InMenu) { quiz.GetComponent<ProfessorSpeechUI>()?.BackToMenu(); return; }
            if (close) { quiz.Hide(); return; }
            if (quiz.IsOpen) return;
            if (open) student.UseTerminal();
        }
    }
}
