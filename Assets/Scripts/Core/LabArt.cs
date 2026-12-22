using System.Collections.Generic;
using UnityEngine;

namespace OopLab
{
    // A single set of pixel art is shared by the saved scene and the classroom builder.
    // Atlas coordinates refer to the top left, as in Tools/DrawLab.cjs.
    public static class LabArt
    {
        private const int Ppu = 24;
        private static readonly Dictionary<RectInt, Sprite> tiles = new Dictionary<RectInt, Sprite>();
        private static Texture2D atlas;
        private static Sprite pixel;
        public static Sprite Pixel
        {
            get
            {
                if (pixel == null)
                    pixel = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), new Vector2(.5f, .5f), 1, 0, SpriteMeshType.FullRect);
                return pixel;
            }
        }
        public static Sprite Portrait => Tile(342, 78, 48, 48);
        public static Sprite Shadow => Tile(152, 63, 40, 16);
        public static Sprite Marker => Tile(198, 58, 20, 20);
        public static Sprite Player => Tile(0, 112, 40, 40);
        public static Sprite IcePear => Tile(400, 176, 24, 24);
        public static Sprite FirePear => Tile(424, 176, 24, 24);
        internal static Sprite ClassmateFrame(int column, int row) => Tile(column * 48, 160 + 48 * row, 48, 48);

        private static Sprite Tile(int x, int y, int width, int height)
        {
            var key = new RectInt(x, y, width, height);
            if (tiles.TryGetValue(key, out var sprite) && sprite != null) return sprite;
            if (atlas == null) atlas = Resources.Load<Texture2D>("Lab/LabDetails");
            if (atlas == null) return null;
            var rect = new Rect(x, atlas.height - y - height, width, height);
            sprite = Sprite.Create(atlas, rect, new Vector2(.5f, .5f), Ppu, 0, SpriteMeshType.FullRect);
            tiles[key] = sprite;
            return sprite;
        }

        public static SpriteRenderer Layer(Transform parent, string name, Sprite sprite, int order, Vector3 offset)
        {
            var layer = new GameObject(name).AddComponent<SpriteRenderer>();
            layer.transform.SetParent(parent, false);
            layer.transform.localPosition = offset;
            layer.sprite = sprite;
            layer.sortingOrder = order;
            return layer;
        }

        public static Sprite Campus(CourseLevel stage)
        {
            string path = stage == CourseLevel.OOP1 ? "Lab/MorningCampus" :
                stage == CourseLevel.OOP2 ? "Lab/SunsetCampus" : "Lab/NightCampus";
            var texture = Resources.Load<Texture2D>(path);
            if (texture == null) return null;
            var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(.5f, .5f), Ppu, 0, SpriteMeshType.FullRect);
            sprite.name = texture.name;
            return sprite;
        }

        public static void Dress(Transform room)
        {
            if (Player == null) return;
            // Replace only the generated graphics. The seats, hinge, transforms and colliders stay in place.
            var parts = room.GetComponentsInChildren<SpriteRenderer>();
            foreach (var part in parts)
            {
                var t = part.transform;
                if (part.name.StartsWith("Student Desk ") || part.name == "Professor Desk")
                {
                    bool faculty = part.name == "Professor Desk";
                    int variant = part.name == "Student Desk 2-1" ? 5 :
                        Mathf.Abs(Mathf.RoundToInt(t.localPosition.x * 3 + t.localPosition.y * 7)) % 5;
                    var art = faculty ? Tile(0, 48, 144, 64) : Tile(80 * variant, 0, 80, 48);
                    var desk = Layer(t, "Workstation", art, 1, Vector3.zero);
                    desk.transform.localScale = new Vector3(1 / t.localScale.x, 1 / t.localScale.y, 1);
                    part.enabled = false;
                    continue;
                }
                switch (part.name)
                {
                    case "Floor": case "Floor Tile": case "Chair": case "Keyboard":
                    case "Monitor Casing": case "Glowing Monitor": case "Desk Edge":
                    case "North Wall": case "West Wall": case "South Wall":
                    case "East Wall Lower": case "East Wall Upper":
                        part.enabled = false;
                        break;
                    case "Idle Student":
                        int seat = t.parent.GetSiblingIndex();
                        part.sprite = Tile(40 * (1 + (seat * 3 + seat / 5) % 7), 112, 40, 40);
                        part.color = Color.white;
                        t.localScale = Vector3.one * .92f;
                        break;
                    case "Inward Door":
                        // The leaf still rotates with the original hinge and opens into the classroom.
                        part.enabled = false;
                        var door = Layer(t, "Door trim", Tile(240, 49, 8, 60), 5, Vector3.zero);
                        door.transform.localScale = new Vector3(Ppu / 8f, Ppu / 60f, 1);
                        break;
                }
            }
        }
    }
}
