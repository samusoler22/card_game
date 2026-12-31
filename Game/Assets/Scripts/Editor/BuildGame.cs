using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace CardGame.EditorTools
{
    /// <summary>Arma el juego para usarlo sin Unity. Queda en Game/Build, que no se sube al repositorio.</summary>
    public static class BuildGame
    {
        /// <summary>Scrap: Battle Arena, sin los dos puntos: Windows no los acepta en un archivo.</summary>
        private const string Name = "Scrap Battle Arena";

        [MenuItem("CardGame/Armar versión para Mac")]
        public static void Mac()
        {
            // Una sola aplicación para las Mac con chip Apple y con Intel.
            EditorUserBuildSettings.SetPlatformSettings("OSXUniversal", "Architecture", "x64ARM64");
            Build(BuildTarget.StandaloneOSX, "Build/Mac/" + Name + ".app");
        }

        [MenuItem("CardGame/Armar versión para Windows")]
        public static void Windows() => Build(BuildTarget.StandaloneWindows64, "Build/Windows/" + Name + ".exe");

        private static void Build(BuildTarget target, string path)
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, target))
            {
                Debug.LogError($"Falta el módulo de Unity para {target}. Se agrega desde Unity Hub > Installs > Add modules.");
                return;
            }
            // El nombre interno sigue siendo Duelo de Mechas y no se toca: el editor guarda mazos y colores según ese nombre, y cambiarlo los borra.
            var summary = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { "Assets/Scenes/Partida.unity" }, locationPathName = path, target = target }).summary;
            // Con un módulo recién instalado Unity puede avisar que salió bien sin haber creado nada.
            if (summary.result != BuildResult.Succeeded || !File.Exists(path) && !Directory.Exists(path))
                Debug.LogError($"No se pudo armar: {summary.result}, {summary.totalErrors} errores. Si acabás de instalar el módulo, reiniciá Unity.");
            else Debug.Log($"Listo: {path} ({summary.totalSize / 1048576} MB, {Math.Round(summary.totalTime.TotalSeconds)} s)");
        }
    }
}
