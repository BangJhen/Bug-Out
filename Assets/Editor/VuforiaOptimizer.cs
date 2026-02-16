using UnityEngine;
using UnityEditor;
using Vuforia;

/// <summary>
/// Editor script untuk optimize Vuforia Image Target settings
/// Meningkatkan sensitivitas deteksi marker
/// Jalankan via menu: Tools > BUG OUT! > Optimize Image Target Detection
/// </summary>
public class VuforiaOptimizer : EditorWindow
{
    [MenuItem("Tools/BUG OUT!/Optimize Image Target Detection")]
    public static void OptimizeImageTargets()
    {
        Debug.Log("[VuforiaOptimizer] Starting optimization...");
        
        // Find all Image Targets in scene
        ImageTargetBehaviour[] imageTargets = GameObject.FindObjectsOfType<ImageTargetBehaviour>();
        
        if (imageTargets.Length == 0)
        {
            Debug.LogWarning("[VuforiaOptimizer] No Image Targets found in scene!");
            EditorUtility.DisplayDialog("No Image Targets", "No Image Targets found in the scene.", "OK");
            return;
        }
        
        int optimizedCount = 0;
        
        foreach (var imageTarget in imageTargets)
        {
            // 1. Set Motion Hint to ADAPTIVE (best for moving targets)
            SerializedObject so = new SerializedObject(imageTarget);
            SerializedProperty motionHintProp = so.FindProperty("mMotionHint");
            if (motionHintProp != null)
            {
                motionHintProp.intValue = 1; // 1 = ADAPTIVE
                Debug.Log($"[VuforiaOptimizer] Set Motion Hint to ADAPTIVE for {imageTarget.name}");
            }
            
            // 2. Set Tracking Optimization to DETECTION (prioritize detection over tracking)
            SerializedProperty trackingOptProp = so.FindProperty("mTrackingOptimization");
            if (trackingOptProp != null)
            {
                trackingOptProp.intValue = 1; // 1 = DETECTION
                Debug.Log($"[VuforiaOptimizer] Set Tracking Optimization to DETECTION for {imageTarget.name}");
            }
            
            so.ApplyModifiedProperties();
            
            // 3. Increase physical size (larger targets are easier to detect)
            // Default Vuforia size is very small (0.005-0.008m), increase to realistic card size
            SerializedProperty widthProp = so.FindProperty("mWidth");
            if (widthProp != null && widthProp.floatValue < 0.05f)
            {
                widthProp.floatValue = 0.08f; // 8cm width (realistic card size)
                so.ApplyModifiedProperties();
                Debug.Log($"[VuforiaOptimizer] Increased physical size to 8cm for {imageTarget.name}");
            }
            
            EditorUtility.SetDirty(imageTarget);
            optimizedCount++;
            
            Debug.Log($"[VuforiaOptimizer] ✅ Optimized {imageTarget.name}");
        }
        
        // Save changes
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene()
        );
        
        Debug.Log($"[VuforiaOptimizer] Optimization complete! Optimized {optimizedCount} Image Targets.");
        
        EditorUtility.DisplayDialog(
            "Optimization Complete",
            $"Successfully optimized {optimizedCount} Image Targets!\n\n" +
            "Changes:\n" +
            "• Motion Hint: ADAPTIVE\n" +
            "• Tracking Optimization: DETECTION\n" +
            "• Physical Size: 8cm (realistic card size)\n\n" +
            "Recommendations:\n" +
            "• Use good lighting when scanning\n" +
            "• Print cards at 300 DPI or higher\n" +
            "• Avoid glossy paper (use matte)\n" +
            "• Keep camera steady during detection",
            "OK"
        );
    }
    
    [MenuItem("Tools/BUG OUT!/Configure Camera Settings")]
    public static void ConfigureCameraSettings()
    {
        Debug.Log("[VuforiaOptimizer] Configuring camera settings...");
        
        // Find AR Camera
        VuforiaBehaviour vuforiaBehaviour = GameObject.FindObjectOfType<VuforiaBehaviour>();
        
        if (vuforiaBehaviour == null)
        {
            Debug.LogError("[VuforiaOptimizer] VuforiaBehaviour not found! Make sure you have an AR Camera in the scene.");
            EditorUtility.DisplayDialog("Error", "AR Camera with VuforiaBehaviour not found in scene!", "OK");
            return;
        }
        
        Camera camera = vuforiaBehaviour.GetComponent<Camera>();
        
        if (camera != null)
        {
            // Optimize camera settings for better detection
            camera.farClipPlane = 1000f; // Increase far clip plane
            camera.nearClipPlane = 0.05f; // Decrease near clip plane for close-up detection
            
            Debug.Log("[VuforiaOptimizer] Camera clip planes optimized");
        }
        
        // Configure Vuforia camera settings via SerializedObject
        SerializedObject so = new SerializedObject(vuforiaBehaviour);
        so.ApplyModifiedProperties();
        
        EditorUtility.SetDirty(vuforiaBehaviour);
        
        Debug.Log("[VuforiaOptimizer] ✅ Camera settings configured");
        
        EditorUtility.DisplayDialog(
            "Camera Settings Configured",
            "Camera settings have been optimized for better marker detection!\n\n" +
            "Changes:\n" +
            "• Near Clip Plane: 0.05m (closer detection)\n" +
            "• Far Clip Plane: 1000m (farther detection)\n\n" +
            "Next Steps:\n" +
            "1. Check Vuforia Configuration (Window > Vuforia Configuration)\n" +
            "2. Set Camera Device Mode to MODE_OPTIMIZE_SPEED\n" +
            "3. Enable Extended Tracking if needed",
            "OK"
        );
    }
}
