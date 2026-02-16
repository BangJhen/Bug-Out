using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

/// <summary>
/// Editor script untuk setup UI untuk CardSequenceValidator dan ARDebugUI
/// Jalankan via menu: Tools > BUG OUT! > Setup UI Canvas
/// </summary>
public class UICanvasSetup : EditorWindow
{
    [MenuItem("Tools/BUG OUT!/Setup UI Canvas")]
    public static void SetupUICanvas()
    {
        // Find atau create Canvas
        Canvas canvas = GameObject.FindObjectOfType<Canvas>();
        GameObject canvasGO;
        
        if (canvas == null)
        {
            canvasGO = new GameObject("Canvas");
            canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.AddComponent<CanvasScaler>();
            canvasGO.AddComponent<GraphicRaycaster>();
            
            Debug.Log("[UICanvasSetup] Created new Canvas");
        }
        else
        {
            canvasGO = canvas.gameObject;
            Debug.Log("[UICanvasSetup] Using existing Canvas");
        }
        
        // Create GameManager GameObject
        GameObject gameManager = new GameObject("GameManager");
        CardSequenceValidator validator = gameManager.AddComponent<CardSequenceValidator>();
        ARDebugUI debugUI = gameManager.AddComponent<ARDebugUI>();
        
        Debug.Log("[UICanvasSetup] Created GameManager with CardSequenceValidator and ARDebugUI");
        
        // Create Validator UI Panel
        GameObject validatorPanel = CreatePanel(canvasGO.transform, "ValidatorPanel", new Vector2(300, 150), new Vector2(10, -10));
        
        // Sequence Text
        GameObject sequenceTextGO = CreateText(validatorPanel.transform, "SequenceText", "Sequence: No cards detected", 18, TextAnchor.UpperLeft);
        RectTransform sequenceRT = sequenceTextGO.GetComponent<RectTransform>();
        sequenceRT.anchoredPosition = new Vector2(10, -10);
        sequenceRT.sizeDelta = new Vector2(280, 60);
        
        // RAM Usage Text
        GameObject ramTextGO = CreateText(validatorPanel.transform, "RAMText", "RAM: 0/10", 20, TextAnchor.MiddleLeft);
        RectTransform ramRT = ramTextGO.GetComponent<RectTransform>();
        ramRT.anchoredPosition = new Vector2(10, -80);
        ramRT.sizeDelta = new Vector2(150, 30);
        
        // Validation Indicator
        GameObject indicatorGO = new GameObject("ValidationIndicator");
        indicatorGO.transform.SetParent(validatorPanel.transform, false);
        Image indicator = indicatorGO.AddComponent<Image>();
        indicator.color = Color.yellow;
        RectTransform indicatorRT = indicatorGO.GetComponent<RectTransform>();
        indicatorRT.anchoredPosition = new Vector2(250, -80);
        indicatorRT.sizeDelta = new Vector2(30, 30);
        
        // Assign references to validator
        validator.sequenceText = sequenceTextGO.GetComponent<Text>();
        validator.ramUsageText = ramTextGO.GetComponent<Text>();
        validator.validationIndicator = indicator;
        
        Debug.Log("[UICanvasSetup] Created Validator UI Panel");
        
        // Create Debug UI Panel
        GameObject debugPanel = CreatePanel(canvasGO.transform, "DebugPanel", new Vector2(250, 200), new Vector2(-10, -10), TextAnchor.UpperRight);
        debugPanel.SetActive(false); // Hidden by default
        
        // FPS Text
        GameObject fpsTextGO = CreateText(debugPanel.transform, "FPSText", "FPS: 0", 16, TextAnchor.UpperLeft);
        RectTransform fpsRT = fpsTextGO.GetComponent<RectTransform>();
        fpsRT.anchoredPosition = new Vector2(10, -10);
        fpsRT.sizeDelta = new Vector2(230, 30);
        
        // Tracking Status Text
        GameObject trackingTextGO = CreateText(debugPanel.transform, "TrackingStatusText", "Tracking: 0 cards", 16, TextAnchor.UpperLeft);
        RectTransform trackingRT = trackingTextGO.GetComponent<RectTransform>();
        trackingRT.anchoredPosition = new Vector2(10, -50);
        trackingRT.sizeDelta = new Vector2(230, 30);
        
        // Detected Cards Text
        GameObject detectedCardsGO = CreateText(debugPanel.transform, "DetectedCardsText", "No cards detected", 14, TextAnchor.UpperLeft);
        RectTransform detectedRT = detectedCardsGO.GetComponent<RectTransform>();
        detectedRT.anchoredPosition = new Vector2(10, -90);
        detectedRT.sizeDelta = new Vector2(230, 100);
        
        // Assign references to debug UI
        debugUI.fpsText = fpsTextGO.GetComponent<Text>();
        debugUI.trackingStatusText = trackingTextGO.GetComponent<Text>();
        debugUI.detectedCardsText = detectedCardsGO.GetComponent<Text>();
        debugUI.debugPanel = debugPanel;
        
        Debug.Log("[UICanvasSetup] Created Debug UI Panel");
        
        // Mark objects as dirty
        EditorUtility.SetDirty(gameManager);
        EditorUtility.SetDirty(canvasGO);
        
        EditorUtility.DisplayDialog(
            "UI Setup Complete",
            "Successfully created:\n\n" +
            "• GameManager with CardSequenceValidator\n" +
            "• GameManager with ARDebugUI\n" +
            "• Validator UI Panel (top-left)\n" +
            "• Debug UI Panel (top-right, hidden)\n\n" +
            "Press 'D' in Play mode to toggle debug panel.",
            "OK"
        );
        
        Debug.Log("[UICanvasSetup] ✅ UI Setup Complete!");
    }
    
    private static GameObject CreatePanel(Transform parent, string name, Vector2 size, Vector2 position, TextAnchor anchor = TextAnchor.UpperLeft)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        
        RectTransform rt = panel.AddComponent<RectTransform>();
        rt.sizeDelta = size;
        
        // Set anchor based on parameter
        switch (anchor)
        {
            case TextAnchor.UpperLeft:
                rt.anchorMin = new Vector2(0, 1);
                rt.anchorMax = new Vector2(0, 1);
                rt.pivot = new Vector2(0, 1);
                break;
            case TextAnchor.UpperRight:
                rt.anchorMin = new Vector2(1, 1);
                rt.anchorMax = new Vector2(1, 1);
                rt.pivot = new Vector2(1, 1);
                break;
        }
        
        rt.anchoredPosition = position;
        
        Image img = panel.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0.7f); // Semi-transparent black
        
        return panel;
    }
    
    private static GameObject CreateText(Transform parent, string name, string content, int fontSize, TextAnchor alignment)
    {
        GameObject textGO = new GameObject(name);
        textGO.transform.SetParent(parent, false);
        
        RectTransform rt = textGO.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        
        Text text = textGO.AddComponent<Text>();
        text.text = content;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = alignment;
        
        return textGO;
    }
}
