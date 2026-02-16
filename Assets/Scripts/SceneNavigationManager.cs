using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

/// <summary>
/// Centralized scene navigation manager dengan smooth transitions
/// Singleton pattern untuk easy access dari semua scenes
/// </summary>
public class SceneNavigationManager : MonoBehaviour
{
    public static SceneNavigationManager Instance { get; private set; }
    
    [Header("Transition Settings")]
    [Tooltip("Default fade duration untuk scene transitions")]
    public float defaultFadeDuration = 0.5f;
    
    [Tooltip("Canvas Group untuk fade effect (attach ke FadePanel)")]
    public CanvasGroup fadeCanvasGroup;
    
    [Header("Scene Names")]
    public string splashScreenScene = "SplashScreen";
    public string homepageScene = "Homepage";
    public string onboardingScene = "Onboarding";
    public string levelSelectionScene = "LevelSelection";
    public string gameScene = "SampleScene";
    public string victoryScene = "VictoryScreen";
    public string defeatScene = "DefeatScreen";
    public string settingsScene = "Settings";
    
    private bool isTransitioning = false;
    
    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        // Create fade panel if not assigned
        if (fadeCanvasGroup == null)
        {
            CreateFadePanel();
        }
    }
    
    /// <summary>
    /// Create fade panel programmatically
    /// </summary>
    void CreateFadePanel()
    {
        // Create Canvas
        GameObject canvasGO = new GameObject("FadeCanvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9999; // Always on top
        
        canvasGO.AddComponent<UnityEngine.UI.CanvasScaler>();
        canvasGO.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        
        // Create fade panel
        GameObject panelGO = new GameObject("FadePanel");
        panelGO.transform.SetParent(canvasGO.transform, false);
        
        RectTransform rectTransform = panelGO.AddComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.sizeDelta = Vector2.zero;
        
        UnityEngine.UI.Image image = panelGO.AddComponent<UnityEngine.UI.Image>();
        image.color = Color.black;
        
        fadeCanvasGroup = panelGO.AddComponent<CanvasGroup>();
        fadeCanvasGroup.alpha = 0f;
        fadeCanvasGroup.blocksRaycasts = false;
        
        DontDestroyOnLoad(canvasGO);
    }
    
    /// <summary>
    /// Load scene dengan fade transition
    /// </summary>
    public void LoadScene(string sceneName, float fadeDuration = -1f)
    {
        if (isTransitioning)
        {
            Debug.LogWarning("[SceneNavigationManager] Already transitioning, ignoring request.");
            return;
        }
        
        if (fadeDuration < 0)
            fadeDuration = defaultFadeDuration;
        
        StartCoroutine(LoadSceneWithFade(sceneName, fadeDuration));
    }
    
    /// <summary>
    /// Coroutine untuk load scene dengan fade effect
    /// </summary>
    IEnumerator LoadSceneWithFade(string sceneName, float fadeDuration)
    {
        isTransitioning = true;
        
        // Fade out
        yield return StartCoroutine(FadeOut(fadeDuration));
        
        // Load scene
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
        
        // Fade in
        yield return StartCoroutine(FadeIn(fadeDuration));
        
        isTransitioning = false;
    }
    
    /// <summary>
    /// Fade out (black screen)
    /// </summary>
    IEnumerator FadeOut(float duration)
    {
        if (fadeCanvasGroup == null) yield break;
        
        fadeCanvasGroup.blocksRaycasts = true;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            fadeCanvasGroup.alpha = Mathf.Clamp01(elapsed / duration);
            yield return null;
        }
        
        fadeCanvasGroup.alpha = 1f;
    }
    
    /// <summary>
    /// Fade in (reveal scene)
    /// </summary>
    IEnumerator FadeIn(float duration)
    {
        if (fadeCanvasGroup == null) yield break;
        
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            fadeCanvasGroup.alpha = 1f - Mathf.Clamp01(elapsed / duration);
            yield return null;
        }
        
        fadeCanvasGroup.alpha = 0f;
        fadeCanvasGroup.blocksRaycasts = false;
    }
    
    // ========== Quick Navigation Methods ==========
    
    public void LoadHomepage()
    {
        LoadScene(homepageScene);
    }
    
    public void LoadOnboarding()
    {
        LoadScene(onboardingScene);
    }
    
    public void LoadLevelSelection()
    {
        LoadScene(levelSelectionScene);
    }
    
    public void LoadGameScene()
    {
        LoadScene(gameScene);
    }
    
    /// <summary>
    /// Load AR game scene (SampleScene) - alias untuk LoadGameScene
    /// </summary>
    
    public void LoadARGame()
    {
        LoadScene(gameScene);
    }
    
    public void LoadVictoryScreen()
    {
        LoadScene(victoryScene);
    }
    
    public void LoadDefeatScreen()
    {
        LoadScene(defeatScene);
    }
    
    public void LoadSettings()
    {
        LoadScene(settingsScene);
    }
    
    public void QuitApplication()
    {
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}
