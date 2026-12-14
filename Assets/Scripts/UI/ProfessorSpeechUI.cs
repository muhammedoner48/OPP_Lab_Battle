using UnityEngine;
using UnityEngine.UI;

namespace OopLab
{
    /// <summary>Positions a Turkish classroom speech bubble over the moving professor.</summary>
    public sealed class ProfessorSpeechUI : MonoBehaviour
    {
        [SerializeField] private CodingCombatController combat;
        [SerializeField] private Camera worldCamera;
        [SerializeField] private RectTransform bubble;
        [SerializeField] private Text speech;
        private void OnEnable()
        {
            if (combat == null) return;
            combat.QuestionChanged += Question; combat.AnswerResolved += Answer; combat.GameEnded += Ended;
            combat.TransitionStarted += Transition;
        }
        private void OnDisable()
        {
            if (combat == null) return;
            combat.QuestionChanged -= Question; combat.AnswerResolved -= Answer; combat.GameEnded -= Ended;
            combat.TransitionStarted -= Transition;
        }
        private void LateUpdate()
        {
            if (bubble == null || worldCamera == null || combat == null || combat.Professor == null) return;
            Vector3 screen = worldCamera.WorldToScreenPoint(combat.Professor.transform.position + Vector3.up * 1.6f);
            screen.x = Mathf.Clamp(screen.x, 240, Mathf.Max(240, Screen.width - 240));
            screen.y = Mathf.Clamp(screen.y, 80, Mathf.Max(80, Screen.height - 160));
            bubble.position = screen;
        }
        private void Question(CodingQuestionSO q) { SetText(combat.ProfessorPrompt); }
        private void Answer(bool correct, int damage, string message)
        { SetText(combat.SpeakerName + (correct ? ": Güzel, devam edelim!" : ": Arkadaşlar, sözdizimine dikkat edelim.")); }
        private void Transition(string message) { SetText("Alper Hoca: Tebrikler, dersi geçtiniz!"); }
        private void Ended(bool won) { SetText(won ? "Tebrikler, ders tamamlandı!" : "Bir sonraki derste yeniden deneyelim."); }
        private void SetText(string text) { if (speech != null) speech.text = text; }
    }
}
