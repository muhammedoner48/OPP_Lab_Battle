using UnityEngine;

namespace OopLab
{
    /// <summary>Presentation-only observer for projectiles, damage text and camera shake.</summary>
    public sealed class CombatFeedback : MonoBehaviour
    {
        [SerializeField] private CodingCombatController combat;
        [SerializeField] private ComputerTerminal terminal;
        [SerializeField] private ScreenShake screenShake;
        [SerializeField] private Sprite blastSprite;
        [SerializeField] private Font font;
        private void OnEnable()
        {
            combat.AnswerResolved += Answer;
            combat.Student.Damaged += StudentHit; combat.Professor.Damaged += ProfessorHit;
        }
        private void OnDisable()
        {
            combat.AnswerResolved -= Answer;
            combat.Student.Damaged -= StudentHit; combat.Professor.Damaged -= ProfessorHit;
        }
        private void Answer(bool correct, int damage, string message)
        {
            if (combat.Professor.VisualController == null) SpawnLegacyBlast(correct);
            Float((correct ? combat.Professor : (LabCharacter)combat.Student).transform.position + Vector3.up,
                correct ? (combat.LastHitCritical ? "KRİTİK DERLEME!" : "DOĞRU KOD!") : "SÖZDİZİMİ HATASI!", correct ? Color.cyan : Color.red);
        }
        private void SpawnLegacyBlast(bool correct)
        {
            var blast = new GameObject(correct ? "Code Blast" : "Red Pen");
            blast.transform.position = correct ? terminal.Muzzle.position : combat.Professor.transform.position;
            blast.transform.localScale = correct ? new Vector3(0.4f, 0.4f, 1) : new Vector3(0.12f, 0.8f, 1);
            var sprite = blast.AddComponent<SpriteRenderer>(); sprite.sprite = blastSprite;
            sprite.color = correct ? Color.cyan : new Color(1f, 0.18f, 0.12f); sprite.sortingOrder = 100;
            blast.AddComponent<CodeProjectile>().Initialize(correct ? combat.Professor.transform : combat.Student.transform);
        }
        private void StudentHit(int damage)
        { screenShake.Shake(); Float(combat.Student.transform.position, "-" + damage + " CAN", new Color(1, 0.4f, 0.3f)); }
        private void ProfessorHit(int damage)
        { screenShake.Shake(0.09f); Float(combat.Professor.transform.position, "-" + damage + " CAN", Color.cyan); }
        private void Float(Vector3 position, string text, Color color)
        {
            var go = new GameObject("Damage Text"); go.transform.position = position + Vector3.up * 0.6f;
            go.AddComponent<FloatingDamageText>().Initialize(text, color, font);
        }
    }
}
