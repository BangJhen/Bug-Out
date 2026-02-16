using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>
/// Editor script untuk setup UI scenes secara otomatis DAN SAVE PERMANEN
/// Jalankan via menu: Tools/BUG OUT!/Setup UI Scenes
/// </summary>
public class UISceneSetup : EditorWindow
{
    [MenuItem("Tools/BUG OUT!/Setup Splash Screen")]
    public static void SetupSplashScreen()
    {
        Debug.Log("[UISceneSetup] Setting up Splash Screen...");
        
        // Load scene first
        string scenePath = "Assets/Scenes/SplashScreen.unity";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        
        // Clear existing objects (except default camera/light)
        foreach (GameObject go in GameObject.FindObjectsOfType<GameObject>())
        {
            if (go.name != "Main Camera" && go.name != "Directional Light")
            {
                GameObject.DestroyImmediate(go);
            }
        }
        
        // Create Canvas
        GameObject canvasGO = CreateCanvas("SplashCanvas");
        
        // Create background panel
        GameObject bgPanel = CreatePanel(canvasGO.transform, "Background", Color.black);
        
        // Create logo text
        GameObject logoGO = CreateText(canvasGO.transform, "Logo", "BUG OUT!", 72, Color.cyan);
        RectTransform logoRect = logoGO.GetComponent<RectTransform>();
        logoRect.anchoredPosition = Vector2.zero;
        
        // Create subtitle text
        GameObject subtitleGO = CreateText(canvasGO.transform, "Subtitle", "AR Programming Adventure", 24, Color.white);
        RectTransform subtitleRect = subtitleGO.GetComponent<RectTransform>();
        subtitleRect.anchoredPosition = new Vector2(0, -100);
        
        // Create loading text
        GameObject loadingGO = CreateText(canvasGO.transform, "Loading", "Loading...", 18, Color.gray);
        RectTransform loadingRect = loadingGO.GetComponent<RectTransform>();
        loadingRect.anchoredPosition = new Vector2(0, -300);
        
        // Create controller GameObject
        GameObject controllerGO = new GameObject("SplashScreenController");
        SplashScreenController controller = controllerGO.AddComponent<SplashScreenController>();
        controller.logoObject = logoGO;
        controller.splashDuration = 2.5f;
        controller.enableGlitchEffect = true;
        
        // Create SceneNavigationManager
        CreateSceneNavigationManager();
        
        // SAVE SCENE PERMANENTLY
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        
        Debug.Log("[UISceneSetup] ✅ Splash Screen setup complete and SAVED!");
        
        EditorUtility.DisplayDialog("Setup Complete", 
            "Splash Screen has been set up and SAVED successfully!\n\n" +
            "Scene is now permanent. No need to setup again.", 
            "OK");
    }
    
    [MenuItem("Tools/BUG OUT!/Setup Homepage")]
    public static void SetupHomepage()
    {
        Debug.Log("[UISceneSetup] Setting up Homepage...");
        
        // Load scene
        string scenePath = "Assets/Scenes/Homepage.unity";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        
        // Clear existing
        foreach (GameObject go in GameObject.FindObjectsOfType<GameObject>())
        {
            if (go.name != "Main Camera" && go.name != "Directional Light")
            {
                GameObject.DestroyImmediate(go);
            }
        }

        
        // Create Canvas
        GameObject canvasGO = CreateCanvas("HomepageCanvas");
        
        // Create background
        GameObject bgPanel = CreatePanel(canvasGO.transform, "Background", new Color(0.1f, 0, 0.2f)); // Dark purple
        
        // Create logo
        GameObject logoGO = CreateText(canvasGO.transform, "Logo", "BUG OUT!", 64, Color.cyan);
        RectTransform logoRect = logoGO.GetComponent<RectTransform>();
        logoRect.anchoredPosition = new Vector2(0, 250);
        
        // Create button container
        GameObject buttonContainer = new GameObject("ButtonContainer");
        buttonContainer.transform.SetParent(canvasGO.transform, false);
        RectTransform containerRect = buttonContainer.AddComponent<RectTransform>();
        containerRect.anchoredPosition = Vector2.zero;
        
        // Create buttons
        Button playBtn = CreateButton(buttonContainer.transform, "PlayButton", "▶ PLAY", new Vector2(0, 100));
        Button tutorialBtn = CreateButton(buttonContainer.transform, "TutorialButton", "📖 TUTORIAL", new Vector2(0, 20));
        Button settingsBtn = CreateButton(buttonContainer.transform, "SettingsButton", "⚙️ SETTINGS", new Vector2(0, -60));
        Button exitBtn = CreateButton(buttonContainer.transform, "ExitButton", "❌ EXIT", new Vector2(0, -140));
        
        // Create version text
        GameObject versionGO = CreateText(canvasGO.transform, "Version", "v1.0.0", 14, Color.gray);
        RectTransform versionRect = versionGO.GetComponent<RectTransform>();
        versionRect.anchoredPosition = new Vector2(0, -400);
        
        // Create controller
        GameObject controllerGO = new GameObject("HomepageController");
        HomepageController controller = controllerGO.AddComponent<HomepageController>();
        controller.playButton = playBtn;
        controller.tutorialButton = tutorialBtn;
        controller.settingsButton = settingsBtn;
        controller.exitButton = exitBtn;
        controller.logoObject = logoGO;
        controller.enableLogoAnimation = true;
        
        // Create SceneNavigationManager
        CreateSceneNavigationManager();
        
        // SAVE SCENE PERMANENTLY
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        
        Debug.Log("[UISceneSetup] ✅ Homepage setup complete and SAVED!");
        
        EditorUtility.DisplayDialog("Setup Complete", 
            "Homepage has been set up and SAVED successfully!\n\n" +
            "Scene is now permanent.", 
            "OK");
    }
    
