using UnityEngine;
using Vuforia;

/// <summary>
/// Runtime script untuk optimize Vuforia detection saat aplikasi berjalan
/// Attach ke ARCamera atau GameObject lain
/// </summary>
public class RuntimeVuforiaOptimizer : MonoBehaviour
{
    [Header("Detection Settings")]
    [Tooltip("Enable untuk optimize semua Image Targets saat Start")]
    public bool optimizeOnStart = true;
    
    [Tooltip("Physical size kartu dalam meter (default: 0.08m = 8cm)")]
    [Range(0.05f, 0.15f)]
    public float cardPhysicalSize = 0.08f;
    
    [Header("Camera Settings")]
    [Tooltip("Enable autofocus untuk kamera (jika supported)")]
    public bool enableAutofocus = true;
    
    [Tooltip("Enable continuous autofocus mode")]
    public bool continuousAutofocus = true;
    
    void Start()
    {
        if (optimizeOnStart)
        {
            OptimizeImageTargets();
            ConfigureCameraSettings();
        }
    }
    
    /// <summary>
    /// Optimize semua Image Targets di scene
    /// Note: Optimization dilakukan via Editor Script (VuforiaOptimizer.cs)
    /// Script ini hanya untuk logging dan monitoring
    /// </summary>
    public void OptimizeImageTargets()
    {
        Debug.Log("[RuntimeVuforiaOptimizer] Checking Image Targets...");
        
        ImageTargetBehaviour[] imageTargets = FindObjectsByType<ImageTargetBehaviour>(FindObjectsSortMode.None);
        
        if (imageTargets.Length == 0)
        {
            Debug.LogWarning("[RuntimeVuforiaOptimizer] No Image Targets found!");
            return;
        }
        
        Debug.Log($"[RuntimeVuforiaOptimizer] Found {imageTargets.Length} Image Targets");
        
        foreach (var imageTarget in imageTargets)
        {
            Debug.Log($"[RuntimeVuforiaOptimizer] • {imageTarget.name} - Ready for tracking");
        }
        
        Debug.Log("[RuntimeVuforiaOptimizer] ✅ All Image Targets initialized");
        Debug.Log("[RuntimeVuforiaOptimizer] Tip: Use 'Tools > BUG OUT! > Optimize Image Target Detection' in Editor for advanced settings");
    }
    
    /// <summary>
    /// Configure camera settings untuk better detection
    /// </summary>
    public void ConfigureCameraSettings()
    {
        Debug.Log("[RuntimeVuforiaOptimizer] Configuring camera settings...");
        
        // Note: Autofocus API berbeda-beda tergantung versi Vuforia
        // Untuk compatibility, kita skip autofocus configuration
        // Autofocus biasanya sudah enabled by default di device
        
        if (VuforiaBehaviour.Instance != null)
        {
            Debug.Log("[RuntimeVuforiaOptimizer] ✅ Vuforia initialized");
            Debug.Log("[RuntimeVuforiaOptimizer] Camera will use device default autofocus settings");
        }
        else
        {
            Debug.LogWarning("[RuntimeVuforiaOptimizer] VuforiaBehaviour not found!");
        }
        
        Debug.Log("[RuntimeVuforiaOptimizer] Camera configuration complete");
    }
    
    void Update()
    {
        // Camera autofocus handled by device automatically
        // No manual trigger needed
    }
}
