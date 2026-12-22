using UnityEngine;

namespace OopLab
{
    // World-space decorations follow the teacher without inheriting animation scales or colliders.
    internal sealed class DuskAura
    {
        public static readonly Color Violet = new Color32(193, 115, 255, 255);
        private static Sprite pear, ring, seal, shard;
        public static Sprite Pear => Tile(ref pear, 128, 64, 32, 32, 32);
        private readonly Transform root, wheel, floor;
        private readonly Transform[] gems = new Transform[6];
        private float entrance;

        private static Sprite Tile(ref Sprite sprite, int x, int y, int w, int h, float ppu)
        {
            if (sprite != null) return sprite;
            var sheet = Resources.Load<Texture2D>("Lab/BossDusk");
            if (sheet == null) return null;
            sprite = Sprite.Create(sheet, new Rect(x, sheet.height - y - h, w, h),
                Vector2.one * .5f, ppu, 0, SpriteMeshType.FullRect);
            return sprite;
        }

        public DuskAura(Transform parent)
        {
            root = new GameObject("Dusk aura").transform;
            root.SetParent(parent, false);
            wheel = LabArt.Layer(root, "Halo", Tile(ref ring, 0, 0, 128, 128, 56), 5, Vector3.up * .8f).transform;
            floor = LabArt.Layer(root, "Seal", Tile(ref seal, 128, 30, 64, 24, 40), 5, Vector3.zero).transform;
            for (int i = 0; i < gems.Length; i++)
                gems[i] = LabArt.Layer(root, "Shard", Tile(ref shard, 128, 0, 24, 24, 72), 7, Vector3.zero).transform;
        }

        public void Step(Vector3 position, int level, bool reveal)
        {
            entrance = Mathf.MoveTowards(entrance, 1, Time.deltaTime * 1.6f);
            root.position = position;
            root.localScale = Vector3.one * Mathf.SmoothStep(0, 1, entrance);
            float t = Time.time;
            int pairs = reveal ? 1 : level <= 5 ? 1 : level <= 10 ? 2 : 3;
            wheel.localRotation = Quaternion.Euler(0, 0, -t * 13);
            wheel.localScale = Vector3.one * (1 + .04f * (pairs - 1) + .025f * Mathf.Sin(t * 3));
            floor.localScale = Vector3.one * (1 + .06f * Mathf.Cos(t * 3));
            for (int i = 0; i < gems.Length; i++)
            {
                int pair = i / 2;
                gems[i].gameObject.SetActive(pair < pairs);
                if (pair >= pairs) continue;
                float side = i % 2 == 0 ? -1 : 1;
                gems[i].localPosition = new Vector3(side * (1.04f - pair * .06f),
                    1.12f - .37f * pair + .09f * Mathf.Sin(t * 3 + pair), 0);
            }
        }
    }
}
