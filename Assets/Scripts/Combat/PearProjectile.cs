using UnityEngine;

namespace OopLab
{
    /// <summary>A target-filtered physics projectile. Swept contact and trigger callbacks share one hit guard.</summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(SpriteRenderer))]
    public sealed class PearProjectile : MonoBehaviour
    {
        [SerializeField, Min(1)] private float speed = 18f;
        [SerializeField, Min(1)] private float lifetime = 6f;
        private LabCharacter target;
        private Collider2D targetCollider;
        private Rigidbody2D body;
        private int damage;
        private bool consumed;
        public void Initialize(LabCharacter destination, int amount)
        { target = destination; damage = Mathf.Max(0, amount); targetCollider = target != null ? target.GetComponent<Collider2D>() : null; }
        private void Awake() { body = GetComponent<Rigidbody2D>(); }
        private void FixedUpdate()
        {
            lifetime -= Time.fixedDeltaTime;
            if (consumed) return;
            if (target == null || !target.IsAlive || lifetime <= 0) { Destroy(gameObject); return; }
            Vector2 aim = targetCollider != null ? (Vector2)targetCollider.bounds.center : (Vector2)target.transform.position;
            Vector2 from = body.position;
            Vector2 next = Vector2.MoveTowards(from, aim, speed * Time.fixedDeltaTime);
            Vector2 closest = targetCollider != null ? targetCollider.ClosestPoint(next) : aim;
            if (Vector2.Distance(next, closest) <= 0.16f || Vector2.Distance(from, aim) <= speed * Time.fixedDeltaTime)
            { Hit(); return; }
            body.MovePosition(next); transform.Rotate(0, 0, 240 * Time.fixedDeltaTime);
        }
        private void OnTriggerEnter2D(Collider2D other)
        { if (!consumed && other.GetComponentInParent<LabCharacter>() == target) Hit(); }
        private void Hit()
        {
            if (consumed || target == null || !target.IsAlive) return;
            consumed = true;
            // Remove the separate pear at impact; the reaction atlas supplies the head-hit and rebound art.
            GetComponent<SpriteRenderer>().enabled = false; GetComponent<Collider2D>().enabled = false; body.simulated = false;
            target.TakeDamage(damage); Destroy(gameObject);
        }
    }
}
