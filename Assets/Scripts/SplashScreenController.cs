using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

/// <summary>
/// Splash screen controller - show logo dan auto-transition ke Homepage
/// </summary>
public class SplashScreenController : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Durasi splash screen sebelum transition (detik)")]
    public float splashDuration = 2.5f;
    
    [Tooltip("Logo GameObject untuk animation")]
    public GameObject logoObject;
    
    [Header("Animation")]
    [Tooltip("Enable glitch effect pada logo")]
    public bool enableGlitchEffect = true;
    
    [Tooltip("Glitch interval (detik)")]
    public float glitchInterval = 0.5f;
    
    private float timer = 0f;
    private float glitchTimer = 0f;
    
    void Start()
    {
        Debug.Log("[SplashScreenController] Splash screen started");
        
        // Start auto-transition coroutine
        StartCoroutine(AutoTransitionToHomepage());
        
        // Start glitch effect if enabled
        if (enableGlitchEffect && logoObject != null)
        {
            StartCoroutine(GlitchEffect());
        }
    }
    
    void Update()
    {
        timer += Time.deltaTime;
    }
    
    /// <summary>
    /// Auto-transition ke Homepage setelah splash duration
    /// </summary>
    IEnumerator AutoTransitionToHomepage()
    {
        yield return new WaitForSeconds(splashDuration);
        
        Debug.Log("[SplashScreenController] Transitioning to Homepage...");
        
        if (SceneNavigationManager.Instance != null)
        {
            SceneNavigationManager.Instance.LoadHomepage();
        }
        else
        {
            // Fallback jika SceneNavigationManager tidak ada
            SceneManager.LoadScene("Homepage");
        }
    }
    
    /// <summary>
    /// Simple glitch effect - offset position randomly
    /// </summary>
    IEnumerator GlitchEffect()
    {
        if (logoObject == null) yield break;
        
        Vector3 originalPosition = logoObject.transform.localPosition;
        
        while (timer < splashDuration)
        {
            yield return new WaitForSeconds(glitchInterval);
            
            // Random glitch offset
            float offsetX = Random.Range(-5f, 5f);
            float offsetY = Random.Range(-5f, 5f);
            
            logoObject.transform.localPosition = originalPosition + new Vector3(offsetX, offsetY, 0f);
            
            // Return to original position quickly
            yield return new WaitForSeconds(0.05f);
            logoObject.transform.localPosition = originalPosition;
        }
    }
    
    /// <summary>
    /// Skip splash screen (untuk testing)
    /// </summary>
    public void SkipSplash()
    {
        StopAllCoroutines();
        
        if (SceneNavigationManager.Instance != null)
        {
            SceneNavigationManager.Instance.LoadHomepage();
        }
        else
        {
            SceneManager.LoadScene("Homepage");
        }
    }
}
