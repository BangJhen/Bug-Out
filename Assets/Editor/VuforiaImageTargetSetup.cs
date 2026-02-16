using UnityEngine;
using UnityEditor;
using Vuforia;

/// <summary>
/// Editor script untuk setup Image Targets untuk kartu BUG OUT!
/// Jalankan via menu: Tools > BUG OUT! > Setup All Image Targets
/// </summary>
public class VuforiaImageTargetSetup : EditorWindow
{
    [MenuItem("Tools/BUG OUT!/Setup All Image Targets")]
    public static void SetupAllImageTargets()
    {
        // Data untuk setiap kartu
        CardData[] cards = new CardData[]
        {
            new CardData("Jump Card", "jump-card", "Jump", VuforiaCardTracker.CardType.Command),
            new CardData("Left Card", "left-card", "Left", VuforiaCardTracker.CardType.Command),
            new CardData("Right Card", "right-card", "Right", VuforiaCardTracker.CardType.Command),
            new CardData("Loop Card", "loop-card", "Loop 2x", VuforiaCardTracker.CardType.Logic),
            new CardData("Function Card", "function-card", "Function", VuforiaCardTracker.CardType.Logic),
            new CardData("If_Wall Card", "if-wall-card", "If_Wall", VuforiaCardTracker.CardType.Logic),
            new CardData("Lag Card", "lag-card", "Lag", VuforiaCardTracker.CardType.Glitch),
            new CardData("Swap Card", "swap-card", "Swap", VuforiaCardTracker.CardType.Glitch),
            new CardData("404 Error Card", "404-error-card", "404 Error", VuforiaCardTracker.CardType.Glitch)
        };
        
        // Load prefab untuk 3D models
        GameObject chipPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/3Ds/Chip 3D Character - Bug Out.prefab");
        GameObject glitchPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/3Ds/Glitch 3D Character - Bug Out.glb");
        
        if (chipPrefab == null)
        {
            Debug.LogError("[VuforiaImageTargetSetup] Chip prefab not found at Assets/3Ds/Chip 3D Character - Bug Out.prefab");
            return;
        }
        
        int successCount = 0;
        int failCount = 0;
        
        foreach (var cardData in cards)
        {
            GameObject cardGO = GameObject.Find(cardData.gameObjectName);
            
            if (cardGO == null)
            {
                Debug.LogWarning($"[VuforiaImageTargetSetup] GameObject '{cardData.gameObjectName}' not found in scene. Skipping...");
                failCount++;
                continue;
            }
            
            // Add ImageTargetBehaviour jika belum ada
            ImageTargetBehaviour imageTarget = cardGO.GetComponent<ImageTargetBehaviour>();
            if (imageTarget == null)
            {
                imageTarget = cardGO.AddComponent<ImageTargetBehaviour>();
                Debug.Log($"[VuforiaImageTargetSetup] Added ImageTargetBehaviour to {cardData.gameObjectName}");
            }
            
            // Set target name (harus match dengan nama di Vuforia database)
            SerializedObject so = new SerializedObject(imageTarget);
            SerializedProperty targetNameProp = so.FindProperty("mTrackableName");
            if (targetNameProp != null)
            {
                targetNameProp.stringValue = cardData.targetName;
                so.ApplyModifiedProperties();
                Debug.Log($"[VuforiaImageTargetSetup] Set target name to '{cardData.targetName}' for {cardData.gameObjectName}");
            }
            
            // Add DefaultObserverEventHandler jika belum ada
            DefaultObserverEventHandler eventHandler = cardGO.GetComponent<DefaultObserverEventHandler>();
            if (eventHandler == null)
            {
                eventHandler = cardGO.AddComponent<DefaultObserverEventHandler>();
                Debug.Log($"[VuforiaImageTargetSetup] Added DefaultObserverEventHandler to {cardData.gameObjectName}");
            }
            
            // Add VuforiaCardTracker jika belum ada
            VuforiaCardTracker tracker = cardGO.GetComponent<VuforiaCardTracker>();
            if (tracker == null)
            {
                tracker = cardGO.AddComponent<VuforiaCardTracker>();
                Debug.Log($"[VuforiaImageTargetSetup] Added VuforiaCardTracker to {cardData.gameObjectName}");
            }
            
            // Configure VuforiaCardTracker
            tracker.cardName = cardData.cardName;
            tracker.cardType = cardData.cardType;
            
            // Assign model prefab based on card type
            if (cardData.cardType == VuforiaCardTracker.CardType.Glitch && glitchPrefab != null)
            {
                tracker.modelPrefab = glitchPrefab;
            }
            else
            {
                tracker.modelPrefab = chipPrefab;
            }
            
            tracker.modelOffset = new Vector3(0, 0.05f, 0);
            tracker.modelScale = 0.1f;
            
            EditorUtility.SetDirty(cardGO);
            successCount++;
            
            Debug.Log($"[VuforiaImageTargetSetup] ✅ Successfully configured {cardData.gameObjectName}");
        }
        
        Debug.Log($"[VuforiaImageTargetSetup] Setup complete! Success: {successCount}, Failed: {failCount}");
        
        if (successCount > 0)
        {
            EditorUtility.DisplayDialog(
                "Setup Complete", 
                $"Successfully configured {successCount} Image Targets!\n\nFailed: {failCount}\n\nCheck Console for details.", 
                "OK"
            );
        }
    }
    
    // Helper class untuk data kartu
    private class CardData
    {
        public string gameObjectName;
        public string targetName;
        public string cardName;
        public VuforiaCardTracker.CardType cardType;
        
        public CardData(string goName, string target, string card, VuforiaCardTracker.CardType type)
        {
            gameObjectName = goName;
            targetName = target;
            cardName = card;
            cardType = type;
        }
    }
}
