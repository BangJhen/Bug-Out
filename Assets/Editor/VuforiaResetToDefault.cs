using UnityEngine;
using UnityEditor;
using Vuforia;

/// <summary>
/// Reset Image Target settings ke DEFAULT Vuforia configuration
/// Untuk marker dengan rating 5 stars, default settings biasanya lebih baik
/// Jalankan via menu: Tools > BUG OUT! > Reset to Default Settings
/// </summary>
public class VuforiaResetToDefault : EditorWindow
{
    [MenuItem("Tools/BUG OUT!/Reset to Default Settings")]
    public static void ResetToDefaultSettings()
    {
        Debug.Log("[VuforiaResetToDefault] Resetting all Image Targets to default settings...");
        
        // Find all Image Targets in scene
        ImageTargetBehaviour[] imageTargets = GameObject.FindObjectsOfType<ImageTargetBehaviour>();
        
        if (imageTargets.Length == 0)
        {
            Debug.LogWarning("[VuforiaResetToDefault] No Image Targets found in scene!");
            EditorUtility.DisplayDialog("No Image Targets", "No Image Targets found in the scene.", "OK");
            return;
        }
        
        int resetCount = 0;
        
        foreach (var imageTarget in imageTargets)
        {
            SerializedObject so = new SerializedObject(imageTarget);
            
            // 1. Reset Motion Hint to DEFAULT (0)
            SerializedProperty motionHintProp = so.FindProperty("mMotionHint");
            if (motionHintProp != null)
            {
                motionHintProp.intValue = 0; // 0 = DEFAULT
                Debug.Log($"[VuforiaResetToDefault] Reset Motion Hint to DEFAULT for {imageTarget.name}");
            }
            
            // 2. Reset Tracking Optimization to DEFAULT (0)
            SerializedProperty trackingOptProp = so.FindProperty("mTrackingOptimization");
            if (trackingOptProp != null)
            {
                trackingOptProp.intValue = 0; // 0 = DEFAULT
                Debug.Log($"[VuforiaResetToDefault] Reset Tracking Optimization to DEFAULT for {imageTarget.name}");
            }
            
            // 3. Keep physical size as-is (don't change)
            // Physical size should match actual printed card size
            
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(imageTarget);
            resetCount++;
            
            Debug.Log($"[VuforiaResetToDefault] ✅ Reset {imageTarget.name} to default settings");
        }
        
        // Save changes
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene()
        );
        
        Debug.Log($"[VuforiaResetToDefault] Reset complete! {resetCount} Image Targets reset to default.");
        
        EditorUtility.DisplayDialog(
            "Reset Complete",
            $"Successfully reset {resetCount} Image Targets to default settings!\n\n" +
            "Changes:\n" +
            "• Motion Hint: DEFAULT (auto-detect best mode)\n" +
            "• Tracking Optimization: DEFAULT (balanced)\n\n" +
            "For 5-star markers, default settings usually work best!\n\n" +
            "Recommendations:\n" +
            "• Use good lighting\n" +
            "• Keep camera steady\n" +
            "• Distance: 20-40cm from camera\n" +
            "• Test in Play mode or build APK",
            "OK"
        );
    }
    
    [MenuItem("Tools/BUG OUT!/Configure for 5-Star Markers")]
    public static void ConfigureFor5StarMarkers()
    {
        Debug.Log("[VuforiaResetToDefault] Configuring for 5-star markers (minimal optimization)...");
        
        ImageTargetBehaviour[] imageTargets = GameObject.FindObjectsOfType<ImageTargetBehaviour>();
        
        if (imageTargets.Length == 0)
        {
            Debug.LogWarning("[VuforiaResetToDefault] No Image Targets found!");
            return;
        }
        
        int configuredCount = 0;
        
        foreach (var imageTarget in imageTargets)
        {
            SerializedObject so = new SerializedObject(imageTarget);
            
            // For 5-star markers, use DEFAULT for everything
            // Vuforia's auto-detection works best for high-quality markers
            
            SerializedProperty motionHintProp = so.FindProperty("mMotionHint");
            if (motionHintProp != null)
            {
                motionHintProp.intValue = 0; // DEFAULT
            }
            
            SerializedProperty trackingOptProp = so.FindProperty("mTrackingOptimization");
            if (trackingOptProp != null)
            {
                trackingOptProp.intValue = 0; // DEFAULT
            }
            
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(imageTarget);
            configuredCount++;
        }
        
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene()
        );
        
        Debug.Log($"[VuforiaResetToDefault] ✅ Configured {configuredCount} targets for 5-star markers");
        
        EditorUtility.DisplayDialog(
            "Configuration Complete",
            $"Configured {configuredCount} Image Targets for 5-star markers!\n\n" +
            "Settings optimized for high-quality markers:\n" +
            "• Motion Hint: DEFAULT (auto)\n" +
            "• Tracking Optimization: DEFAULT (balanced)\n\n" +
            "This configuration works best for markers with 5-star rating.",
            "OK"
        );
    }
}
