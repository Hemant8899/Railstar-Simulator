using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class RailstarAndroidBuild
{
    public static void Build()
    {
        // Generate and save the demo scene in CI before building the APK.
        RailstarSceneBuilder.CreateDemoScene();

        Directory.CreateDirectory("build");
        var options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/RailstarDemo.unity" },
            locationPathName = "build/RailstarSimulator.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        var report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError("Railstar Android APK build failed: " + report.summary.result);
            EditorApplication.Exit(1);
            return;
        }

        Debug.Log("Railstar Android APK created: " + options.locationPathName);
    }
}
