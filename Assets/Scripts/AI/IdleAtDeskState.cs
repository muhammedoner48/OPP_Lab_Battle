namespace OopLab
{
    public sealed class IdleAtDeskState : IProfessorState
    {
        private readonly ProfessorBoss boss;
        private float elapsed;
        public IdleAtDeskState(ProfessorBoss boss) { this.boss = boss; }
        public void Enter() { elapsed = 0; }
        public void Tick(float dt)
        {
            elapsed += dt;
            if (elapsed >= 1.5f) boss.ChangeState(new PatrolAislesState(boss));
        }
        public void Exit() { }
    }
}
