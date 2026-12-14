namespace OopLab
{
    public sealed class PatrolAislesState : IProfessorState
    {
        private readonly ProfessorBoss boss;
        public PatrolAislesState(ProfessorBoss boss) { this.boss = boss; }
        public void Enter() { }
        public void Tick(float dt)
        {
            if (boss.CanInspect) { boss.ChangeState(new InspectStudentState(boss)); return; }
            if (boss.MoveToWaypoint(dt) && boss.WaypointCount > 0)
                boss.WaypointIndex = (boss.WaypointIndex + 1) % boss.WaypointCount;
        }
        public void Exit() { }
    }
}
