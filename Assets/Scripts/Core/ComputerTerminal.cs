using UnityEngine;

namespace OopLab
{
    public sealed class ComputerTerminal : MonoBehaviour, IInteractable
    {
        [SerializeField] private CodingCombatController combat;
        [SerializeField] private QuizPanelUI quiz;
        [SerializeField] private StudentPlayer owner;
        [SerializeField] private Transform muzzle;
        public string InteractionPrompt => "BİLGİSAYARI AÇ  [E]";
        public Transform Muzzle => muzzle != null ? muzzle : transform;
        public void Interact(StudentPlayer student)
        {
            if (student != owner || !student.IsAlive || combat.IsFinished || quiz.InMenu) return;
            combat.Begin();
            quiz.Show();
        }
    }
}
