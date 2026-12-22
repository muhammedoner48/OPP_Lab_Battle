using UnityEngine;

namespace OopLab
{
    /// <summary>One kinematic pear per shot. Visual growth does not extend the contact radius.</summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(SpriteRenderer))]
    public sealed class PearProjectile : MonoBehaviour
    {
        [SerializeField, Min(1)] private float speed = 18f;
        [SerializeField, Min(1)] private float lifetime = 6f;
        private LabCharacter target;
        private Collider2D targetCollider;
        private Rigidbody2D body;
        private Vector2 origin;
        private int damage;
        private bool consumed;
        private float elapsed, duration, arc;
        private readonly Transform[] trail = new Transform[8];
        private readonly Vector3[] history = new Vector3[8];
        public float Multiplier { get; private set; }

        public static Color Tint(CodeEffect effect, float multiplier)
        {
            if (effect == CodeEffect.IcePear) return new Color32(115, 226, 255, 255);
            if (effect == CodeEffect.FirePear) return new Color32(255, 133, 68, 255);
            return multiplier >= 2f ? new Color(1, .82f, .27f) : TerminalEditorLayout.Mint;
        }

        public void Initialize(LabCharacter destination, int amount, float multiplier = 1f, CodeEffect effect = CodeEffect.Normal,
            bool empowered = false)
        {
            target = destination;
            damage = Mathf.Max(0, amount);
            targetCollider = target != null ? target.GetComponent<Collider2D>() : null;
            Multiplier = multiplier;
            origin = body.position;
            float distance = Vector2.Distance(origin, Aim);
            duration = Mathf.Max(.72f, distance / speed);
            arc = Mathf.Clamp(distance * .18f, 1.15f, 2.35f);

            var circle = GetComponent<CircleCollider2D>();
            float visualScale = 1.15f * multiplier;
            circle.radius *= transform.localScale.x / visualScale;
            transform.localScale = Vector3.one * visualScale;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            var alternate = empowered ? DuskAura.Pear : effect == CodeEffect.IcePear ? LabArt.IcePear :
                effect == CodeEffect.FirePear ? LabArt.FirePear : null;
            if (alternate != null) GetComponent<SpriteRenderer>().sprite = alternate;
            Color tint = empowered ? DuskAura.Violet : target is StudentPlayer ? TerminalEditorLayout.Error : Tint(effect, multiplier);
            for (int i = 0; i < trail.Length; i++)
            {
                float fraction = 1f - i / (float)trail.Length;
                var spark = LabArt.Layer(transform, "Pear trail", LabArt.Pixel, 29, Vector3.zero);
                var color = alternate == null ? tint : Color.Lerp(tint,
                    empowered ? new Color32(255, 145, 223, 255) : effect == CodeEffect.IcePear ? Color.white : Color.yellow, fraction * .8f);
                spark.color = new Color(color.r, color.g, color.b, fraction * .85f);
                spark.transform.localScale = Vector3.one * (.045f + fraction * (alternate == null ? .13f : .24f));
                trail[i] = spark.transform;
                history[i] = origin;
            }
        }
        private Vector2 Aim => targetCollider != null ? (Vector2)targetCollider.bounds.center :
            target != null ? (Vector2)target.transform.position : origin;
        private void Awake() => body = GetComponent<Rigidbody2D>();
        private void FixedUpdate()
        {
            if (consumed) return;
            elapsed += Time.fixedDeltaTime;
            if (target == null || !target.IsAlive || elapsed >= lifetime) { Destroy(gameObject); return; }
            float t = Mathf.Clamp01(elapsed / duration);
            Vector2 next = Vector2.Lerp(origin, Aim, t) + Vector2.up * (4 * arc * t * (1 - t));
            for (int i = history.Length - 1; i > 0; i--) history[i] = history[i - 1];
            history[0] = body.position;
            if (t >= 1 || (targetCollider != null && targetCollider.OverlapPoint(next))) { Hit(); return; }
            body.MovePosition(next);
            body.MoveRotation(body.rotation + 255 * Time.fixedDeltaTime);
        }
        private void LateUpdate()
        {
            if (consumed || target == null) return;
            for (int i = 0; i < trail.Length; i++)
                trail[i].SetPositionAndRotation(history[i], Quaternion.identity);
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!consumed && other.GetComponentInParent<LabCharacter>() == target) Hit();
        }
        private void Hit()
        {
            if (consumed || target == null || !target.IsAlive) return;
            consumed = true;
            // The teacher's own atlas supplies the rebound after contact.
            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<Collider2D>().enabled = false;
            body.simulated = false;
            target.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
