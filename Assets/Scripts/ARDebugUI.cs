using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Script untuk debugging dan monitoring AR tracking
/// Menampilkan FPS, tracking status, dan detected cards
/// </summary>
public class ARDebugUI : MonoBehaviour
{
    [Header("UI References")]
    public Text fpsText;
    public Text trackingStatusText;
    public Text detectedCardsText;
    public GameObject debugPanel;
    
    [Header("Settings")]
    [Tooltip("Update interval untuk FPS (dalam detik)")]
    public float fpsUpdateInterval = 0.5f;
    
    [Tooltip("Toggle debug panel dengan keyboard")]
    public KeyCode toggleKey = KeyCode.D;
    
    // Private variables
    private float fpsTimer = 0f;
    private int frameCount = 0;
    private float currentFPS = 0f;
    
    void Start()
    {
        // Hide debug panel by default
        if (debugPanel != null)
        {
            debugPanel.SetActive(false);
        }
    }
    
    void Update()
    {
        // Toggle debug panel - compatible dengan Input System baru
        #if ENABLE_INPUT_SYSTEM
        if (UnityEngine.InputSystem.Keyboard.current != null && 
            UnityEngine.InputSystem.Keyboard.current.dKey.wasPressedThisFrame)
        {
            ToggleDebugPanel();
        }
        #else
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleDebugPanel();
        }
        #endif
        
        // Update FPS
        UpdateFPS();
        
        // Update tracking info
        UpdateTrackingInfo();
    }

    
    /// <summary>
    /// Calculate and display FPS
    /// </summary>
    private void UpdateFPS()
    {
        fpsTimer += Time.deltaTime;
        frameCount++;
        
        if (fpsTimer >= fpsUpdateInterval)
        {
            currentFPS = frameCount / fpsTimer;
            frameCount = 0;
            fpsTimer = 0f;
            
            if (fpsText != null)
            {
                fpsText.text = $"FPS: {currentFPS:F1}";
                
                // Color code based on performance
                if (currentFPS >= 30f)
                {
                    fpsText.color = Color.green;
                }
                else if (currentFPS >= 20f)
                {
                    fpsText.color = Color.yellow;
                }
                else
                {
                    fpsText.color = Color.red;
                }
            }
        }
    }
    
    /// <summary>
    /// Update tracking status and detected cards info
    /// </summary>
    private void UpdateTrackingInfo()
    {
        // Find all VuforiaCardTracker in scene
        VuforiaCardTracker[] trackers = FindObjectsOfType<VuforiaCardTracker>();
        
        int trackingCount = 0;
        string detectedCards = "Detected Cards:\n";
        
        foreach (var tracker in trackers)
        {
            if (tracker.IsTracking())
            {
                trackingCount++;
                detectedCards += $"• {tracker.cardName} ({tracker.cardType})\n";
            }
        }
        
        // Update tracking status text
        if (trackingStatusText != null)
        {
            trackingStatusText.text = $"Tracking: {trackingCount} cards";
            
            // Color code
            if (trackingCount > 0)
            {
                trackingStatusText.color = Color.green;
            }
            else
            {
                trackingStatusText.color = Color.gray;
            }
        }
        
        // Update detected cards text
        if (detectedCardsText != null)
        {
            if (trackingCount == 0)
            {
                detectedCardsText.text = "No cards detected";
                detectedCardsText.color = Color.gray;
            }
            else
            {
                detectedCardsText.text = detectedCards;
                detectedCardsText.color = Color.white;
            }
        }
    }
    
    /// <summary>
    /// Toggle debug panel visibility
    /// </summary>
    public void ToggleDebugPanel()
    {
        if (debugPanel != null)
        {
            debugPanel.SetActive(!debugPanel.activeSelf);
            Debug.Log($"[ARDebugUI] Debug panel: {(debugPanel.activeSelf ? "ON" : "OFF")}");
        }
    }
    
    /// <summary>
    /// Show debug panel
    /// </summary>
    public void ShowDebugPanel()
    {
        if (debugPanel != null)
        {
            debugPanel.SetActive(true);
        }
    }
    
    /// <summary>
    /// Hide debug panel
    /// </summary>
    public void HideDebugPanel()
    {
        if (debugPanel != null)
        {
            debugPanel.SetActive(false);
        }
    }
}
