using System.Collections.Generic;
using CardGame.Core;
using CardGame.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;

namespace CardGame.EditorTools
{
    /// <summary>Crea los archivos que no conviene armar a mano: contenido, catálogo de arte y escena.</summary>
    public static class ProjectSetup
    {
        private const string ContentPath = "Assets/Data/Contenido.asset";
        public const string ModelsFolder = "Assets/Art/Models/";
        public const string CardsFolder = "Assets/Art/Cards/";
        private const string ArtPath = "Assets/Data/Arte.asset";
        public const string AudioFolder = "Assets/Audio/";
        private const string SoundsPath = "Assets/Data/Sonidos.asset";
        private const string DustPath = "Assets/Data/Polvo.mat";
        private const string LookPath = "Assets/Data/Imagen.asset";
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

        /// <summary>Suma al catálogo los modelos nuevos y los colores que falten, sin pisar los que ya se ajustaron.</summary>
        [MenuItem("CardGame/Actualizar catálogo de arte")]
        public static ArtSet UpdateArt()
        {
            var art = AssetDatabase.LoadAssetAtPath<ArtSet>(ArtPath);
            if (art == null)
            {
                art = ScriptableObject.CreateInstance<ArtSet>();
                AssetDatabase.CreateAsset(art, ArtPath);
            }
            art.Shader = Shader.Find("CardGame/Tonos");
            art.Models = new List<GameObject>();
            foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { ModelsFolder.TrimEnd('/') }))
                art.Models.Add(AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid)));
            art.Cards = new List<Texture2D>();
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { CardsFolder.TrimEnd('/') }))
                art.Cards.Add(AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(guid)));
            foreach (var (name, hex, glow) in new[]
            {
                ("Cuerpo", "D5DCE8", 0f), ("Oscuro", "2A3348", 0f), ("Metal", "75839B", 0f), ("Equipo", "FFFFFF", 0.12f), ("Luz", "FFFFFF", 2.6f),
                ("LuzRival", "FFFFFF", 2.6f), ("Plasma", "A06BFF", 2.8f), ("Chatarra", "F2B632", 1.3f), ("Blindaje", "B9A583", 0f),
                ("Linea", "3D7FB8", 0.55f), ("Piso", "22304A", 0f), ("Obstaculo", "55637F", 0f)
            })
            {
                if (art.PaintOf(name) != null) continue;
                ColorUtility.TryParseHtmlString("#" + hex, out var color);
                art.Paints.Add(new ArtSet.Paint { Name = name, Color = color, Glow = glow });
            }
            EditorUtility.SetDirty(art);
            AssetDatabase.SaveAssets();
            return art;
        }

        /// <summary>Asigna los archivos de Audio a cada momento por su nombre, sin pisar volúmenes ya ajustados.</summary>
        [MenuItem("CardGame/Actualizar catálogo de sonido")]
        public static SoundSet UpdateSounds()
        {
            var set = AssetDatabase.LoadAssetAtPath<SoundSet>(SoundsPath);
            if (set == null)
            {
                set = ScriptableObject.CreateInstance<SoundSet>();
                AssetDatabase.CreateAsset(set, SoundsPath);
            }
            var clips = new List<AudioClip>();
            foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { AudioFolder.TrimEnd('/') }))
                clips.Add(AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(guid)));
            clips.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
            foreach (Cue cue in System.Enum.GetValues(typeof(Cue)))
            {
                var effect = set.Of(cue);
                if (effect == null) set.Effects.Add(effect = new SoundSet.Effect { Cue = cue });
                effect.Name = cue.ToString();
                effect.Clips = clips.FindAll(clip => clip.name.StartsWith(cue + "_"));
            }
            foreach (Track track in System.Enum.GetValues(typeof(Track)))
            {
                if (track == Track.None) continue;
                var music = set.Of(track);
                if (music == null) set.Tracks.Add(music = new SoundSet.Music { Track = track });
                music.Name = track.ToString();
                music.Clip = clips.Find(clip => clip.name == track.ToString());
            }
            EditorUtility.SetDirty(set);
            AssetDatabase.SaveAssets();
            return set;
        }

        /// <summary>Brillo, contraste y viñeta. Se crea una vez y después se ajusta a mano.</summary>
        private static VolumeProfile Look()
        {
            var look = AssetDatabase.LoadAssetAtPath<VolumeProfile>(LookPath);
            if (look != null) return look;
            look = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(look, LookPath);
            var bloom = Effect<Bloom>(look);
            bloom.threshold.Override(1.05f);
            bloom.intensity.Override(0.7f);
            bloom.scatter.Override(0.6f);
            Effect<Tonemapping>(look).mode.Override(TonemappingMode.Neutral);
            var color = Effect<ColorAdjustments>(look);
            color.contrast.Override(8);
            color.saturation.Override(12);
            Effect<Vignette>(look).intensity.Override(0.22f);
            AssetDatabase.SaveAssets();
            return look;
        }

        /// <summary>Motas de luz que flotan alrededor de la mesa.</summary>
        private static void Dust()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(DustPath);
            if (material == null)
            {
                material = new Material(Shader.Find("CardGame/Tonos")) { color = Color.black };
                material.SetColor("_Emission", new Color(0.12f, 0.55f, 0.85f) * 1.4f);
                AssetDatabase.CreateAsset(material, DustPath);
            }
            var dust = new GameObject("Polvo").AddComponent<ParticleSystem>();
            dust.transform.position = new Vector3(0, 0.6f, 0);
            var main = dust.main;
            main.startLifetime = 9;
            main.startSpeed = 0;
            main.startSize = new ParticleSystem.MinMaxCurve(0.015f, 0.045f);
            main.prewarm = true;
            main.maxParticles = 160;
            var emission = dust.emission;
            emission.rateOverTime = 14;
            var shape = dust.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(15, 2.6f, 11);
            var velocity = dust.velocityOverLifetime;
            velocity.enabled = true;
            velocity.x = velocity.z = new ParticleSystem.MinMaxCurve(-0.05f, 0.05f);
            velocity.y = new ParticleSystem.MinMaxCurve(0.04f, 0.14f);
            var size = dust.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1, new AnimationCurve(new Keyframe(0, 0), new Keyframe(0.3f, 1), new Keyframe(0.7f, 1), new Keyframe(1, 0)));
            var renderer = dust.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Mesh;
            renderer.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
        }

        private static T Effect<T>(VolumeProfile profile) where T : VolumeComponent
        {
            var effect = profile.Add<T>();
            AssetDatabase.AddObjectToAsset(effect, profile);
            return effect;
        }

        [MenuItem("CardGame/Crear escena de partida")]
        public static void CreateScene()
        {
            var content = AssetDatabase.LoadAssetAtPath<ContentAsset>(ContentPath) ?? WriteContent();
            var art = UpdateArt();
            var panel = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelPath);
            if (panel == null)
            {
                panel = ScriptableObject.CreateInstance<PanelSettings>();
                AssetDatabase.CreateAsset(panel, PanelPath);
            }
            panel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(ThemePath);
            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(1920, 1080);
            // Nunca deja menos de 1920x1080 para la interfaz: en pantallas más anchas o más altas sobra lugar, no falta.
            panel.screenMatchMode = PanelScreenMatchMode.Expand;
            EditorUtility.SetDirty(panel);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Cámara").AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.gameObject.AddComponent<AudioListener>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Palette.Background;
            camera.fieldOfView = 38.5f;
            camera.transform.position = new Vector3(0, 12.4f, -10.6f);
            camera.transform.rotation = Quaternion.Euler(53.3f, 0, 0);

            var view = camera.GetUniversalAdditionalCameraData();
            view.renderPostProcessing = true;
            view.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            var volume = new GameObject("Imagen").AddComponent<Volume>();
            volume.sharedProfile = Look();

            var light = new GameObject("Luz").AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.95f, 0.87f);
            light.intensity = 1.05f;
            light.shadows = LightShadows.Soft;
            light.transform.rotation = Quaternion.Euler(50, -35, 0);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.5f, 0.6f);

            Dust();

            var document = new GameObject("Juego").AddComponent<UIDocument>();
            document.panelSettings = panel;
            var app = document.gameObject.AddComponent<GameApp>();
            app.Content = content;
            app.Art = art;
            app.Sounds = UpdateSounds();
            app.BodyFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Fonts/ChakraPetch-Medium.ttf");
            app.BoldFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Fonts/ChakraPetch-Bold.ttf");
            app.BoardCamera = camera;

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
        }
    }
}
