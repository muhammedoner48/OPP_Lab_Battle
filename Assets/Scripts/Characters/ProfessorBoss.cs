using UnityEngine;

namespace OopLab
{
    /// <summary>State machine host; route geometry is supplied by the level builder.</summary>
    public sealed class ProfessorBoss : LabCharacter
    {
        [SerializeField] private StudentPlayer student;
        [SerializeField] private Transform[] patrolWaypoints;
        [SerializeField, Min(0.1f)] private float moveSpeed = 2.3f;
        [SerializeField, Min(0.1f)] private float detectionRadius = 4.5f;
        private IProfessorState state;
        private bool active;
        private float inspectionCooldown;
        private HocaVolta visualController;
        public HocaVolta VisualController => visualController != null ? visualController : GetComponent<HocaVolta>();
        protected override void Awake() { base.Awake(); visualController = GetComponent<HocaVolta>(); }
        public StudentPlayer Student => student;
        public float DetectionRadius => detectionRadius;
        public int WaypointIndex { get; set; }
        public bool StudentNearby => student != null && student.IsAlive &&
            Vector2.Distance(transform.position, student.transform.position) <= detectionRadius;
        public bool CanInspect => inspectionCooldown <= 0f && StudentNearby;
        public int WaypointCount => patrolWaypoints == null ? 0 : patrolWaypoints.Length;
        public bool IsUnderPressure => active && IsAlive && StudentNearby && !(state is StunnedByCodeState);

        public bool Empowered { get; private set; }
        public void StartCourse(int health, bool empowered = false)
        {
            Empowered = empowered;
            StopPatrol(); WaypointIndex = 0; inspectionCooldown = 0;
            if (VisualController != null) { ResetHealth(health); BeginPatrol(); return; }
            if (WaypointCount > 0 && patrolWaypoints[0] != null) transform.position = patrolWaypoints[0].position;
            ResetHealth(health); BeginPatrol();
        }

        public void BeginPatrol()
        {
            if (active || !IsAlive) return;
            active = true;
            if (VisualController != null) { VisualController.SetPatrolEnabled(true); return; }
            ChangeState(new IdleAtDeskState(this));
        }
        public void StopPatrol()
        { active = false; state?.Exit(); state = null; if (VisualController != null) VisualController.SetPatrolEnabled(false); }
        private void Update()
        {
            if (!active || !IsAlive || VisualController != null) return;
            inspectionCooldown -= Time.deltaTime;
            state?.Tick(Time.deltaTime);
        }
        public void ChangeState(IProfessorState next)
        {
            state?.Exit(); state = next; state?.Enter();
        }
        public bool MoveToWaypoint(float dt)
        {
            int count = WaypointCount;
            if (count == 0) { WaypointIndex = 0; return true; }
            WaypointIndex %= count;
            if (WaypointIndex < 0) WaypointIndex += count;
            Transform target = patrolWaypoints[WaypointIndex];
            if (target == null) return true;
            transform.position = Vector3.MoveTowards(transform.position, target.position, moveSpeed * dt);
            return Vector2.Distance(transform.position, target.position) < 0.025f;
        }
        public void FinishInspection() { inspectionCooldown = 8f; }
        public void AttackStudent(int damage)
        {
            if (VisualController != null) { VisualController.RequestAttack(student, damage); return; }
            if (student != null) student.TakeDamage(damage);
        }
        public void ReceiveCodeDamage(Vector3 origin, int damage, float multiplier, CodeEffect effect = CodeEffect.Normal)
        {
            if (VisualController != null && VisualController.ReceiveCodeAttack(origin, damage, multiplier, effect)) return;
            TakeDamage(damage);
        }
        public override void TakeDamage(int amount)
        {
            base.TakeDamage(amount);
            if (VisualController == null && active && IsAlive && amount > 0) ChangeState(new StunnedByCodeState(this));
        }
        protected override void Die()
        {
            // A defeated teacher cannot move, but can finish the final reaction clip.
            if (VisualController == null) StopPatrol();
            else active = false;
            base.Die();
        }
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(transform.position, detectionRadius);
            if (patrolWaypoints == null) return;
            for (int i = 1; i < patrolWaypoints.Length; i++)
                if (patrolWaypoints[i - 1] != null && patrolWaypoints[i] != null)
                    Gizmos.DrawLine(patrolWaypoints[i - 1].position, patrolWaypoints[i].position);
        }
    }
}
