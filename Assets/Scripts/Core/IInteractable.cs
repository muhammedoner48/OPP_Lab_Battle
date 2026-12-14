namespace OopLab
{
    /// <summary>An object that can be used by the seated student.</summary>
    public interface IInteractable
    {
        string InteractionPrompt { get; }
        void Interact(StudentPlayer student);
    }
}
