// Exports one selected session or non-mutating Edit Mode preview, always outside Assets.
using System;
using System.IO;
using EscapeTheOffice.Randomization.Unity;
using UnityEditor;
using UnityEngine;

namespace EscapeTheOffice.Randomization.Editor
{
    public static class RandomizationExportMenu
    {
        [MenuItem("Tools/Escape the Office/Randomization/Export Selected Session")]
        public static void ExportSelected()
        {
            var session = Selection.activeGameObject == null ? null :
                Selection.activeGameObject.GetComponent<GameSessionManager>();
            if (session == null)
            {
                EditorUtility.DisplayDialog("Randomization export", "Select the GameSession scene object.", "OK");
                return;
            }

            RunConfiguration config;
            ConfigurationValidationResult validation;
            string status, error;
            if (Application.isPlaying && session.IsReady)
            {
                config = session.CurrentConfiguration;
                validation = session.CurrentValidation;
                status = session.CurrentSeedStatus;
            }
            else if (!session.TryBuildPreview(out config, out validation, out status, out error))
            {
                EditorUtility.DisplayDialog("Export rejected", error, "OK");
                return;
            }

            string root = Directory.GetParent(Application.dataPath).FullName;
            string directory = Path.Combine(root, "Temp", "RandomizationExports");
            string destination = EditorUtility.SaveFilePanel("Export one seed", directory,
                "seed-" + config.Seed + ".json", "json");
            if (string.IsNullOrEmpty(destination)) return;
            string assets = Path.GetFullPath(Application.dataPath).TrimEnd(Path.DirectorySeparatorChar) +
                Path.DirectorySeparatorChar;
            string fullPath = Path.GetFullPath(destination);
            if (fullPath.StartsWith(assets, StringComparison.OrdinalIgnoreCase))
            {
                EditorUtility.DisplayDialog("Export rejected", "Choose a location outside Assets.", "OK");
                return;
            }

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
                var document = RunConfigurationExport.Create(config, validation, status);
                File.WriteAllText(fullPath, JsonUtility.ToJson(document, true));
                Debug.Log("Exported seed " + config.Seed + " outside Assets. Full solvability NotEvaluated.");
            }
            catch (Exception exception)
            {
                EditorUtility.DisplayDialog("Export failed", exception.Message, "OK");
            }
        }
    }
}
