using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Onboarding controller - tutorial slides dengan navigation
/// </summary>
public class OnboardingController : MonoBehaviour
{
    [Header("Slides")]
    [Tooltip("Array of slide GameObjects")]
    public GameObject[] slides;
    
    [Header("Navigation Buttons")]
    public Button nextButton;
    public Button backButton;
    public Button skipButton;
    public Button startButton; // For last slide
    
    [Header("UI Elements")]
    public Text pageIndicatorText; // "1/3", "2/3", etc.
    public GameObject[] pageIndicatorDots; // Visual dots
    
    private int currentSlideIndex = 0;
    
    void Start()
    {
        // Setup button listeners
        if (nextButton != null)
            nextButton.onClick.AddListener(NextSlide);
        
        if (backButton != null)
            backButton.onClick.AddListener(PreviousSlide);
        
        if (skipButton != null)
            skipButton.onClick.AddListener(SkipOnboarding);
        
        if (startButton != null)
            startButton.onClick.AddListener(StartGame);
        
        // Show first slide
        ShowSlide(0);
    }
    
    /// <summary>
    /// Show specific slide
    /// </summary>
    void ShowSlide(int index)
    {
        if (slides == null || slides.Length == 0)
        {
            Debug.LogWarning("[OnboardingController] No slides configured!");
            return;
        }
        
        // Clamp index
        index = Mathf.Clamp(index, 0, slides.Length - 1);
        currentSlideIndex = index;
        
        // Hide all slides
        for (int i = 0; i < slides.Length; i++)
        {
            if (slides[i] != null)
                slides[i].SetActive(i == index);
        }
        
        // Update navigation buttons
        UpdateNavigationButtons();
        
        // Update page indicator
        UpdatePageIndicator();
    }
    
    /// <summary>
    /// Update navigation button states
    /// </summary>
    void UpdateNavigationButtons()
    {
        bool isFirstSlide = currentSlideIndex == 0;
        bool isLastSlide = currentSlideIndex == slides.Length - 1;
        
        // Back button - hide on first slide
        if (backButton != null)
            backButton.gameObject.SetActive(!isFirstSlide);
        
        // Next button - hide on last slide
        if (nextButton != null)
            nextButton.gameObject.SetActive(!isLastSlide);
        
        // Start button - show only on last slide
        if (startButton != null)
            startButton.gameObject.SetActive(isLastSlide);
    }
    
    /// <summary>
    /// Update page indicator (text and dots)
    /// </summary>
    void UpdatePageIndicator()
    {
        // Update text indicator
        if (pageIndicatorText != null)
        {
            pageIndicatorText.text = $"{currentSlideIndex + 1}/{slides.Length}";
        }
        
        // Update dot indicators
        if (pageIndicatorDots != null && pageIndicatorDots.Length > 0)
        {
            for (int i = 0; i < pageIndicatorDots.Length; i++)
            {
                if (pageIndicatorDots[i] != null)
                {
                    // Active dot = larger/brighter
                    bool isActive = i == currentSlideIndex;
                    pageIndicatorDots[i].transform.localScale = isActive ? Vector3.one * 1.2f : Vector3.one;
                    
                    // Change color if has Image component
                    Image dotImage = pageIndicatorDots[i].GetComponent<Image>();
                    if (dotImage != null)
                    {
                        dotImage.color = isActive ? Color.cyan : new Color(0.5f, 0.5f, 0.5f, 0.5f);
                    }
                }
            }
        }
    }
    
    /// <summary>
    /// Go to next slide
    /// </summary>
    public void NextSlide()
    {
        if (currentSlideIndex < slides.Length - 1)
        {
            ShowSlide(currentSlideIndex + 1);
        }
    }
    
    /// <summary>
    /// Go to previous slide
    /// </summary>
    public void PreviousSlide()
    {
        if (currentSlideIndex > 0)
        {
            ShowSlide(currentSlideIndex - 1);
        }
    }
    
    /// <summary>
    /// Skip onboarding dan go to AR game
    /// </summary>
    public void SkipOnboarding()
    {
        // Mark onboarding as skipped
        PlayerPrefs.SetInt("OnboardingCompleted", 1);
        PlayerPrefs.Save();
        
        if (SceneNavigationManager.Instance != null)
        {
            SceneNavigationManager.Instance.LoadARGame();
        }
        else
        {
            Debug.LogError("[OnboardingController] SceneNavigationManager not found!");
        }
    }
    
    /// <summary>
    /// Start game (from last slide)
    /// </summary>
    public void StartGame()
    {
        // Mark onboarding as completed
        PlayerPrefs.SetInt("OnboardingCompleted", 1);
        PlayerPrefs.Save();
        
        if (SceneNavigationManager.Instance != null)
        {
            SceneNavigationManager.Instance.LoadARGame();
        }
        else
        {
            Debug.LogError("[OnboardingController] SceneNavigationManager not found!");
        }
    }
}
