namespace OopLab
{
    /// <summary>Inspects from the aisle so the professor never walks through desks.</summary>
    public sealed class InspectStudentState : IProfessorState
    {
        private readonly ProfessorBoss boss;
        private float elapsed;
        public InspectStudentState(ProfessorBoss boss) { this.boss = boss; }
        public void Enter() { elapsed = 0; }
        public void Tick(float dt)
        {
            elapsed += dt;
            if (elapsed >= 2.2f) boss.ChangeState(new PatrolAislesState(boss));
        }
        public void Exit() { boss.FinishInspection(); }
    }
}
