using UnityEngine;
using UnityEditor;
using System;
using System.IO;
using System.Linq;

public class BuildCommand
{
    private static readonly string[] Scenes = new[]
    {
        "Assets/Scenes/MainScene.unity"
    };

    [MenuItem("Build/Build Android (CI)")]
    public static void BuildAndroid()
    {
        Console.WriteLine("Starting Android build...");

        // Setup build options
        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions
        {
            scenes = Scenes,
            locationPathName = "build/Android/PixelAI_Tamagotchi.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        // Set Android-specific settings
        PlayerSettings.Android.bundleVersionCode = GetBuildNumber();
        PlayerSettings.bundleVersion = $"1.0.{GetBuildNumber()}";
        
        // Ensure proper Android settings
        EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
        EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
        
        // Build
        BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Console.WriteLine($"Build succeeded! Size: {summary.totalSize} bytes");
            Console.WriteLine($"Output: {buildPlayerOptions.locationPathName}");
        }
        else
        {
            Console.WriteLine($"Build failed! Result: {summary.result}");
            EditorApplication.Exit(1);
        }
    }

    [MenuItem("Build/Build Android AAB")]
    public static void BuildAndroidAAB()
    {
        Console.WriteLine("Starting Android AAB build...");

        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions
        {
            scenes = Scenes,
            locationPathName = "build/Android/PixelAI_Tamagotchi.aab",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        PlayerSettings.Android.bundleVersionCode = GetBuildNumber();
        PlayerSettings.bundleVersion = $"1.0.{GetBuildNumber()}";
        
        // Build as AAB
        EditorUserBuildSettings.buildAppBundle = true;
        EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;

        BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Console.WriteLine($"AAB Build succeeded! Size: {summary.totalSize} bytes");
        }
        else
        {
            Console.WriteLine($"Build failed! Result: {summary.result}");
            EditorApplication.Exit(1);
        }
    }

    private static int GetBuildNumber()
    {
        // Try to get from environment variable (CI)
        string buildNumber = Environment.GetEnvironmentVariable("GITHUB_RUN_NUMBER");
        if (!string.IsNullOrEmpty(buildNumber) && int.TryParse(buildNumber, out int number))
        {
            return number;
        }
        
        // Fallback to 1
        return 1;
    }

    // Command line entry point for CI
    static void PerformBuild()
    {
        string[] args = Environment.GetCommandLineArgs();
        
        // Check for platform argument
        string platform = "Android"; // Default
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "-platform" && i + 1 < args.Length)
            {
                platform = args[i + 1];
                break;
            }
        }

        switch (platform)
        {
            case "Android":
                BuildAndroid();
                break;
            case "AndroidAAB":
                BuildAndroidAAB();
                break;
            default:
                Console.WriteLine($"Unknown platform: {platform}");
                EditorApplication.Exit(1);
                break;
        }
    }
}
