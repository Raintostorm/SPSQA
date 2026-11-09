using Project.Battle;
using UnityEngine;

namespace Project.Visual
{
    // Use the idle sprite and resting pivot, not a transient attack frame or the unit's hit point.
    internal readonly struct UnitEffectFit
    {
        public readonly Vector3 Feet, Center;
        public readonly float Width, Height;
        public float FootWidth => Width * .88f;
        public float FootDepth => Mathf.Min(FootWidth * .28f, Height * .30f);

        UnitEffectFit(Vector3 feet, Vector3 center, float width, float height)
        { Feet = feet; Center = center; Width = width; Height = height; }

        public static UnitEffectFit For(Unit unit)
        {
            var visual = unit.GetComponent<FrameUnitVisual>();
            var body = visual ? visual.BodyRenderer : null;
            var idle = unit.Definition?.Animations?.Idle;
            var sprite = idle != null && idle.IsValid ? idle.FrameAt(0) : body ? body.sprite : null;
            var pivot = body ? visual.RestBodyPosition : unit.transform.position;
            if (!sprite) return new UnitEffectFit(pivot, unit.HitPoint, .55f, .65f);
            var bounds = sprite.bounds;
            var t = body ? body.transform : unit.transform;
            var scale = t.lossyScale;
            var width = Mathf.Max(.05f, bounds.size.x * Mathf.Abs(scale.x));
            var height = Mathf.Max(.05f, bounds.size.y * Mathf.Abs(scale.y));
            var center = pivot + new Vector3(bounds.center.x * Mathf.Abs(scale.x) * Mathf.Sign(t.TransformVector(Vector3.right).x), bounds.center.y * scale.y, 0f);
            return new UnitEffectFit(pivot, center, width, height);
        }

        // Fit the authored bubble around the stable body, independently on both axes.
        public void PlaceShield(Transform effect, Sprite frame, Vector2 visibleSize, Vector2 visibleCenter)
        {
            PlaceAt(effect, frame, Center, visibleCenter,
                new Vector2(Width * 1.18f / visibleSize.x, Height * 1.14f / visibleSize.y));
        }

        public static void PlaceAt(Transform effect, Sprite frame, Vector3 point, Vector2 anchor, Vector2 worldSize)
        {
            var size = frame.rect.size / frame.pixelsPerUnit;
            var scale = new Vector3(worldSize.x / size.x, worldSize.y / size.y, 1f);
            var offset = Vector2.Scale(size, anchor) - frame.pivot / frame.pixelsPerUnit;
            effect.localScale = scale;
            effect.position = point - new Vector3(offset.x * scale.x, offset.y * scale.y, 0f);
        }
    }
}
