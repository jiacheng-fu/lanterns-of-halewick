using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

/// Builds for Windows, Linux and Mac, and checks that the shaders are good on all three.
public static class Ports
{
    const string Title = "Lanterns of Halewick";
    static string Out(string name) => (Environment.GetEnvironmentVariable("RPG_BUILDS") ?? "../Builds") + "/" + name;
    public static void Windows() => Make(BuildTarget.StandaloneWindows64, Out(Title), Title + ".exe", null, null);
    /// Vulkan first; where that is missing the game falls back to OpenGL.
    public static void Linux() => Make(BuildTarget.StandaloneLinux64, Out(Title + " Linux"), "Halewick.x86_64", null, GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLCore);
    /// One app for both kinds of Mac.
    public static void Mac() => Make(BuildTarget.StandaloneOSX, Out(Title + " Mac"), Title + ".app", "x64ARM64", GraphicsDeviceType.Metal);
    /// A Windows build that can also be started with -force-vulkan or -force-glcore, for looking at the other renderers on this computer.
    public static void Trial() => Make(BuildTarget.StandaloneWindows64, Out("Trial"), Title + ".exe", null, GraphicsDeviceType.Direct3D11, GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLCore);

    static void Make(BuildTarget target, string to, string file, string mac, params GraphicsDeviceType[] apis)
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, target)) { Debug.Log($"[RPG] FAIL the build module for {target} is not installed"); EditorApplication.Exit(4); return; }
        const string kept = "ProjectSettings/ProjectSettings.asset"; var before = File.ReadAllBytes(kept); bool good = false;
        try
        {
            if (!File.Exists("Assets/RPG/Resources/TextShadow.mat")) { var m = new Material(TMPro.TMP_Settings.defaultFontAsset.material); m.EnableKeyword("UNDERLAY_ON"); AssetDatabase.CreateAsset(m, "Assets/RPG/Resources/TextShadow.mat"); AssetDatabase.SaveAssets(); }
            PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown, new[] { AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/RPG/World/icon.png") });
            if (apis != null && apis.Length > 0) { PlayerSettings.SetUseDefaultGraphicsAPIs(target, false); PlayerSettings.SetGraphicsAPIs(target, apis); }
            if (mac != null) EditorUserBuildSettings.SetPlatformSettings("Standalone", "OSXUniversal", "Architecture", mac);
            if (target == BuildTarget.StandaloneOSX) { PlayerSettings.applicationIdentifier = "dev.brianfu.halewick"; PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Standalone, "dev.brianfu.halewick"); }
            Directory.CreateDirectory(to); foreach (var f in new[] { "CREDITS.txt", "HOW TO PLAY.txt" }) File.Copy(f, to + "/" + f, true);
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = EditorBuildSettings.scenes.Select(s => s.path).ToArray(), locationPathName = to + "/" + file, target = target, targetGroup = BuildTargetGroup.Standalone });
            good = r.summary.result == BuildResult.Succeeded; Debug.Log($"[RPG] build {target} {r.summary.result} {r.summary.totalSize / 1048576} MB, {r.summary.totalErrors} errors, to {to}");
        }
        finally { AssetDatabase.SaveAssets(); File.WriteAllBytes(kept, before); }
        if (!good) EditorApplication.Exit(3);
    }

    /// Compiles every pass of every shader of the game for each renderer, with a spread of keywords, and reports what fails.
    public static void Shaders()
    {
        var plats = new[] { (ShaderCompilerPlatform.D3D, BuildTarget.StandaloneWindows64), (ShaderCompilerPlatform.Vulkan, BuildTarget.StandaloneLinux64), (ShaderCompilerPlatform.OpenGLCore, BuildTarget.StandaloneLinux64), (ShaderCompilerPlatform.Metal, BuildTarget.StandaloneOSX) };
        var sets = new[] { new string[0], new[] { "DIRECTIONAL", "SHADOWS_SCREEN", "LIGHTPROBE_SH", "FOG_EXP2" }, new[] { "DIRECTIONAL", "LIGHTPROBE_SH", "INSTANCING_ON" }, new[] { "POINT", "SHADOWS_CUBE", "FOG_LINEAR" }, new[] { "SPOT", "SHADOWS_DEPTH" }, new[] { "SHADOWS_DEPTH" }, new[] { "SHADOWS_CUBE" }, new[] { "LIGHTPROBE_SH", "UNITY_HDR_ON" }, new[] { "LIGHTPROBE_SH", "INSTANCING_ON", "UNITY_HDR_ON" } };
        var all = AssetDatabase.FindAssets("t:Shader", new[] { "Assets/RPG" }).Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<Shader>).Where(s => s).ToList(); int done = 0, bad = 0;
        foreach (var s in all) foreach (var (p, t) in plats)
        {
            var told = new HashSet<string>(); int most = 0; var data = ShaderUtil.GetShaderData(s); for (int i = 0; i < data.ActiveSubshader.PassCount; i++) { var pass = data.ActiveSubshader.GetPass(i); foreach (var set in sets) foreach (var kind in new[] { ShaderType.Vertex, ShaderType.Fragment })
            {
                ShaderData.VariantCompileInfo c; try { c = pass.CompileVariant(kind, set, p, t); } catch (Exception e) { if (told.Add(e.Message)) Debug.Log($"[RPG] SKIP {s.name} {p} pass {i}: {e.Message}"); continue; }
                done++; if (c.Success && kind == ShaderType.Fragment) most = Mathf.Max(most, c.TextureBindings.Length); if (!c.Success) foreach (var m in c.Messages) if (told.Add(m.message)) { bad++; Debug.Log($"[RPG] FAIL {s.name} on {p}, pass {i} {pass.Name} {kind} [{string.Join(" ", set)}]: {m.message} {m.messageDetails}"); }
            } }
            if (most > 12) Debug.Log($"[RPG] note {s.name} on {p} reads {most} textures");
        }
        Debug.Log($"[RPG] {done} shader programs of {all.Count} shaders compiled for {plats.Length} renderers, {bad} problems");
    }
}
