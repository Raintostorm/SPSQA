using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Project.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    public sealed class ButtonPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, ISubmitHandler
    {
        const float PressTime = .08f;
        const float ReleaseTime = .20f;
        Button button;
        Graphic graphic;
        Vector3 scale;
        Color color;
        float elapsed, progress, releaseFrom;
        bool active, releasing, releaseRequested;
        int pointerId;

        public static void Attach(Button button)
        {
            if (button && !button.TryGetComponent<ButtonPress>(out _))
                button.gameObject.AddComponent<ButtonPress>();
        }

        // Keep the art at its designed size while giving a small control a larger hit rectangle.
        public static void ExpandTouch(Button button, float minimum, float verticalOffset = 0f)
        {
            var rect = (RectTransform)button.transform;
            var size = rect.rect.size;
            if (size.x >= minimum && size.y >= minimum) return;
            var touch = new GameObject("Touch target", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            touch.transform.SetParent(rect, false);
            touch.transform.SetAsFirstSibling();
            BattleUiSkin.Place(touch.rectTransform, Vector2.one * .5f, new Vector2(0, verticalOffset),
                new Vector2(Mathf.Max(size.x, minimum), Mathf.Max(size.y, minimum)));
            touch.color = Color.clear;
        }

        void Awake() => button = GetComponent<Button>();

        public void OnPointerDown(PointerEventData data)
        {
            if (data.button != PointerEventData.InputButton.Left || !button.IsInteractable()) return;
            if (active && !releasing) return;
            pointerId = data.pointerId;
            Begin(false);
        }

        public void OnPointerUp(PointerEventData data)
        {
            if (active && !releasing && data.pointerId == pointerId)
                releaseRequested = true;
        }

        public void OnSubmit(BaseEventData data)
        {
            if (button.IsInteractable()) Begin(true);
        }

        void Begin(bool fromSubmit)
        {
            Restore();
            graphic = button.targetGraphic;
            scale = transform.localScale;
            if (graphic) color = graphic.color;
            elapsed = progress = 0f;
            active = true;
            releasing = false;
            releaseRequested = fromSubmit;
            SharedSettings.PlayButtonFeedback();
        }

        void Release()
        {
            releaseFrom = progress;
            releasing = true;
            elapsed = 0f;
        }

        void Update()
        {
            if (!active) return;
            if (!button.IsInteractable()) { Restore(); return; }
            elapsed += Time.unscaledDeltaTime;
            if (releasing)
            {
                float t = Mathf.Clamp01(elapsed / ReleaseTime) - 1f;
                float back = 1f + 2.70158f * t * t * t + 1.70158f * t * t;
                progress = releaseFrom * (1f - back);
                if (elapsed >= ReleaseTime) { Restore(); return; }
            }
            else progress = Mathf.Clamp01(elapsed / PressTime);

            transform.localScale = scale * (1f - .05f * progress);
            if (graphic)
            {
                var dark = color * (1f - .17f * Mathf.Max(0f, progress));
                dark.a = color.a;
                graphic.color = dark;
            }

            if (releaseRequested && !releasing && elapsed >= PressTime) Release();
        }

        void OnDisable() => Restore();

        void Restore()
        {
            if (!active) return;
            transform.localScale = scale;
            if (graphic) graphic.color = color;
            active = false;
        }
    }
}
