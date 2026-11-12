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
            reading = $"FPS {frames / seconds:F1}";
            frames = 0;
            seconds = 0f;
        }

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;
            style ??= new GUIStyle(GUI.skin.box)
            {
                fontSize = 22,
                alignment = TextAnchor.MiddleCenter
            };
            var safeArea = Screen.safeArea;
            GUI.Box(new Rect(safeArea.xMin + 8f, Screen.height - safeArea.yMax + 4f, 112f, 32f), reading, style);
        }
    }
}
#endif
