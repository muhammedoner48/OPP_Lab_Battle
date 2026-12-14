using UnityEngine;

namespace OopLab
{
    public sealed class SpriteHitFlash : MonoBehaviour
    {
        [SerializeField] private LabCharacter character;
        [SerializeField] private SpriteRenderer body;
        private Color original;
        private float remaining;
        private void Awake() { original = body.color; }
        private void OnEnable() { character.Damaged += Flash; }
        private void OnDisable() { character.Damaged -= Flash; if (body != null) body.color = original; }
        private void Flash(int amount) { remaining = 0.22f; body.color = new Color(1f, 0.3f, 0.3f); }
        private void Update()
        {
            if (remaining <= 0) return;
            remaining -= Time.deltaTime;
            if (remaining <= 0) body.color = original;
        }
    }
}
