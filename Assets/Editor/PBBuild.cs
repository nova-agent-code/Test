using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class PBBuild
{
    public static void Build()
    {
        // Ensure the custom Project Bohemian WebGL template (loading screen) is used.
        PlayerSettings.WebGL.template = "PROJECT:ProjectBohemian";
        Debug.Log("PBBuild template=" + PlayerSettings.WebGL.template);

        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length == 0)
        {
            Debug.LogError("PBBuild: no enabled scenes in Build Settings.");
            EditorApplication.Exit(2);
            return;
        }
        Debug.Log("PBBuild scenes: " + string.Join(", ", scenes));
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "Builds/WebGL",
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        });
        Debug.Log("PBBuild result=" + report.summary.result +
                  " totalSize=" + report.summary.totalSize +
                  " errors=" + report.summary.totalErrors);
        if (report.summary.result == BuildResult.Succeeded)
            CopyTemplate();
        EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
    }

    /// <summary>
    /// Copies the ProjectBohemian WebGL template (custom loading screen) into the build
    /// output and strips Unity logo files, so the shipped index.html/style.css are always
    /// the project's own regardless of template resolution during the build.
    /// </summary>
    private static void CopyTemplate()
    {
        const string src = "Assets/WebGLTemplates/ProjectBohemian";
        const string dst = "Builds/WebGL";
        try
        {
            File.Copy(Path.Combine(src, "index.html"), Path.Combine(dst, "index.html"), true);
            // Stamp a unique per-build cache buster (?pbv=...) so a new build's files can
            // never collide with stale cached copies of a previous build in the browser.
            var indexPath = Path.Combine(dst, "index.html");
            var html = File.ReadAllText(indexPath);
            var pbv = System.DateTime.Now.ToString("yyyyMMddHHmmss");
            html = System.Text.RegularExpressions.Regex.Replace(html, @"pbv=[0-9a-zA-Z]+", "pbv=" + pbv);
            File.WriteAllText(indexPath, html);
            Debug.Log("PBBuild: cache buster pbv=" + pbv);
            foreach (var f in Directory.GetFiles(Path.Combine(src, "TemplateData")))
                File.Copy(f, Path.Combine(dst, "TemplateData", Path.GetFileName(f)), true);
            foreach (var f in Directory.GetFiles(Path.Combine(dst, "TemplateData"), "unity-logo-*.png"))
                File.Delete(f);
            Debug.Log("PBBuild: template files copied into " + dst);
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("PBBuild: template copy failed: " + e.Message);
        }
    }
}
