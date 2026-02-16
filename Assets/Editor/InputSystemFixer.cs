using UnityEngine;
using UnityEditor;

/// <summary>
/// Editor script untuk fix Input System settings
/// Run via menu: Tools/BUG OUT!/Fix Input System
/// </summary>
public class InputSystemFixer : EditorWindow
{
    [MenuItem("Tools/BUG OUT!/Fix Input System (Manual Guide)")]
    public static void ShowInputSystemGuide()
    {
        string guide = 
            "=== Fix Input System Conflict ===\n\n" +
            "Error: InvalidOperationException with Input System\n\n" +
            "SOLUTION:\n\n" +
            "1. Menu: Edit > Project Settings\n" +
            "2. Navigate to: Player > Other Settings\n" +
            "3. Scroll down to: Configuration\n" +
            "4. Find: Active Input Handling\n" +
            "5. Change to: Both\n" +
            "6. Click Apply\n" +
            "7. Unity will ask to restart → Click Yes\n\n" +
            "After restart:\n" +
            "- Load Homepage/Onboarding scene\n" +
            "- Test button clicks\n" +
            "- Should work without errors!\n\n" +
            "Why 'Both'?\n" +
            "- Supports Legacy Input (for UI)\n" +
            "- Supports New Input System (for Vuforia)\n" +
            "- Best compatibility";
        
        Debug.Log("[InputSystemFixer] " + guide);
        
        EditorUtility.DisplayDialog(
            "Fix Input System - Manual Steps",
            guide,
            "OK, I'll Do It"
        );
        
        // Open Project Settings
        SettingsService.OpenProjectSettings("Project/Player");
    }
    
    [MenuItem("Tools/BUG OUT!/Check Input System Status")]
    public static void CheckInputSystemStatus()
    {
        // Use SerializedObject to read Player Settings
        var playerSettings = Resources.FindObjectsOfTypeAll<PlayerSettings>();
        
        if (playerSettings.Length == 0)
        {
            EditorUtility.DisplayDialog(
                "Error",
                "Could not access Player Settings.\n\n" +
                "Please check manually:\n" +
                "Edit > Project Settings > Player > Other Settings > Active Input Handling",
                "OK"
            );
            return;
        }
        
        SerializedObject serializedObject = new SerializedObject(playerSettings[0]);
        SerializedProperty activeInputHandler = serializedObject.FindProperty("activeInputHandler");
        
        if (activeInputHandler == null)
        {
            EditorUtility.DisplayDialog(
                "Input System Status",
                "Could not detect Active Input Handling setting.\n\n" +
                "Please check manually:\n" +
                "Edit > Project Settings > Player > Other Settings\n\n" +
                "Look for 'Active Input Handling' and set to 'Both'",
                "OK"
            );
            return;
        }
        
        int currentValue = activeInputHandler.intValue;
        string currentMode = "";
        string recommendation = "";
        
        switch (currentValue)
        {
            case 0: // Input Manager (Legacy)
                currentMode = "Input Manager (Legacy Only)";
                recommendation = "✅ StandaloneInputModule will work!\n" +
                               "But New Input System won't work.";
                break;
            case 1: // Input System Package (New)
                currentMode = "Input System Package (New Only)";
                recommendation = "❌ StandaloneInputModule WON'T WORK!\n" +
                               "⚠️ Change to 'Both' to fix UI buttons!";
                break;
            case 2: // Both
                currentMode = "Both (Legacy + New)";
                recommendation = "✅ PERFECT! All input systems work!\n" +
                               "UI buttons should work correctly.";
                break;
            default:
                currentMode = "Unknown (" + currentValue + ")";
                recommendation = "⚠️ Unknown setting. Set to 'Both' for safety.";
                break;
        }
        
        string report = 
            "=== Input System Status ===\n\n" +
            $"Current Setting: {currentMode}\n\n" +
            $"{recommendation}\n\n" +
            "To change:\n" +
            "Edit > Project Settings > Player > Other Settings\n" +
            "Active Input Handling → Both";
        
        Debug.Log("[InputSystemFixer] " + report);
        
        EditorUtility.DisplayDialog(
            "Input System Status",
            report,
            "OK"
        );
    }
}
