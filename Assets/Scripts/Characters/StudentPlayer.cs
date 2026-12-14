using UnityEngine;

namespace OopLab
{
    /// <summary>The player remains seated and interacts with the assigned terminal.</summary>
    public sealed class StudentPlayer : LabCharacter
    {
        [SerializeField] private ComputerTerminal terminal;
        public ComputerTerminal Terminal => terminal;
        public void UseTerminal() { if (IsAlive && terminal != null) terminal.Interact(this); }
    }
}
