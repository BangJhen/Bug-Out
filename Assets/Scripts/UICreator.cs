using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

/// <summary>
/// Runtime script untuk membuat UI Canvas secara programmatic
/// Attach script ini ke GameObject dan call CreateUI() di Start
/// </summary>
public class UICreator : MonoBehaviour
{
    private CardSequenceValidator validator;
    private ARDebugUI debugUI;
    
    void Start()
    {
        // Get references
        validator = GetComponent<CardSequenceValidator>();
        debugUI = GetComponent<ARDebugUI>();
        
        if (validator == null || debugUI == null)
        {
            Debug.LogError("[UICreator] CardSequenceValidator or ARDebugUI not found!");
            return;
        }
        
        CreateUI();
    }
    
    void CreateUI()
    {
        // Find atau create Canvas
        Canvas canvas = FindObjectOfType<Canvas>();
        GameObject canvasGO;
        
        if (canvas == null)
        {
            canvasGO = new GameObject("Canvas");
            canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            
            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            
            canvasGO.AddComponent<GraphicRaycaster>();
            
            Debug.Log("[UICreator] Created new Canvas");
        }
        else
        {
            canvasGO = canvas.gameObject;
            Debug.Log("[UICreator] Using existing Canvas");
        }
        
        // Create Validator UI Panel (top-left)
        GameObject validatorPanel = CreatePanel(canvasGO.transform, "ValidatorPanel", 
            new Vector2(350, 180), new Vector2(10, -10), TextAnchor.UpperLeft);
        
        // Sequence Text
        GameObject sequenceTextGO = CreateText(validatorPanel.transform, "SequenceText", 
            "Sequence: No cards detected", 16, TextAnchor.UpperLeft, new Color(1, 1, 1, 1));
        RectTransform sequenceRT = sequenceTextGO.GetComponent<RectTransform>();
        sequenceRT.anchoredPosition = new Vector2(10, -10);
        sequenceRT.sizeDelta = new Vector2(330, 80);
        
        // RAM Usage Text
        GameObject ramTextGO = CreateText(validatorPanel.transform, "RAMText", 
            "RAM: 0/10", 22, TextAnchor.MiddleLeft, new Color(0.3f, 1f, 0.3f, 1));
        RectTransform ramRT = ramTextGO.GetComponent<RectTransform>();
        ramRT.anchoredPosition = new Vector2(10, -110);
        ramRT.sizeDelta = new Vector2(200, 40);
        Text ramText = ramTextGO.GetComponent<Text>();
        ramText.fontStyle = FontStyle.Bold;
        
        // Validation Indicator
        GameObject indicatorGO = new GameObject("ValidationIndicator");
        indicatorGO.transform.SetParent(validatorPanel.transform, false);
        Image indicator = indicatorGO.AddComponent<Image>();
        indicator.color = new Color(1, 1, 0, 0.8f); // Yellow
        RectTransform indicatorRT = indicatorGO.GetComponent<RectTransform>();
        indicatorRT.anchoredPosition = new Vector2(280, -110);
        indicatorRT.sizeDelta = new Vector2(50, 50);
        
        // Assign references to validator
        validator.sequenceText = sequenceTextGO.GetComponent<Text>();
        validator.ramUsageText = ramTextGO.GetComponent<Text>();
        validator.validationIndicator = indicator;
        
        Debug.Log("[UICreator] Created Validator UI Panel");
        
        // Create Debug UI Panel (top-right)
        GameObject debugPanel = CreatePanel(canvasGO.transform, "DebugPanel", 
            new Vector2(280, 220), new Vector2(-10, -10), TextAnchor.UpperRight);
        debugPanel.SetActive(false); // Hidden by default
        
        // Title
        GameObject titleGO = CreateText(debugPanel.transform, "TitleText", 
            "DEBUG INFO (Press D)", 14, TextAnchor.UpperCenter, new Color(1, 1, 0, 1));
        RectTransform titleRT = titleGO.GetComponent<RectTransform>();
        titleRT.anchoredPosition = new Vector2(0, -10);
        titleRT.sizeDelta = new Vector2(260, 25);
        titleGO.GetComponent<Text>().fontStyle = FontStyle.Bold;
        
        // FPS Text
        GameObject fpsTextGO = CreateText(debugPanel.transform, "FPSText", 
            "FPS: 0", 18, TextAnchor.UpperLeft, new Color(0.3f, 1f, 0.3f, 1));
        RectTransform fpsRT = fpsTextGO.GetComponent<RectTransform>();
        fpsRT.anchoredPosition = new Vector2(10, -45);
        fpsRT.sizeDelta = new Vector2(260, 30);
        fpsTextGO.GetComponent<Text>().fontStyle = FontStyle.Bold;
        
        // Tracking Status Text
        GameObject trackingTextGO = CreateText(debugPanel.transform, "TrackingStatusText", 
            "Tracking: 0 cards", 16, TextAnchor.UpperLeft, new Color(1, 1, 1, 1));
        RectTransform trackingRT = trackingTextGO.GetComponent<RectTransform>();
        trackingRT.anchoredPosition = new Vector2(10, -85);
        trackingRT.sizeDelta = new Vector2(260, 30);
        
        // Detected Cards Text
        GameObject detectedCardsGO = CreateText(debugPanel.transform, "DetectedCardsText", 
            "No cards detected", 14, TextAnchor.UpperLeft, new Color(0.8f, 0.8f, 0.8f, 1));
        RectTransform detectedRT = detectedCardsGO.GetComponent<RectTransform>();
        detectedRT.anchoredPosition = new Vector2(10, -125);
        detectedRT.sizeDelta = new Vector2(260, 85);
        
        // Assign references to debug UI
        debugUI.fpsText = fpsTextGO.GetComponent<Text>();
        debugUI.trackingStatusText = trackingTextGO.GetComponent<Text>();
        debugUI.detectedCardsText = detectedCardsGO.GetComponent<Text>();
        debugUI.debugPanel = debugPanel;
        
        Debug.Log("[UICreator] Created Debug UI Panel");
        Debug.Log("[UICreator] ✅ UI Creation Complete!");
    }
    
    private GameObject CreatePanel(Transform parent, string name, Vector2 size, Vector2 position, TextAnchor anchor)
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
        img.color = new Color(0, 0, 0, 0.85f); // Semi-transparent black
        
        return panel;
    }
    
    private GameObject CreateText(Transform parent, string name, string content, int fontSize, TextAnchor alignment, Color color)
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
        text.color = color;
        text.alignment = alignment;
        
        // Add outline untuk readability
        Outline outline = textGO.AddComponent<Outline>();
        outline.effectColor = new Color(0, 0, 0, 0.8f);
        outline.effectDistance = new Vector2(1, -1);
        
        return textGO;
    }
}
