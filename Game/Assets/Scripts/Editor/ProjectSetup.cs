using CardGame.Core;
using CardGame.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace CardGame.EditorTools
{
    /// <summary>Crea los archivos que no conviene armar a mano: contenido, material y escena.</summary>
    public static class ProjectSetup
    {
        private const string ContentPath = "Assets/Data/Contenido.asset";
        private const string MaterialPath = "Assets/Data/Gris.mat";
        private const string ThemePath = "Assets/Data/Tema.tss";
        private const string PanelPath = "Assets/Data/Interfaz.asset";
        private const string ScenePath = "Assets/Scenes/Partida.unity";

        [MenuItem("CardGame/Volver a los números originales")]
        public static void ResetContent()
        {
            if (!EditorUtility.DisplayDialog("Contenido", "Se pierden los números que hayas cambiado en Contenido.asset.", "Reemplazar", "Cancelar")) return;
            WriteContent();
        }

        private static ContentAsset WriteContent()
        {
            var asset = AssetDatabase.LoadAssetAtPath<ContentAsset>(ContentPath);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<ContentAsset>();
                AssetDatabase.CreateAsset(asset, ContentPath);
            }
            asset.CopyFrom(Catalog.Default());
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
            return asset;
        }

        [MenuItem("CardGame/Crear escena de partida")]
        public static void CreateScene()
        {
            var content = AssetDatabase.LoadAssetAtPath<ContentAsset>(ContentPath) ?? WriteContent();
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                material.SetFloat("_Smoothness", 0.2f);
                AssetDatabase.CreateAsset(material, MaterialPath);
            }
            var panel = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelPath);
            if (panel == null)
            {
                panel = ScriptableObject.CreateInstance<PanelSettings>();
                AssetDatabase.CreateAsset(panel, PanelPath);
            }
            panel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(ThemePath);
            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(1920, 1080);
            panel.match = 0.5f;
            EditorUtility.SetDirty(panel);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Cámara").AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.gameObject.AddComponent<AudioListener>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Palette.Background;
            camera.fieldOfView = 36;
            camera.transform.position = new Vector3(0, 12.4f, -10.6f);
            camera.transform.rotation = Quaternion.Euler(54, 0, 0);

            var light = new GameObject("Luz").AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.6f;
            light.shadows = LightShadows.Soft;
            light.transform.rotation = Quaternion.Euler(50, -35, 0);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.5f, 0.6f);

            var document = new GameObject("Juego").AddComponent<UIDocument>();
            document.panelSettings = panel;
            var app = document.gameObject.AddComponent<GameApp>();
            app.Content = content;
            app.UnitMaterial = material;
            app.BoardCamera = camera;

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
        }
    }
}
