using UnityEngine;

namespace OopLab
{
    /// <summary>Applies a pixel-snapped offset and restores the camera after each shake.</summary>
    public sealed class ScreenShake : MonoBehaviour
    {
        private Vector3 anchor;
        private float remaining;
        private float strength;
        private void Awake() { anchor = transform.localPosition; }
        public void Shake(float magnitude = 0.16f) { remaining = 0.22f; strength = magnitude; }
        private void LateUpdate()
        {
            remaining = Mathf.Max(0, remaining - Time.deltaTime);
            Vector2 offset = remaining > 0 ? Random.insideUnitCircle * strength : Vector2.zero;
            offset.x = Mathf.Round(offset.x * 16f) / 16f;
            offset.y = Mathf.Round(offset.y * 16f) / 16f;
            transform.localPosition = anchor + (Vector3)offset;
        }
        private void OnDisable() { transform.localPosition = anchor; }
    }
}
