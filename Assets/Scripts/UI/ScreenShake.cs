using UnityEngine;

namespace OopLab
{
    /// <summary>Owns the lab camera so framing and hit shake never override each other.</summary>
    public sealed class ScreenShake : MonoBehaviour
    {
        private Camera view;
        private Vector3 anchor;
        private float size, remaining, strength;
        private Transform shooter, receiver;
        private float shotAge, hitAge;
        private bool inFlight;
        private Transform speaker;
        private float focus;
        public void FocusSpeaker(Transform target) => speaker = target;
        private void Awake()
        {
            view = GetComponent<Camera>();
            anchor = transform.position;
            if (view != null) size = view.orthographicSize;
        }

        public void FollowThrow(Transform from, Transform to)
        {
            shooter = from; receiver = to;
            shotAge = hitAge = 0;
            inFlight = true;
        }

        public void Shake(float magnitude = .12f)
        {
            remaining = .19f; strength = magnitude;
            inFlight = false; hitAge = 0;
        }

        private void LateUpdate()
        {
            if (view == null) return;
            float aspect = Mathf.Max(.1f, view.aspect);
            Vector3 home = anchor + Vector3.up * .88f;
            float wide = Mathf.Max(15.55f, 13.75f / aspect);
            Vector3 at = home;
            float zoom = wide;
            if (shooter != null && receiver != null)
            {
                shotAge += Time.deltaTime;
                if (!inFlight) hitAge += Time.deltaTime;
                // First frame both actors. Ease in on the receiver for the actual reaction.
                Vector3 a = shooter.position + Vector3.up * .65f;
                Vector3 b = receiver.position + Vector3.up * .65f;
                Vector3 delta = b - a;
                float span = Mathf.Max(4.8f, (Mathf.Abs(delta.x) * .5f + 2.65f) / aspect,
                    (Mathf.Abs(delta.y) * .5f + 3.35f) * 1.1f);
                float close = Mathf.SmoothStep(0, 1, hitAge / .29f);
                Vector3 center = Vector3.Lerp((a + b) * .5f, b, close);
                center.y += Mathf.Lerp(.75f, .35f, close);
                center.z = anchor.z;
                float blend = Mathf.SmoothStep(0, 1, shotAge / .24f) *
                    (1f - Mathf.SmoothStep(0, 1, (hitAge - .68f) / .35f));
                at = Vector3.Lerp(home, center, blend);
                zoom = Mathf.Lerp(wide, Mathf.Lerp(span, Mathf.Max(3.7f, 3.7f / aspect), close), blend);
                if (hitAge >= 1.04f || shotAge > 6.5f) shooter = receiver = null;
            }
            focus = Mathf.MoveTowards(focus, speaker != null ? 1 : 0, Time.deltaTime / .85f);
            if (focus > 0)
            {
                float weight = Mathf.SmoothStep(0, 1, focus);
                if (speaker != null) framing = new Vector3(speaker.position.x, speaker.position.y - .62f, anchor.z);
                at = Vector3.Lerp(at, framing, weight);
                zoom = Mathf.Lerp(zoom, Mathf.Max(2.85f, 2.85f / aspect), weight);
            }
            remaining = Mathf.Max(0, remaining - Time.deltaTime);
            Vector2 offset = remaining > 0 ? Random.insideUnitCircle * (strength * remaining / .19f) : Vector2.zero;
            transform.position = at + (Vector3)offset;
            view.orthographicSize = zoom;
        }
        private Vector3 framing;
        private void OnDisable()
        {
            transform.position = anchor;
            if (view != null) view.orthographicSize = size;
            shooter = receiver = null;
            speaker = null; focus = 0;
        }
    }
}
