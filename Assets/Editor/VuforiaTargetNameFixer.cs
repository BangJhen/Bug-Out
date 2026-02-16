using UnityEngine;
using UnityEditor;
using Vuforia;

/// <summary>
/// Editor script untuk fix target names agar match dengan Vuforia database
/// Jalankan via menu: Tools > BUG OUT! > Fix Target Names
/// </summary>
public class VuforiaTargetNameFixer : EditorWindow
{
    [MenuItem("Tools/BUG OUT!/Fix Target Names")]
    public static void FixTargetNames()
    {
        Debug.Log("[VuforiaTargetNameFixer] Fixing target names to match database...");
        
        // Mapping: GameObject name -> Correct target name dari database
        var targetNameMapping = new System.Collections.Generic.Dictionary<string, string>()
        {
            { "Move Card", "move-card" },
            { "Jump Card", "jump-card" },
            { "Left Card", "left-card" },
            { "Right Card", "right-card" },
            { "Loop Card", "loop2x-card" },  // FIX: database uses "loop2x-card"
            { "Function Card", "function-card" },
            { "If_Wall Card", "if_wall-card" },  // FIX: database uses "if_wall-card" (underscore)
            { "Lag Card", "lag-card" },
            { "Swap Card", "swap-card" },
            { "404 Error Card", "404error-card" }  // FIX: database uses "404error-card" (no space/dash)
        };
        
        int fixedCount = 0;
        int notFoundCount = 0;
        
        foreach (var mapping in targetNameMapping)
        {
            string gameObjectName = mapping.Key;
            string correctTargetName = mapping.Value;
            
            GameObject cardGO = GameObject.Find(gameObjectName);
            
            if (cardGO == null)
            {
                Debug.LogWarning($"[VuforiaTargetNameFixer] GameObject '{gameObjectName}' not found. Skipping...");
                notFoundCount++;
                continue;
            }
            
            ImageTargetBehaviour imageTarget = cardGO.GetComponent<ImageTargetBehaviour>();
            
            if (imageTarget == null)
            {
                Debug.LogWarning($"[VuforiaTargetNameFixer] ImageTargetBehaviour not found on '{gameObjectName}'. Skipping...");
                notFoundCount++;
                continue;
            }
            
            // Get current target name
            SerializedObject so = new SerializedObject(imageTarget);
            SerializedProperty targetNameProp = so.FindProperty("mTrackableName");
            
            if (targetNameProp != null)
            {
                string currentName = targetNameProp.stringValue;
                
                if (currentName != correctTargetName)
                {
                    targetNameProp.stringValue = correctTargetName;
                    so.ApplyModifiedProperties();
                    
                    Debug.Log($"[VuforiaTargetNameFixer] ✅ Fixed '{gameObjectName}': '{currentName}' → '{correctTargetName}'");
                    fixedCount++;
                }
                else
                {
                    Debug.Log($"[VuforiaTargetNameFixer] ✓ '{gameObjectName}' already correct: '{correctTargetName}'");
                }
            }
            
            EditorUtility.SetDirty(cardGO);
        }
        
        // Save changes
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene()
        );
        
        Debug.Log($"[VuforiaTargetNameFixer] Complete! Fixed: {fixedCount}, Not Found: {notFoundCount}");
        
        EditorUtility.DisplayDialog(
            "Target Names Fixed",
            $"Successfully fixed {fixedCount} target names!\n\n" +
            $"Not found: {notFoundCount}\n\n" +
            "Target names now match Vuforia database:\n" +
            "• loop2x-card (was loop-card)\n" +
            "• if_wall-card (was if-wall-card)\n" +
            "• 404error-card (was 404-error-card)\n\n" +
            "Please test marker detection again!",
            "OK"
        );
    }
}
