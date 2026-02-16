using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Editor script untuk add scenes ke Build Settings
/// Run via menu: Tools/BUG OUT!/Add Scenes to Build Settings
/// </summary>
public class BuildSettingsHelper : EditorWindow
{
    [MenuItem("Tools/BUG OUT!/Add Scenes to Build Settings")]
    public static void AddScenesToBuildSettings()
    {
        Debug.Log("[BuildSettingsHelper] Adding scenes to Build Settings...");
        
        // Define scene paths in order
        string[] scenePaths = new string[]
        {
            "Assets/Scenes/SplashScreen.unity",
            "Assets/Scenes/Homepage.unity",
            "Assets/Scenes/Onboarding.unity",
            "Assets/Scenes/SampleScene.unity"  // AR Game Scene
        };
        
        // Get current build scenes
        List<EditorBuildSettingsScene> buildScenes = new List<EditorBuildSettingsScene>();
        
        // Add scenes
        int addedCount = 0;
        int skippedCount = 0;
        
        foreach (string scenePath in scenePaths)
        {
            // Check if scene exists
            if (!System.IO.File.Exists(scenePath))
            {
                Debug.LogWarning($"[BuildSettingsHelper] Scene not found: {scenePath}");
                skippedCount++;
                continue;
            }
            
            // Check if already in build settings
            bool alreadyExists = EditorBuildSettings.scenes.Any(s => s.path == scenePath);
            
            if (!alreadyExists)
            {
                buildScenes.Add(new EditorBuildSettingsScene(scenePath, true));
                Debug.Log($"[BuildSettingsHelper] ✅ Added: {scenePath}");
                addedCount++;
            }
            else
            {
                // Keep existing scene
                var existingScene = EditorBuildSettings.scenes.First(s => s.path == scenePath);
                buildScenes.Add(existingScene);
                Debug.Log($"[BuildSettingsHelper] ✓ Already exists: {scenePath}");
            }
        }
        
        // Update build settings
        EditorBuildSettings.scenes = buildScenes.ToArray();
        
        Debug.Log($"[BuildSettingsHelper] Complete! Added: {addedCount}, Skipped: {skippedCount}");
        
        // Show dialog
        EditorUtility.DisplayDialog(
            "Build Settings Updated",
            $"Scenes added to Build Settings!\n\n" +
            $"✅ Added: {addedCount}\n" +
            $"✓ Already exists: {buildScenes.Count - addedCount}\n" +
            $"⚠️ Skipped: {skippedCount}\n\n" +
            "Scene order:\n" +
            "0. SplashScreen\n" +
            "1. Homepage\n" +
            "2. Onboarding\n" +
            "3. SampleScene (AR Game)",
            "OK"
        );
    }
    
    [MenuItem("Tools/BUG OUT!/Show Build Settings")]
    public static void ShowBuildSettings()
    {
        Debug.Log("[BuildSettingsHelper] Current Build Settings:");
        
        if (EditorBuildSettings.scenes.Length == 0)
        {
            Debug.LogWarning("No scenes in Build Settings!");
            EditorUtility.DisplayDialog("Build Settings", "No scenes in Build Settings!", "OK");
            return;
        }
        
        string sceneList = "Scenes in Build Settings:\n\n";
        
        for (int i = 0; i < EditorBuildSettings.scenes.Length; i++)
        {
            var scene = EditorBuildSettings.scenes[i];
            string status = scene.enabled ? "✅" : "❌";
            sceneList += $"{i}. {status} {scene.path}\n";
            Debug.Log($"[BuildSettingsHelper] {i}. {status} {scene.path}");
        }
        
        EditorUtility.DisplayDialog("Build Settings", sceneList, "OK");
    }
}
