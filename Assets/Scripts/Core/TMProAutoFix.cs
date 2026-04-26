using UnityEngine;
using TMPro;

#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEditor;
#endif

namespace ShatteredLight.Core
{
    /// <summary>
    /// Ensures TextMeshPro has a default font assigned to prevent mesh generation errors.
    /// </summary>
    public static class TMProAutoFix
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void EnsureRuntimeDefaultFont()
        {
            EnsureDefaultFontAssigned();
        }

#if UNITY_EDITOR
        [InitializeOnLoadMethod]
        private static void EnsureEditorDefaultFont()
        {
            // Delay call so editor resources/package assets are fully available.
            EditorApplication.delayCall += EnsureDefaultFontAssigned;
        }
#endif

        private static void EnsureDefaultFontAssigned()
        {
            var settings = TMP_Settings.instance;

#if UNITY_EDITOR
            // If TMP settings are missing, attempt to import essentials via reflection.
            if (settings == null)
            {
                TryImportTmpEssentials();
                settings = TMP_Settings.instance;
            }
#endif

            if (settings == null || TMP_Settings.defaultFontAsset != null)
                return;

            TMP_FontAsset font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");

#if UNITY_EDITOR
            if (font == null)
            {
                font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                    "Packages/com.unity.textmeshpro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            }

            if (font == null)
            {
                font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                    "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            }
#endif

            if (font == null)
                return;

            TMP_Settings.defaultFontAsset = font;

#if UNITY_EDITOR
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssets();
#endif
        }

#if UNITY_EDITOR
        private static void TryImportTmpEssentials()
        {
            try
            {
                Type importerType = Type.GetType(
                    "TMPro.EditorUtilities.TMP_PackageResourceImporter, Unity.TextMeshPro.Editor");
                MethodInfo importMethod = importerType?.GetMethod(
                    "ImportProjectResources", BindingFlags.Public | BindingFlags.Static);
                importMethod?.Invoke(null, null);
            }
            catch
            {
                // Intentionally ignore: project may already be configured without importer.
            }
        }
#endif
    }
}
