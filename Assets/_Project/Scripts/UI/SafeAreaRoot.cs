using UnityEngine;
using UnityEngine.UI;

namespace Project.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    [DefaultExecutionOrder(-100)]
    public sealed class SafeAreaRoot : MonoBehaviour
    {
        [SerializeField] bool extendBottomBackground;
        bool constrainWidth;
        RectTransform target;
        RectTransform bottomBackground;
        float bottomBackgroundHeight;
        CanvasScaler scaler;
        float originalMatch;
        Vector2Int lastSize;
        Rect lastArea;

        public static SafeAreaRoot Attach(RectTransform target, bool constrainWidth = false)
        {
            var root = target.GetComponent<SafeAreaRoot>() ?? target.gameObject.AddComponent<SafeAreaRoot>();
            if (constrainWidth && !root.constrainWidth)
            {
                root.constrainWidth = true;
                root.lastSize = Vector2Int.zero;
                root.Refresh();
            }
            return root;
        }

        public static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        void Awake()
        {
            target = (RectTransform)transform;
            var canvas = GetComponentInParent<Canvas>();
            scaler = canvas ? canvas.rootCanvas.GetComponent<CanvasScaler>() : null;
            if (scaler) originalMatch = scaler.matchWidthOrHeight;
            Refresh();
        }

        void Update() => Refresh();

        public void ExtendBottom(RectTransform background, float height)
        {
            bottomBackground = background;
            bottomBackgroundHeight = height;
            extendBottomBackground = true;
            ResizeBackground();
        }

        void Refresh()
        {
            var size = new Vector2Int(Screen.width, Screen.height);
            var area = Screen.safeArea;
            if (size.x <= 0 || size.y <= 0 || (size == lastSize && area == lastArea)) return;
            lastSize = size;
            lastArea = area;
            float left = area.xMin, right = area.xMax;
            bool fitHeight = size.x * 1.65f > size.y;
            if (constrainWidth && fitHeight)
            {
                float halfWidth = size.y * 1125f / 2436f * .5f;
                left = Mathf.Max(left, area.center.x - halfWidth);
                right = Mathf.Min(right, area.center.x + halfWidth);
            }
            target.anchorMin = new Vector2(left / size.x, area.yMin / size.y);
            target.anchorMax = new Vector2(right / size.x, area.yMax / size.y);
            target.offsetMin = target.offsetMax = Vector2.zero;
            if (scaler && scaler.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize)
                scaler.matchWidthOrHeight = fitHeight ? 1f : originalMatch;
            ResizeBackground();
        }

        void ResizeBackground()
        {
            if (!extendBottomBackground || !bottomBackground || lastSize.y <= 0) return;
            // The background is a full-bleed sibling of the safe content.
            bottomBackground.anchorMin = Vector2.zero;
            bottomBackground.anchorMax = new Vector2(1f, lastArea.yMin / lastSize.y);
            bottomBackground.offsetMin = Vector2.zero;
            bottomBackground.offsetMax = new Vector2(0, bottomBackgroundHeight);
        }
    }
}
