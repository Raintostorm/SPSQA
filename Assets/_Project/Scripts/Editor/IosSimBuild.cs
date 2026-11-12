using System.Linq;
using UnityEditor;

// Build iOS cho Simulator (mien phi, khong can ky app). Chay: -executeMethod IosSimBuild.Build
public static class IosSimBuild
{
    [MenuItem("Tools/Build iOS Simulator")]
    public static void Build()
    {
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.iOS.sdkVersion = iOSSdkVersion.SimulatorSDK;
        PlayerSettings.iOS.simulatorSdkArchitecture = AppleMobileArchitectureSimulator.ARM64;
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        var report = BuildPipeline.BuildPlayer(scenes, "Builds/iOSSim", BuildTarget.iOS, BuildOptions.None);
        if (UnityEngine.Application.isBatchMode) EditorApplication.Exit(report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
        else EditorUtility.RevealInFinder("Builds/iOSSim");
    }
}
