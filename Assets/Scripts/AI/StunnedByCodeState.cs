namespace OopLab
{
    public sealed class StunnedByCodeState : IProfessorState
    {
        private readonly ProfessorBoss boss;
        private float elapsed;
        public StunnedByCodeState(ProfessorBoss boss) { this.boss = boss; }
        public void Enter() { elapsed = 0; }
        public void Tick(float dt)
        {
            elapsed += dt;
            if (elapsed >= 0.65f) boss.ChangeState(new PatrolAislesState(boss));
        }
        public void Exit() { }
    }
}
