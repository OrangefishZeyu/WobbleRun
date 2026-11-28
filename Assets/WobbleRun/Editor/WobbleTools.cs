using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace WobbleRun.Checks
{
    public static class WobbleTools
    {
        public const string Scene = "Assets/WobbleRun/Scenes/MainScene.unity";
        public const string Output = "Builds/Windows/WobbleRun.exe";

        [MenuItem("Wobble Run/Open main scene")]
        public static void OpenScene()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(Scene);
        }

        [MenuItem("Wobble Run/Check course rules")]
        public static void Rules() => Debug.Log(RuleChecks.Run());

        [MenuItem("Wobble Run/Build Windows x64")]
        public static void BuildWindows()
        {
            Rules();
            Directory.CreateDirectory(Path.GetDirectoryName(Output));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = new[] { Scene }, locationPathName = Output,
                target = BuildTarget.StandaloneWindows64, options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Windows build ended with " + report.summary.result);
            Debug.Log("Windows build ready at " + Path.GetFullPath(Output));
        }
    }
}
