using System.Collections;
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
        private Transform marker, shadow;
        private DuskAura aura;
        private bool revealing;
        private void Start()
        {
            if (LabArt.Player == null) return;
            var student = combat.Student.GetComponent<SpriteRenderer>();
            student.sprite = LabArt.Player;
            student.transform.localScale = Vector3.one * 1.12f;
            var circle = student.GetComponent<CircleCollider2D>();
            if (circle != null) circle.radius /= 1.12f;
            marker = LabArt.Layer(student.transform, "Player marker", LabArt.Marker, 10, Vector3.zero).transform;
            marker.localRotation = Quaternion.Euler(0, 0, 90);
            shadow = LabArt.Layer(transform, "Contact shadow", LabArt.Shadow, 5, Vector3.zero).transform;
            shadow.localScale = Vector3.one * .64f;
        }
        private void LateUpdate()
        {
            bool reveal = combat.IsTransitioning && !combat.IsGivingFarewell;
            if (reveal != revealing)
            {
                revealing = reveal;
                if (screenShake != null) screenShake.FocusSpeaker(reveal ? combat.Professor.transform : null);
            }
            if (reveal || combat.Stage == CourseLevel.OOP2)
            {
                aura ??= new DuskAura(transform);
                aura.Step(combat.Professor.transform.position, combat.DifficultyLevel, reveal);
            }
            if (marker == null) return;
            marker.gameObject.SetActive(!combat.IsShowingAttack && !combat.IsFinished && !combat.IsTransitioning);
            marker.localPosition = new Vector3(-1.1f + .075f * Mathf.Sin(Time.time * 3.7f), 0, 0);
            shadow.position = combat.Professor.transform.position;
        }
        private void OnEnable()
        {
            combat.AnswerResolved += Answer;
            combat.ShotLaunched += FollowStudent;
            combat.Student.Damaged += StudentHit; combat.Professor.Damaged += ProfessorHit;
        }
        private void OnDisable()
        {
            combat.AnswerResolved -= Answer;
            combat.ShotLaunched -= FollowStudent;
            combat.Student.Damaged -= StudentHit; combat.Professor.Damaged -= ProfessorHit;
        }
        private void Answer(bool correct, int damage, string message)
        {
            if (combat.Professor.VisualController == null) { SpawnLegacyBlast(correct); return; }
            if (!correct && screenShake != null)
                screenShake.FollowThrow(combat.Professor.transform, combat.Student.transform);
        }
        private void FollowStudent()
        {
            if (screenShake != null) screenShake.FollowThrow(combat.Student.transform, combat.Professor.transform);
            if (terminal != null && terminal.Muzzle != null &&
                (combat.ActiveEffect == CodeEffect.IcePear || combat.ActiveEffect == CodeEffect.FirePear))
                StartCoroutine(Burst(terminal.Muzzle.position, PearProjectile.Tint(combat.ActiveEffect, combat.AttackMultiplier), 1));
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
        { Hit(combat.Student.transform.position, damage, TerminalEditorLayout.Error); }
        private void ProfessorHit(int damage)
        { Hit(combat.Professor.transform.position + Vector3.up * .52f, damage, PearProjectile.Tint(combat.ActiveEffect, combat.AttackMultiplier)); }
        private void Hit(Vector3 at, int damage, Color color)
        {
            if (screenShake != null) screenShake.Shake(.055f + .025f * combat.AttackMultiplier);
            Float(at + Vector3.up * .4f, "-" + damage, color);
            StartCoroutine(Burst(at, color, combat.AttackMultiplier));
        }
        private IEnumerator Burst(Vector3 at, Color color, float power)
        {
            var root = new GameObject("Pear impact").transform;
            root.SetParent(transform, false);
            root.position = at;
            var rays = new SpriteRenderer[12];
            for (int i = 0; i < rays.Length; i++)
            {
                rays[i] = LabArt.Layer(root, "Spark", LabArt.Pixel, 38, Vector3.zero);
                rays[i].transform.localRotation = Quaternion.Euler(0, 0, i * 30 + 12);
            }
            for (float age = 0; age < .44f; age += Time.deltaTime)
            {
                float t = age / .44f;
                for (int i = 0; i < rays.Length; i++)
                {
                    var r = rays[i];
                    r.color = i % 3 == 0 ? Color.white : i % 2 == 0 ? color : new Color(1, .83f, .3f);
                    r.transform.localScale = new Vector3(i % 2 == 0 ? .34f : .14f, .08f, 1) * (1f - t);
                    r.transform.localPosition = r.transform.right * (.35f + (2 - t) * t * (.7f + power * .18f)) +
                        Vector3.down * (t * t * .5f);
                }
                yield return null;
            }
            Destroy(root.gameObject);
        }
        private void Float(Vector3 position, string text, Color color)
        {
            var go = new GameObject("Damage Text"); go.transform.position = position + Vector3.up * 0.6f;
            go.AddComponent<FloatingDamageText>().Initialize(text, color, font);
        }
    }
}
