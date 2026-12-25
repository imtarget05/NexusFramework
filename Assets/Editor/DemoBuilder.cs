using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using NexusFramework.Demo;
namespace NexusFramework.Editor
{
    public static class DemoBuilder
    {
        const string Folder="Assets/Generated", ScenePath=Folder+"/Demo.unity";
        [MenuItem("NexusFramework/Generate Demo Scene")]
        public static void Generate()
        {
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets","Generated");
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var root=new GameObject("Framework Workbench");root.AddComponent<FrameworkDemo>();var camera=new GameObject("Main Camera");camera.tag="MainCamera";camera.AddComponent<Camera>();
            if(!EditorSceneManager.SaveScene(scene,ScenePath))throw new InvalidOperationException("Scene save failed");
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
            AssetDatabase.SaveAssets();
        }
        public static void BuildLinux()
        {
            Generate();Directory.CreateDirectory("Builds");
            var result=BuildPipeline.BuildPlayer(new[]{ScenePath},"Builds/NexusFramework.x86_64",BuildTarget.StandaloneLinux64,BuildOptions.None);
            if(result.summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("Build did not succeed");
        }
    }
}
