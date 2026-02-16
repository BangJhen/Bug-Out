using UnityEngine;
using UnityEditor;
using UnityEngine.EventSystems;

/// <summary>
/// Editor script untuk fix UI interaction issues
/// Run via menu: Tools/BUG OUT!/Fix UI Interaction
/// </summary>
public class UIInteractionFixer : EditorWindow
{
    [MenuItem("Tools/BUG OUT!/Fix UI Interaction")]
    public static void FixUIInteraction()
    {
        Debug.Log("[UIInteractionFixer] Fixing UI interaction issues...");
        
        int fixedCount = 0;
        
        // 1. Check for EventSystem
        EventSystem eventSystem = GameObject.FindObjectOfType<EventSystem>();
        
        if (eventSystem == null)
        {
            Debug.LogWarning("[UIInteractionFixer] EventSystem not found! Creating...");
            
            // Create EventSystem
            GameObject eventSystemGO = new GameObject("EventSystem");
            eventSystemGO.AddComponent<EventSystem>();
            eventSystemGO.AddComponent<StandaloneInputModule>();
            
            Debug.Log("[UIInteractionFixer] ✅ Created EventSystem");
            fixedCount++;
        }
        else
        {
            Debug.Log("[UIInteractionFixer] ✓ EventSystem already exists");
            
            // Check if has StandaloneInputModule
            if (eventSystem.GetComponent<StandaloneInputModule>() == null)
            {
                eventSystem.gameObject.AddComponent<StandaloneInputModule>();
                Debug.Log("[UIInteractionFixer] ✅ Added StandaloneInputModule");
                fixedCount++;
            }
        }
        
        // 2. Check Canvas components
        Canvas[] canvases = GameObject.FindObjectsOfType<Canvas>();
        
        foreach (Canvas canvas in canvases)
        {
            // Check GraphicRaycaster
            if (canvas.GetComponent<UnityEngine.UI.GraphicRaycaster>() == null)
            {
                canvas.gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();
                Debug.Log($"[UIInteractionFixer] ✅ Added GraphicRaycaster to {canvas.name}");
                fixedCount++;
            }
        }
        
        // 3. Mark scene dirty and save
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene()
        );
        
        Debug.Log($"[UIInteractionFixer] Complete! Fixed {fixedCount} issues");
        
        // Show dialog
        EditorUtility.DisplayDialog(
            "UI Interaction Fixed",
            $"Fixed {fixedCount} UI interaction issues!\n\n" +
            "✅ EventSystem created/verified\n" +
            "✅ StandaloneInputModule added\n" +
            "✅ GraphicRaycaster verified\n\n" +
            "Buttons should now be clickable!\n\n" +
            "Don't forget to SAVE the scene (Ctrl+S)!",
            "OK"
        );
    }
    
    [MenuItem("Tools/BUG OUT!/Diagnose UI Issues")]
    public static void DiagnoseUIIssues()
    {
        Debug.Log("[UIInteractionFixer] Diagnosing UI issues...");
        
        string report = "=== UI Diagnostic Report ===\n\n";
        
        // Check EventSystem
        EventSystem eventSystem = GameObject.FindObjectOfType<EventSystem>();
        if (eventSystem == null)
        {
            report += "❌ EventSystem: NOT FOUND (CRITICAL!)\n";
            report += "   → Fix: Create EventSystem GameObject\n\n";
        }
        else
        {
            report += "✅ EventSystem: Found\n";
            
            // Check StandaloneInputModule
            if (eventSystem.GetComponent<StandaloneInputModule>() == null)
            {
                report += "❌ StandaloneInputModule: NOT FOUND\n";
                report += "   → Fix: Add StandaloneInputModule component\n\n";
            }
            else
            {
                report += "✅ StandaloneInputModule: Found\n\n";
            }
        }
        
        // Check Canvases
        Canvas[] canvases = GameObject.FindObjectsOfType<Canvas>();
        report += $"Canvas Count: {canvases.Length}\n\n";
        
        foreach (Canvas canvas in canvases)
        {
            report += $"Canvas: {canvas.name}\n";
            report += $"  Render Mode: {canvas.renderMode}\n";
            
            // Check GraphicRaycaster
            if (canvas.GetComponent<UnityEngine.UI.GraphicRaycaster>() == null)
            {
                report += "  ❌ GraphicRaycaster: NOT FOUND\n";
                report += "     → Fix: Add GraphicRaycaster component\n";
            }
            else
            {
                report += "  ✅ GraphicRaycaster: Found\n";
            }
            
            // Check CanvasScaler
            if (canvas.GetComponent<UnityEngine.UI.CanvasScaler>() != null)
            {
                report += "  ✅ CanvasScaler: Found\n";
            }
            
            report += "\n";
        }
        
        // Check Buttons
        UnityEngine.UI.Button[] buttons = GameObject.FindObjectsOfType<UnityEngine.UI.Button>();
        report += $"Button Count: {buttons.Length}\n\n";
        
        foreach (UnityEngine.UI.Button button in buttons)
        {
            report += $"Button: {button.name}\n";
            report += $"  Interactable: {button.interactable}\n";
            report += $"  Raycast Target: {button.GetComponent<UnityEngine.UI.Image>()?.raycastTarget}\n";
            report += "\n";
        }
        
        Debug.Log(report);
        
        EditorUtility.DisplayDialog("UI Diagnostic Report", report, "OK");
    }
}
