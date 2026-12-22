using System.Collections.Generic;
using OopLab;
using UnityEngine;

/// <summary>The sole movement owner for the pixel teacher; animation events own release/impact timing.</summary>
[DisallowMultipleComponent, RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
public sealed class HocaVolta : MonoBehaviour
{
    [SerializeField] private Transform solUst;
    [SerializeField] private Transform sagAlt;
    [SerializeField] private Vector2 solUstKonum = new Vector2(-5.5f, 8.7f);
    [SerializeField] private Vector2 sagAltKonum = new Vector2(5.5f, -11.65f);
    [SerializeField, Min(0.01f)] private float hiz = 2f;
    [SerializeField] private PearProjectile armutPrefab;
    [SerializeField] private Transform el;
    private Animator animator;
    private SpriteRenderer sprite;
    private ProfessorBoss boss;
    private Vector3[] koseler;
    private int hedef = 1;
    private bool patrolEnabled = true;
    private bool attacking;
    private bool hurting;
    private bool released;
    private bool impacted;
    private bool boardRequested;
    private Vector3 boardTarget;
    public bool AtBoard { get; private set; }
    private StudentPlayer victim;
    private int attackDamage;
    private readonly Queue<(StudentPlayer target, int damage)> pending = new Queue<(StudentPlayer, int)>();
    public bool IsBusy => attacking || hurting;
    public int CompletedLaps { get; private set; }
    public int PearsThrown { get; private set; }
    public int HeadImpacts { get; private set; }
    public PearProjectile PearPrefab => armutPrefab;

    private void Awake()
    { animator = GetComponent<Animator>(); sprite = GetComponent<SpriteRenderer>(); boss = GetComponent<ProfessorBoss>(); }
    private void OnEnable() { if (boss != null) boss.Damaged += ReactToDamage; }
    private void OnDisable() { if (boss != null) boss.Damaged -= ReactToDamage; }
    private void Start()
    {
        Vector2 a = solUst != null ? (Vector2)solUst.position : solUstKonum;
        Vector2 c = sagAlt != null ? (Vector2)sagAlt.position : sagAltKonum;
        if (a.x >= c.x || a.y <= c.y || animator.runtimeAnimatorController == null)
        { Debug.LogError("Hoca volta noktaları veya Animator bağlantısı geçersiz.", this); enabled = false; return; }
        float z = transform.position.z;
        koseler = new[] { new Vector3(a.x, a.y, z), new Vector3(c.x, a.y, z), new Vector3(c.x, c.y, z), new Vector3(a.x, c.y, z) };
        // The scene installer places the teacher at the nearby front-left aisle. Do not teleport at runtime.
        PlayWalk();
    }
    private void Update()
    {
        if (koseler == null || !patrolEnabled || (boss != null && !boss.IsAlive) || IsBusy) return;
        if (pending.Count > 0)
        { var next = pending.Dequeue(); RequestAttack(next.target, next.damage); return; }
        if (boardRequested)
        {
            if (AtBoard) return;
            transform.position = Vector3.MoveTowards(transform.position, boardTarget, hiz * 1.65f * Time.deltaTime);
            if (transform.position == boardTarget) NextBoardLeg();
            return;
        }
        transform.position = Vector3.MoveTowards(transform.position, koseler[hedef], hiz * Time.deltaTime);
        if (Vector2.Distance(transform.position, koseler[hedef]) > 0.001f) return;
        if (hedef == 0) CompletedLaps++;
        hedef = (hedef + 1) % koseler.Length; PlayWalk();
    }
    public bool VisitBoard()
    {
        if (koseler == null || !patrolEnabled || IsBusy || !isActiveAndEnabled) return false;
        if (boardRequested) return true;
        boardRequested = true;
        NextBoardLeg();
        return true;
    }

    // Stay on the patrol rectangle. Keep the clockwise destination valid even if
    // an answer interrupts a leg that runs in the opposite direction.
    private void NextBoardLeg()
    {
        var position = transform.position;
        var front = (koseler[0] + koseler[1]) * .5f;
        bool left = position.x <= front.x;
        if (position == front)
        {
            AtBoard = true;
            sprite.flipX = false;
            animator.Play("Volta_Yukari", 0, 0);
            animator.speed = 0;
            return;
        }
        if (Mathf.Approximately(position.y, front.y))
        {
            boardTarget = front;
            hedef = 1;
        }
        else if (Mathf.Approximately(position.y, koseler[2].y) && position != koseler[2] && position != koseler[3])
        {
            boardTarget = koseler[left ? 3 : 2];
            hedef = 3;
        }
        else
        {
            boardTarget = koseler[left ? 0 : 1];
            hedef = left ? 0 : 2;
        }
        PlayWalk();
    }

    public void LeaveBoard()
    {
        if (!boardRequested) return;
        boardRequested = AtBoard = false;
        if (!patrolEnabled || IsBusy) return;
        animator.speed = 1;
        PlayWalk();
    }

    public void SetPatrolEnabled(bool value)
    {
        patrolEnabled = value;
        boardRequested = AtBoard = false;
        if (animator == null) return;
        animator.ResetTrigger("Saldir"); animator.ResetTrigger("Hasar");
        animator.speed = value ? 1f : 0f;
        if (!value) { attacking = hurting = false; pending.Clear(); }
        else if (koseler != null) PlayWalk();
    }
    public bool RequestAttack(StudentPlayer target, int damage)
    {
        if (target == null || !target.IsAlive || armutPrefab == null || damage <= 0 ||
            (boss != null && !boss.IsAlive) || !patrolEnabled) return false;
        if (IsBusy) { pending.Enqueue((target, damage)); return true; }
        LeaveBoard();
        victim = target; attackDamage = damage; attacking = true; hurting = false; released = false;
        sprite.flipX = target.transform.position.x < transform.position.x;
        animator.speed = 1; animator.ResetTrigger("Hasar"); animator.SetTrigger("Saldir");
        return true;
    }
    // Animation event: frame 3 (zero-based frame index 2) of the four-frame throw clip.
    public void ArmutuFirlat()
    {
        if (!attacking || released || victim == null || !victim.IsAlive || armutPrefab == null) return;
        released = true; PearsThrown++;
        Vector3 offset = el != null ? el.localPosition : new Vector3(0.45f, 0.65f, 0);
        offset.x = Mathf.Abs(offset.x) * (sprite.flipX ? -1 : 1);
        var pear = Instantiate(armutPrefab, transform.TransformPoint(offset), Quaternion.identity);
        pear.Initialize(victim, attackDamage, empowered: boss != null && boss.Empowered);
    }
    public bool ReceiveCodeAttack(Vector3 origin, int damage, float multiplier, CodeEffect effect = CodeEffect.Normal)
    {
        if (armutPrefab == null || boss == null || !boss.IsAlive) return false;
        Instantiate(armutPrefab, origin, Quaternion.identity).Initialize(boss, damage, multiplier, effect);
        return true;
    }
    private void ReactToDamage(int amount)
    {
        LeaveBoard();
        // A hit cancels any unreleased throw. No old event may release a cancelled projectile.
        attacking = false; hurting = true; released = true; impacted = false;
        animator.speed = 1; animator.ResetTrigger("Saldir"); animator.SetTrigger("Hasar");
    }
    // Frame 2 contains the head impact; frame 3 already contains the rebound in the supplied atlas.
    public void ArmutKafaCarpmasi()
    { if (hurting && !impacted) { impacted = true; HeadImpacts++; } }
    public void EylemBitti()
    {
        if (!IsBusy) return;
        attacking = hurting = false; victim = null;
        if (patrolEnabled && (boss == null || boss.IsAlive)) PlayWalk();
    }
    private void PlayWalk()
    {
        if (koseler == null || IsBusy) return;
        Vector3 direction = (boardRequested ? boardTarget : koseler[hedef]) - transform.position;
        if (Mathf.Abs(direction.x) > 0.01f) sprite.flipX = direction.x < 0;
        else sprite.flipX = false;
        string clip = Mathf.Abs(direction.x) > 0.01f ? "Volta_Yatay" : direction.y < 0 ? "Volta_Asagi" : "Volta_Yukari";
        animator.Play(clip, 0, 0);
    }
    private void OnDrawGizmosSelected()
    {
        Vector2 a = solUst != null ? (Vector2)solUst.position : solUstKonum;
        Vector2 c = sagAlt != null ? (Vector2)sagAlt.position : sagAltKonum;
        Gizmos.color = Color.cyan;
        Vector3[] p = { a, new Vector2(c.x, a.y), c, new Vector2(a.x, c.y) };
        for (int i = 0; i < p.Length; i++) Gizmos.DrawLine(p[i], p[(i + 1) % p.Length]);
    }
}
