using UnityEngine;

namespace OopLab
{
    /// <summary>Cosmetic homing blast; combat applies damage atomically when an answer is resolved.</summary>
    public sealed class CodeProjectile : MonoBehaviour
    {
        private Transform target;
        private float lifetime = 2f;
        public void Initialize(Transform destination) { target = destination; }
        private void Update()
        {
            lifetime -= Time.deltaTime;
            if (target == null || lifetime <= 0) { Destroy(gameObject); return; }
            transform.position = Vector3.MoveTowards(transform.position, target.position, 24f * Time.deltaTime);
            transform.Rotate(0, 0, 400f * Time.deltaTime);
            if (Vector2.Distance(transform.position, target.position) < 0.2f) Destroy(gameObject);
        }
    }
}
