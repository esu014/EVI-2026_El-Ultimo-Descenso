using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ElUltimoDescenso.Editor
{
    public static class PresentationBuilder
    {
        [MenuItem("El Último Descenso/Compilar presentación/Linux")]
        public static void BuildLinux() => Build(BuildTarget.StandaloneLinux64, "Linux", "ElUltimoDescenso.x86_64");

        [MenuItem("El Último Descenso/Compilar presentación/Windows")]
        public static void BuildWindows() => Build(BuildTarget.StandaloneWindows64, "Windows", "ElUltimoDescenso.exe");

        static void Build(BuildTarget target, string platform, string executable)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Detén Play antes de compilar la presentación.");
            Debug.Log("PRESENTATION_TARGET_SUPPORT: Linux=" + BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneLinux64) +
                "; Windows=" + BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64));
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, target))
                throw new InvalidOperationException("Falta soporte de compilación para " + platform +
                    " en este editor. Instálalo para Unity " + Application.unityVersion + " o compila en un editor compatible.");
            var stamp = DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff");
            string folder = Path.GetFullPath(Path.Combine("Builds", "Presentation", platform, stamp));
            Directory.CreateDirectory(folder);
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = new[] { RunSceneBuilder.ScenePath },
                locationPathName = Path.Combine(folder, executable),
                target = target, options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Falló la compilación de presentación para " + platform + ". Consulta el registro.");
            foreach (string file in new[] { "Almendra-OFL.txt", "Metamorphous-OFL.txt", "CHANGELOG.md" })
                File.Copy(file, Path.Combine(folder, file));
            File.Copy("AudioSources/CREDITOS.txt", Path.Combine(folder, "CREDITOS-AUDIO.txt"));
            File.Copy("Distribucion/LEEME.txt", Path.Combine(folder, "LEEME.txt"));
            if (target == BuildTarget.StandaloneLinux64)
                File.Copy("Distribucion/Jugar.sh", Path.Combine(folder, "Jugar.sh"));
            File.WriteAllText(Path.Combine(folder, "VERSION.txt"),
                "El Último Descenso — Versión de distribución\n" +
                "Plataforma: " + platform + "\nUnity: " + Application.unityVersion +
                "\nVersión del proyecto: " + Application.version + "\nCompilación UTC: " + stamp +
                "\nEscena: " + RunSceneBuilder.ScenePath +
                "\nCompilación sin modo Development.\n" +
                "Distribuye toda esta carpeta, no solo el ejecutable.\n" +
                "Jugar → Continuar conserva el progreso permanente. Nueva partida pide confirmar su sustitución.\n");
            Debug.Log("PRESENTATION_BUILD_SUCCEEDED: " + folder);
        }
    }
}
