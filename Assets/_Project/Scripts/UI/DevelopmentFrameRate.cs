#if DEVELOPMENT_BUILD
using UnityEngine;

namespace Project.UI
{
    sealed class DevelopmentFrameRate : MonoBehaviour
    {
        int frames;
        float seconds;
        string reading = "FPS …";
        GUIStyle style;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            var overlay = new GameObject("Development FPS");
            DontDestroyOnLoad(overlay);
            overlay.AddComponent<DevelopmentFrameRate>();
        }

        void Update()
        {
            frames++;
            seconds += Time.unscaledDeltaTime;
            if (seconds < 1f) return;
            reading = $"FPS {frames / seconds:F1} · target {Application.targetFrameRate}";
            frames = 0;
            seconds = 0f;
        }

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;
            style ??= new GUIStyle(GUI.skin.box)
            {
                fontSize = Mathf.Max(16, Screen.width / 38),
                alignment = TextAnchor.MiddleCenter
            };
            GUI.Box(new Rect(8, Screen.height * .54f, Screen.width * .34f, style.fontSize * 1.6f), reading, style);
        }
    }
}
#endif