    [MenuItem("Tools/BUG OUT!/Setup Onboarding")]
    public static void SetupOnboarding()
    {
        Debug.Log("[UISceneSetup] Setting up Onboarding...");
        
        // Load scene
        string scenePath = "Assets/Scenes/Onboarding.unity";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        
        // Clear existing
        foreach (GameObject go in GameObject.FindObjectsOfType<GameObject>())
        {
            if (go.name != "Main Camera" && go.name != "Directional Light")
            {
                GameObject.DestroyImmediate(go);
            }
        }

        
        // Create Canvas
        GameObject canvasGO = CreateCanvas("OnboardingCanvas");
        
        // Create background
        GameObject bgPanel = CreatePanel(canvasGO.transform, "Background", new Color(0.05f, 0.05f, 0.1f));
        
        // Create slides container
        GameObject slidesContainer = new GameObject("Slides");
        slidesContainer.transform.SetParent(canvasGO.transform, false);
        
        // Create 3 slides
        GameObject slide1 = CreateSlide(slidesContainer.transform, "Slide1", "Welcome to BUG OUT!", "Help Chip navigate through\nthe digital world using\nprogramming cards!");
        GameObject slide2 = CreateSlide(slidesContainer.transform, "Slide2", "How to Play", "1. Print the cards\n2. Scan cards with camera\n3. Build a sequence\n4. Execute and win!");
        GameObject slide3 = CreateSlide(slidesContainer.transform, "Slide3", "Card Types", "🟢 Chip Cards: Commands\n🔴 Glitch Cards: Obstacles");
        
        // Create navigation buttons
        Button nextBtn = CreateButton(canvasGO.transform, "NextButton", "Next →", new Vector2(200, -350));
        Button backBtn = CreateButton(canvasGO.transform, "BackButton", "← Back", new Vector2(-200, -350));
        Button skipBtn = CreateButton(canvasGO.transform, "SkipButton", "Skip", new Vector2(350, 400));
        Button startBtn = CreateButton(canvasGO.transform, "StartButton", "Start! →", new Vector2(200, -350));
        
        // Create page indicator
        GameObject pageIndicator = CreateText(canvasGO.transform, "PageIndicator", "1/3", 18, Color.white);
        RectTransform pageRect = pageIndicator.GetComponent<RectTransform>();
        pageRect.anchoredPosition = new Vector2(0, -400);
        
        // Create controller
        GameObject controllerGO = new GameObject("OnboardingController");
        OnboardingController controller = controllerGO.AddComponent<OnboardingController>();
        controller.slides = new GameObject[] { slide1, slide2, slide3 };
        controller.nextButton = nextBtn;
        controller.backButton = backBtn;
        controller.skipButton = skipBtn;
        controller.startButton = startBtn;
        controller.pageIndicatorText = pageIndicator.GetComponent<Text>();
        
        // Create SceneNavigationManager
        CreateSceneNavigationManager();
        
        // SAVE SCENE PERMANENTLY
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        
        Debug.Log("[UISceneSetup] ✅ Onboarding setup complete and SAVED!");
        
        EditorUtility.DisplayDialog("Setup Complete", 
            "Onboarding has been set up and SAVED successfully!\n\n" +
            "Scene is now permanent.", 
            "OK");
    }
    
