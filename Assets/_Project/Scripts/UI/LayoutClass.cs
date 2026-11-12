using UnityEngine;

namespace Project.UI
{
    public enum LayoutDevice { Tall, Short, Tablet }

    public static class LayoutClass
    {
        public const float Width = 1125f;
        public const float Height = 2436f;
        public const float TabletColumn = 1400f;
        public const float Top = .07f;
        public const float ActionStart = 1f / 3f;
        public const float Gap = 24f;
        public const float GroupGap = 48f;
        public const float PrimaryHeight = 192f;

        public static LayoutDevice Current => For(Screen.safeArea);

        public static LayoutDevice For(Rect safeArea)
        {
            if (safeArea.width <= 0) return LayoutDevice.Tall;
            float ratio = safeArea.height / safeArea.width;
            return ratio >= 2f ? LayoutDevice.Tall : ratio >= 1.7f ? LayoutDevice.Short : LayoutDevice.Tablet;
        }

        public static float Match(LayoutDevice device) =>
            device == LayoutDevice.Tablet ? 1f : device == LayoutDevice.Short ? .5f : 0f;

        public static float Dock(LayoutDevice device) => device == LayoutDevice.Tablet ? .07f : .09f;

        public static float Fit(RectTransform safe, float width, float height) =>
            Mathf.Max(.01f, Mathf.Min(safe.rect.width / width, safe.rect.height / height));

        // Relative anchors for the page-level sections. Offsets remain available for spacing inside a section.
        public static void Anchor(RectTransform block, float x, float y)
        {
            block.anchorMin = block.anchorMax = new Vector2(x, y);
            block.anchoredPosition = Vector2.zero;
        }

        public static void Primary(RectTransform block, float y, float width = .56f)
        {
            block.anchorMin = new Vector2((1 - width) * .5f, y);
            block.anchorMax = new Vector2((1 + width) * .5f, y);
            block.pivot = Vector2.one * .5f;
            block.sizeDelta = new Vector2(0, PrimaryHeight);
            block.anchoredPosition = Vector2.zero;
        }
    }
}
