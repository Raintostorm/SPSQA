#if UNITY_EDITOR
using System.Reflection;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using Project.UI;
namespace Project.EditorTools
{
    public static class Relic066Preview
    {
        [MenuItem("SpinSquad/Diagnostics/Preview Relic066 Detail (no grants) %&u")]
        static void Open()
        {
            if(!Application.isPlaying)return;
            var screen=Object.FindFirstObjectByType<TreasureScreen>();if(!screen)return;
            const BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Instance;
            typeof(TreasureScreen).GetMethod("ShowRelicDetail",flags)?.Invoke(screen,new object[]{0});
            Canvas.ForceUpdateCanvases();
            var frame=screen.GetComponentsInChildren<Image>().FirstOrDefault(i=>i.name=="DetailFrame066");
            if(!frame)throw new System.Exception("Relic066 detail missing");
            var upgrade=frame.GetComponentsInChildren<Button>().First(b=>b.name=="UpgradeRelic");
            var box=frame.GetComponentsInChildren<Image>().First(i=>i.name=="Stat row");
            if(!box.GetComponentsInChildren<Image>().Any(i=>i.name=="Icon"))throw new System.Exception("Stat icon must be inside stat row");
            if(frame.GetComponentsInChildren<Text>().Any(t=>t.text=="Not enough gold"))throw new System.Exception("Floating failure label still present");
            Debug.Log("[Relic066] PASS rendered detail, contained stat icon, no floating gold label; upgrade interactable="+upgrade.interactable+". No grants/saves.");
            captureFrames=8;EditorApplication.update-=Capture;EditorApplication.update+=Capture;
        }
        static int captureFrames;
        static void Capture()
        {
            if(!Application.isPlaying||--captureFrames>0)return;EditorApplication.update-=Capture;
            System.IO.Directory.CreateDirectory("chat/check");ScreenCapture.CaptureScreenshot("chat/check/066-runtime-detail.png");
        }
    }
}
#endif
