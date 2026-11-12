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
        RectTransform target;
        RectTransform bottomBackground;
        CanvasScaler scaler;
        Vector2Int lastSize;
        Rect lastArea;

        public static SafeAreaRoot Attach(RectTransform target) =>
            target.GetComponent<SafeAreaRoot>() ?? target.gameObject.AddComponent<SafeAreaRoot>();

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
            Refresh();
        }

        void Update() => Refresh();

        public void ExtendBottom(RectTransform background)
        {
            bottomBackground = background;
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
            var device = LayoutClass.For(area);
            if (device == LayoutDevice.Tablet)
            {
                float referenceHeight = scaler ? scaler.referenceResolution.y : LayoutClass.Height;
                float halfWidth = size.y * LayoutClass.TabletColumn / referenceHeight * .5f;
                left = Mathf.Max(left, area.center.x - halfWidth);
                right = Mathf.Min(right, area.center.x + halfWidth);
            }
            target.anchorMin = new Vector2(left / size.x, area.yMin / size.y);
            target.anchorMax = new Vector2(right / size.x, area.yMax / size.y);
            target.offsetMin = target.offsetMax = Vector2.zero;
            if (scaler && scaler.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize)
                scaler.matchWidthOrHeight = LayoutClass.Match(device);
            ResizeBackground();
        }

        void ResizeBackground()
        {
            if (!extendBottomBackground || !bottomBackground || lastSize.y <= 0) return;
            // The background is a full-bleed sibling of the safe content.
            bottomBackground.anchorMin = Vector2.zero;
            bottomBackground.anchorMax = new Vector2(1f, (lastArea.yMin + lastArea.height * LayoutClass.Dock(LayoutClass.For(lastArea))) / lastSize.y);
            bottomBackground.offsetMin = Vector2.zero;
            bottomBackground.offsetMax = Vector2.zero;
        }
    }
}
