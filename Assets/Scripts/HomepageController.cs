using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Homepage controller - main menu navigation
/// </summary>
public class HomepageController : MonoBehaviour
{
    [Header("UI References")]
    public Button playButton;
    public Button tutorialButton;
    public Button settingsButton;
    public Button exitButton;
    
    [Header("Animation")]
    public GameObject logoObject;
    public bool enableLogoAnimation = true;
    
    void Start()
    {
        Debug.Log("[HomepageController] Homepage loaded");
        
        // Setup button listeners
        if (playButton != null)
            playButton.onClick.AddListener(OnPlayClicked);
        
        if (tutorialButton != null)
            tutorialButton.onClick.AddListener(OnTutorialClicked);
        
        if (settingsButton != null)
            settingsButton.onClick.AddListener(OnSettingsClicked);
        
        if (exitButton != null)
            exitButton.onClick.AddListener(OnExitClicked);
        
        // Start logo animation
        if (enableLogoAnimation && logoObject != null)
        {
            StartCoroutine(AnimateLogo());
        }
    }
    
    void OnPlayClicked()
    {
        Debug.Log("[HomepageController] Play button clicked");
        
        if (SceneNavigationManager.Instance != null)
        {
            SceneNavigationManager.Instance.LoadLevelSelection();
        }
    }
    
    void OnTutorialClicked()
    {
        Debug.Log("[HomepageController] Tutorial button clicked");
        
        if (SceneNavigationManager.Instance != null)
        {
            SceneNavigationManager.Instance.LoadOnboarding();
        }
    }
    
    void OnSettingsClicked()
    {
        Debug.Log("[HomepageController] Settings button clicked");
        
        if (SceneNavigationManager.Instance != null)
        {
            SceneNavigationManager.Instance.LoadSettings();
        }
    }
    
    void OnExitClicked()
    {
        Debug.Log("[HomepageController] Exit button clicked");
        
        if (SceneNavigationManager.Instance != null)
        {
            SceneNavigationManager.Instance.QuitApplication();
        }
    }
    
    /// <summary>
    /// Simple logo animation - float up and down
    /// </summary>
    System.Collections.IEnumerator AnimateLogo()
    {
        if (logoObject == null) yield break;
        
        Vector3 originalPosition = logoObject.transform.localPosition;
        float time = 0f;
        float amplitude = 10f; // Pixels to move up/down
        float frequency = 1f; // Cycles per second
        
        while (true)
        {
            time += Time.deltaTime;
            float offset = Mathf.Sin(time * frequency * 2f * Mathf.PI) * amplitude;
            logoObject.transform.localPosition = originalPosition + new Vector3(0f, offset, 0f);
            yield return null;
        }
    }
}
