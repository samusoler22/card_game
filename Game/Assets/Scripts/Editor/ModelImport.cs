using UnityEditor;
using UnityEngine;

namespace CardGame.EditorTools
{
    /// <summary>Importa igual todos los modelos que vienen de Blender.</summary>
    public sealed class ModelImport : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(ProjectSetup.CardsFolder)) return;
            var importer = (TextureImporter)assetImporter;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.alphaSource = TextureImporterAlphaSource.None;
            importer.wrapMode = TextureWrapMode.Clamp;
            // Se muestran más chicas que el original: sin versiones reducidas, los bordes parpadean.
            importer.mipmapEnabled = true;
            importer.filterMode = FilterMode.Trilinear;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
        }

        private void OnPreprocessModel()
        {
            if (!assetPath.StartsWith(ProjectSetup.ModelsFolder)) return;
            var importer = (ModelImporter)assetImporter;
            importer.bakeAxisConversion = true;
            importer.importAnimation = importer.importCameras = importer.importLights = importer.importBlendShapes = false;
            importer.animationType = ModelImporterAnimationType.None;
            importer.importTangents = ModelImporterTangents.None;
            // Los colores salen del catálogo de arte; del archivo solo interesan los nombres.
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
        }
    }
}
