using UnityEngine;
using Vuforia;

/// <summary>
/// Script untuk tracking kartu syntax BUG OUT! menggunakan Vuforia
/// Attach script ini ke setiap Image Target GameObject
/// </summary>
public class VuforiaCardTracker : MonoBehaviour
{
    [Header("Card Configuration")]
    [Tooltip("Nama kartu (Move, Jump, Left, Right, dll)")]
    public string cardName;
    
    [Tooltip("Tipe kartu: Command, Logic, atau Glitch")]
    public CardType cardType;
    
    [Header("3D Model")]
    [Tooltip("Prefab 3D model yang akan di-spawn di atas kartu")]
    public GameObject modelPrefab;
    
    [Header("Settings")]
    [Tooltip("Offset posisi model dari kartu")]
    public Vector3 modelOffset = new Vector3(0, 0.05f, 0);
    
    [Tooltip("Scale model")]
    public float modelScale = 1.0f;
    
    // Private variables
    private GameObject spawnedModel;
    private ObserverBehaviour observerBehaviour;
    private bool isTracking = false;
    
    public enum CardType
    {
        Command,  // Move, Jump, Left, Right
        Logic,    // Loop, Function, If_Wall
        Glitch    // Lag, Swap, 404 Error
    }
    
    void Start()
    {
        // Get Vuforia Observer Behaviour component
        observerBehaviour = GetComponent<ObserverBehaviour>();
        
        if (observerBehaviour)
        {
            // Subscribe to tracking events
            observerBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;
        }
        else
        {
            Debug.LogError($"[VuforiaCardTracker] ObserverBehaviour not found on {gameObject.name}!");
        }
        
        // Validate configuration
        if (string.IsNullOrEmpty(cardName))
        {
            Debug.LogWarning($"[VuforiaCardTracker] Card name not set on {gameObject.name}");
        }
        
        if (modelPrefab == null)
        {
            Debug.LogWarning($"[VuforiaCardTracker] Model prefab not assigned for card: {cardName}");
        }
    }
    
    void OnDestroy()
    {
        // Unsubscribe from events
        if (observerBehaviour)
        {
            observerBehaviour.OnTargetStatusChanged -= OnTargetStatusChanged;
        }
    }
    
    /// <summary>
    /// Callback ketika status tracking berubah
    /// </summary>
    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus targetStatus)
    {
        var status = targetStatus.Status;
        
        if (status == Status.TRACKED || status == Status.EXTENDED_TRACKED)
        {
            OnTrackingFound();
        }
        else if (status == Status.NO_POSE)
        {
            OnTrackingLost();
        }
    }
    
    /// <summary>
    /// Dipanggil ketika kartu terdeteksi
    /// </summary>
    private void OnTrackingFound()
    {
        if (isTracking) return;
        
        isTracking = true;
        Debug.Log($"[VuforiaCardTracker] Card detected: {cardName} ({cardType})");
        
        // Spawn 3D model jika belum ada
        if (spawnedModel == null && modelPrefab != null)
        {
            SpawnModel();
        }
        
        // Show model
        if (spawnedModel != null)
        {
            spawnedModel.SetActive(true);
        }
        
        // Notify CardSequenceValidator
        CardSequenceValidator validator = FindObjectOfType<CardSequenceValidator>();
        if (validator != null)
        {
            validator.OnCardDetected(this);
        }
    }
    
    /// <summary>
    /// Dipanggil ketika kartu hilang dari tracking
    /// </summary>
    private void OnTrackingLost()
    {
        if (!isTracking) return;
        
        isTracking = false;
        Debug.Log($"[VuforiaCardTracker] Card lost: {cardName}");
        
        // Hide model (jangan destroy agar bisa reuse)
        if (spawnedModel != null)
        {
            spawnedModel.SetActive(false);
        }
        
        // Notify CardSequenceValidator
        CardSequenceValidator validator = FindObjectOfType<CardSequenceValidator>();
        if (validator != null)
        {
            validator.OnCardLost(this);
        }
    }
    
    /// <summary>
    /// Spawn 3D model di atas kartu
    /// </summary>
    private void SpawnModel()
    {
        spawnedModel = Instantiate(modelPrefab, transform);
        spawnedModel.transform.localPosition = modelOffset;
        spawnedModel.transform.localRotation = Quaternion.identity;
        spawnedModel.transform.localScale = Vector3.one * modelScale;
        
        Debug.Log($"[VuforiaCardTracker] Model spawned for {cardName} at position {modelOffset}");
    }
    
    /// <summary>
    /// Get status tracking saat ini
    /// </summary>
    public bool IsTracking()
    {
        return isTracking;
    }
    
    /// <summary>
    /// Get card info untuk debugging
    /// </summary>
    public string GetCardInfo()
    {
        return $"{cardName} ({cardType}) - Tracking: {isTracking}";
    }
}
