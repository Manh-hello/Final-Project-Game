using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class WindowsRelease
{
    [MenuItem("Monster Wars/Build/Windows x64")]
    public static void Build()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
            throw new InvalidOperationException("Stop Play Mode and wait for compilation before building.");
        string[] scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
        if(scenes.Length==0 || scenes[0]!="Assets/Scenes/LoadingScene.unity" || scenes.Any(path=>!File.Exists(path)))
            throw new InvalidOperationException("Check the build scene list and the initial LoadingScene.");
        if(File.Exists("Assets/Scripts/Gameplay/PhaseProbe.cs") || File.Exists("Temp/PhaseCheck"))
            throw new InvalidOperationException("Remove the temporary QA runner before packaging.");
        Directory.CreateDirectory("Builds/Windows");
        Directory.CreateDirectory("Logs");
        const string log="Logs/WindowsRelease.txt";
        File.WriteAllText(log,"Building Windows x64, "+scenes.Length+" scenes\n");
        try {
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                scenes=scenes,
                locationPathName="Builds/Windows/MonsterWars.exe",
                target=BuildTarget.StandaloneWindows64,
                options=BuildOptions.None
            });
            var summary=report.summary;
            foreach(var step in report.steps)
                foreach(var m in step.messages)
                    if(m.type==LogType.Error||m.type==LogType.Exception||m.type==LogType.Warning)
                        File.AppendAllText(log,m.type+" "+m.content+"\n");
            File.AppendAllText(log,$"{summary.result}  {summary.totalSize} bytes  {summary.totalTime}  {summary.totalErrors} errors  {summary.totalWarnings} warnings\n");
            if(summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("Windows release failed. See "+log);
        }catch(Exception e){
            File.AppendAllText(log,e.Message+"\n");
            throw;
        }
    }
}
