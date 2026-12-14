namespace OopLab
{
    public interface IProfessorState
    {
        void Enter();
        void Tick(float deltaTime);
        void Exit();
    }
}