    // ========== Helper Methods ==========
    
    static GameObject CreateCanvas(string name)
    {
        GameObject canvasGO = new GameObject(name);
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        
        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920); // Mobile portrait
        scaler.matchWidthOrHeight = 0.5f;
        
        canvasGO.AddComponent<GraphicRaycaster>();
        
        return canvasGO;
    }
    
    static GameObject CreatePanel(Transform parent, string name, Color color)
    {
        GameObject panelGO = new GameObject(name);
        panelGO.transform.SetParent(parent, false);
        
        RectTransform rect = panelGO.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;
        
        Image image = panelGO.AddComponent<Image>();
        image.color = color;
        
        return panelGO;
    }
    
    static GameObject CreateText(Transform parent, string name, string text, int fontSize, Color color)
    {
        GameObject textGO = new GameObject(name);
        textGO.transform.SetParent(parent, false);
        
        RectTransform rect = textGO.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(800, 100);
        
        Text textComponent = textGO.AddComponent<Text>();
        textComponent.text = text;
        textComponent.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        textComponent.fontSize = fontSize;
        textComponent.color = color;
        textComponent.alignment = TextAnchor.MiddleCenter;
        
        return textGO;
    }
    
    static Button CreateButton(Transform parent, string name, string text, Vector2 position)
    {
        GameObject buttonGO = new GameObject(name);
        buttonGO.transform.SetParent(parent, false);
        
        RectTransform rect = buttonGO.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(400, 70);
        rect.anchoredPosition = position;
        
        Image image = buttonGO.AddComponent<Image>();
        image.color = new Color(0, 0.5f, 0.5f, 0.8f); // Cyan tint
        
        Button button = buttonGO.AddComponent<Button>();
        
        // Create button text
        GameObject textGO = new GameObject("Text");
        textGO.transform.SetParent(buttonGO.transform, false);
        
        RectTransform textRect = textGO.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        
        Text textComponent = textGO.AddComponent<Text>();
        textComponent.text = text;
        textComponent.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        textComponent.fontSize = 28;
        textComponent.color = Color.white;
        textComponent.alignment = TextAnchor.MiddleCenter;
        
        return button;
    }
    
    static GameObject CreateSlide(Transform parent, string name, string title, string content)
    {
        GameObject slideGO = new GameObject(name);
        slideGO.transform.SetParent(parent, false);
        
        RectTransform rect = slideGO.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;
        
        // Create title
        GameObject titleGO = CreateText(slideGO.transform, "Title", title, 48, Color.cyan);
        RectTransform titleRect = titleGO.GetComponent<RectTransform>();
        titleRect.anchoredPosition = new Vector2(0, 300);
        
        // Create content
        GameObject contentGO = CreateText(slideGO.transform, "Content", content, 24, Color.white);
        RectTransform contentRect = contentGO.GetComponent<RectTransform>();
        contentRect.sizeDelta = new Vector2(900, 400);
        contentRect.anchoredPosition = Vector2.zero;
        
        return slideGO;
    }
    
    static void CreateSceneNavigationManager()
    {
        // Check if already exists
        if (GameObject.Find("SceneNavigationManager") != null)
        {
            Debug.Log("[UISceneSetup] SceneNavigationManager already exists");
            return;
        }
        
        GameObject managerGO = new GameObject("SceneNavigationManager");
        managerGO.AddComponent<SceneNavigationManager>();
        
        Debug.Log("[UISceneSetup] Created SceneNavigationManager");
    }
    
    static void CreateEventSystem()
    {
        // Check if already exists
        if (GameObject.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() != null)
        {
            Debug.Log("[UISceneSetup] EventSystem already exists");
            return;
        }
        
        GameObject eventSystemGO = new GameObject("EventSystem");
        eventSystemGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystemGO.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        
        Debug.Log("[UISceneSetup] Created EventSystem");
    }
}
