using System.Collections.Generic;
using UnityEngine;

namespace OopLab
{
    /// <summary>Reusable procedural layout. The Editor tool saves its generated hierarchy into the scene.</summary>
    public sealed class LabRoomLayout : MonoBehaviour
    {
        [SerializeField] private Sprite square;
        [SerializeField] private Sprite studentSprite;
        public readonly List<Transform> Seats = new List<Transform>();
        public readonly List<Transform> Route = new List<Transform>();
        public const int PlayerSeatIndex = 4;

        private CodingCombatController combat;
        private SpriteRenderer campus, incoming;
        private CourseLevel period;

        private void Awake()
        {
            combat = FindAnyObjectByType<CodingCombatController>();
            period = combat != null ? combat.Stage : CourseLevel.OOP1;
            var sprite = LabArt.Campus(period);
            if (sprite == null) return;
            LabArt.Dress(transform);
            if (combat != null) gameObject.AddComponent<Classmates>().Initialize(combat);
            campus = LabArt.Layer(transform, "Campus", sprite, -21, Vector3.zero);
        }

        private void OnEnable()
        {
            if (combat == null || campus == null) return;
            combat.TransitionStarted += OnTransition;
            combat.StageChanged += ChangePeriod;
            if (combat.IsTransitioning) OnTransition(null);
            else ChangePeriod(combat.Stage);
        }

        // Begin the sunset under the transition banner, before the next terminal opens.
        private void OnTransition(string message)
        {
            if (combat.Stage == CourseLevel.OOP1) ChangePeriod(CourseLevel.OOP2);
        }

        private void ChangePeriod(CourseLevel next)
        {
            if (period == next) return;
            var sprite = LabArt.Campus(next);
            if (sprite == null) return;
            period = next;
            if (incoming != null) FinishFade();
            incoming = LabArt.Layer(transform, "Campus fade", sprite, -20, Vector3.zero);
            incoming.color = new Color(1, 1, 1, 0);
        }

        private void Update()
        {
            if (incoming == null) return;
            float alpha = Mathf.MoveTowards(incoming.color.a, 1f, Time.deltaTime / 2.4f);
            incoming.color = new Color(1, 1, 1, alpha);
            if (alpha >= 1f) FinishFade();
        }

        private void FinishFade()
        {
            Destroy(campus.sprite);
            campus.sprite = incoming.sprite;
            Destroy(incoming.gameObject);
            incoming = null;
        }

        private void OnDisable()
        {
            if (combat == null) return;
            combat.TransitionStarted -= OnTransition;
            combat.StageChanged -= ChangePeriod;
        }

        private void OnDestroy()
        {
            if (campus != null) Destroy(campus.sprite);
            if (incoming != null) Destroy(incoming.sprite);
        }

        public void Build()
        {
            if (transform.childCount > 0) throw new System.InvalidOperationException("Build requires an empty layout root.");
            Seats.Clear(); Route.Clear();
            Rect("Floor", Vector2.zero, new Vector2(24, 26), new Color(0.12f, 0.18f, 0.22f), -20);
            for (int x = -11; x <= 11; x++)
                for (int y = -12; y <= 12; y++)
                    if ((x + y) % 2 == 0) Rect("Floor Tile", new Vector2(x, y), Vector2.one * 0.94f,
                        new Color(0.14f, 0.21f, 0.25f), -19);
            Wall("North Wall", new Vector2(0, 13), new Vector2(24.6f, 0.6f));
            Wall("South Wall", new Vector2(0, -13), new Vector2(24.6f, 0.6f));
            Wall("West Wall", new Vector2(-12, 0), new Vector2(0.6f, 26));
            Wall("East Wall Lower", new Vector2(12, -1.75f), new Vector2(0.6f, 22.5f));
            Wall("East Wall Upper", new Vector2(12, 12.5f), new Vector2(0.6f, 1));
            var hinge = new GameObject("Entrance Hinge"); hinge.transform.SetParent(transform, false);
            hinge.transform.localPosition = new Vector3(12, 12, 0); hinge.AddComponent<EntranceDoor>();
            var leaf = Rect("Inward Door", new Vector2(12, 10.75f), new Vector2(0.28f, 2.5f), new Color(0.95f, 0.62f, 0.25f), 5);
            leaf.AddComponent<BoxCollider2D>(); leaf.transform.SetParent(hinge.transform, true);
            Desk(new Vector2(-7.8f, 10.7f), new Vector2(5.4f, 1.5f), "Professor Desk");
            float[] columns = { -9f, -2f, 2f, 9f };
            for (int row = 0; row < 8; row++)
                for (int col = 0; col < columns.Length; col++)
                {
                    Vector2 at = new Vector2(columns[col], 7.5f - row * 2.35f);
                    Desk(at, new Vector2(2.7f, 1.25f), "Student Desk " + (row + 1) + "-" + (col + 1));
                    var seat = new GameObject("Seat " + Seats.Count); seat.transform.SetParent(transform, false);
                    seat.transform.localPosition = at + Vector2.down * 0.85f; Seats.Add(seat.transform);
                    Rect("Chair", at + Vector2.down * 0.9f, new Vector2(0.85f, 0.75f), new Color(0.22f, 0.38f, 0.4f), 1);
                    if (Seats.Count - 1 != PlayerSeatIndex)
                    {
                        var npc = new GameObject("Idle Student"); npc.transform.SetParent(seat.transform, false);
                        var sr = npc.AddComponent<SpriteRenderer>(); sr.sprite = studentSprite; sr.sortingOrder = 4;
                        sr.color = Color.Lerp(new Color(0.7f, 0.8f, 0.9f), Color.white, (row + col) % 3 / 2f);
                    }
                }
            Vector2[] points = { new Vector2(-7.8f, 9.1f), new Vector2(-5.5f, 9.1f),
                new Vector2(-5.5f, -11.1f), new Vector2(5.5f, -11.1f), new Vector2(5.5f, 9.1f),
                new Vector2(-5.5f, 9.1f) };
            foreach (var p in points)
            {
                var go = new GameObject("Patrol " + Route.Count); go.transform.SetParent(transform, false);
                go.transform.localPosition = p; Route.Add(go.transform);
            }
        }
        private void Desk(Vector2 at, Vector2 size, string name)
        {
            var desk = Rect(name, at, size, new Color(0.48f, 0.31f, 0.23f), 1); desk.AddComponent<BoxCollider2D>();
            Rect("Desk Edge", at + Vector2.down * 0.48f, new Vector2(size.x, 0.12f), new Color(0.74f, 0.5f, 0.3f), 2);
            Rect("Monitor Casing", at + Vector2.up * 0.17f, new Vector2(0.95f, 0.65f), new Color(0.04f, 0.07f, 0.1f), 2);
            Rect("Glowing Monitor", at + Vector2.up * 0.2f, new Vector2(0.76f, 0.43f), new Color(0.22f, 0.85f, 0.72f), 3);
            Rect("Keyboard", at + Vector2.down * 0.32f, new Vector2(0.85f, 0.16f), new Color(0.65f, 0.72f, 0.71f), 2);
        }
        private void Wall(string name, Vector2 at, Vector2 size)
        { Rect(name, at, size, new Color(0.42f, 0.57f, 0.6f), 5).AddComponent<BoxCollider2D>(); }
        private GameObject Rect(string name, Vector2 at, Vector2 size, Color color, int order)
        {
            var go = new GameObject(name); go.transform.SetParent(transform, false); go.transform.localPosition = at;
            go.transform.localScale = new Vector3(size.x, size.y, 1);
            var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = square; sr.color = color; sr.sortingOrder = order;
            return go;
        }
    }
}
