using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// Menüden Ufuk > Web Sürümü Al: oyunu tarayıcı için derleyip docs klasörüne koyar.
/// GitHub Pages'te kaynak olarak "main dalı, /docs klasörü" seçilir.
public static class WebYayini
{
    [MenuItem("Ufuk/Web Sürümü Al (docs)")]
    public static void Derle()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
        {
            EditorUtility.DisplayDialog("Web modülü eksik", "Unity Hub > Installs > sürümünün dişlisi > Add modules yolundan Web (WebGL) Build Support'u kur, sonra yeniden dene.", "Tamam");
            return;
        }
        const string sahne = "Assets/Ufuk/Ufuk.unity";
        if (!File.Exists(sahne))
        {
            EditorUtility.DisplayDialog("Sahne yok", "Önce Ufuk > Sahneyi Kur'u çalıştır.", "Tamam");
            return;
        }

        // GitHub Pages sıkıştırma başlığı gönderemediği için sıkıştırma kapalı olmalı.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.defaultWebScreenWidth = 1280;
        PlayerSettings.defaultWebScreenHeight = 720;
        PlayerSettings.productName = "Relativity";

        BuildPlayerOptions secenek = new BuildPlayerOptions();
        secenek.scenes = new[] { sahne };
        secenek.locationPathName = "docs";
        secenek.target = BuildTarget.WebGL;
        secenek.options = BuildOptions.None;
        BuildSummary ozet = BuildPipeline.BuildPlayer(secenek).summary;

        if (ozet.result == BuildResult.Succeeded) Debug.Log("Web sürümü docs klasöründe hazır: " + ozet.totalSize / 1000000 + " MB");
        else Debug.LogError("Web derlemesi tamamlanmadı. Konsoldaki ilk kırmızı hataya bak.");
    }
}
