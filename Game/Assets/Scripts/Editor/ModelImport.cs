using UnityEditor;
using UnityEngine;

namespace CardGame.EditorTools
{
    /// <summary>Importa igual todos los modelos que vienen de Blender.</summary>
    public sealed class ModelImport : AssetPostprocessor
    {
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
