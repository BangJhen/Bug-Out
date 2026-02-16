using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Script untuk validasi sequence kartu yang disusun pemain
/// Menghitung RAM usage dan memberikan visual feedback
/// </summary>
public class CardSequenceValidator : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Text untuk menampilkan sequence kartu")]
    public Text sequenceText;
    
    [Tooltip("Text untuk menampilkan RAM usage")]
    public Text ramUsageText;
    
    [Tooltip("Image indicator untuk valid/invalid sequence")]
    public Image validationIndicator;
    
    [Header("Validation Colors")]
    public Color validColor = Color.green;
    public Color invalidColor = Color.red;
    public Color neutralColor = Color.yellow;
    
    [Header("RAM Configuration")]
    [Tooltip("RAM cost untuk setiap tipe kartu")]
    public int commandCardRAM = 1;
    public int logicCardRAM = 2;
    public int glitchCardRAM = 3;
    public int maxRAM = 10;
    
    // Private variables
    private List<VuforiaCardTracker> detectedCards = new List<VuforiaCardTracker>();
    private int currentRAMUsage = 0;
    private bool isSequenceValid = true;
    
    void Start()
    {
        UpdateUI();
    }
    
    /// <summary>
    /// Dipanggil ketika kartu terdeteksi
    /// </summary>
    public void OnCardDetected(VuforiaCardTracker card)
    {
        if (!detectedCards.Contains(card))
        {
            detectedCards.Add(card);
            Debug.Log($"[CardSequenceValidator] Card added to sequence: {card.cardName}");
            
            // Update RAM usage
            CalculateRAMUsage();
            
            // Validate sequence
            ValidateSequence();
            
            // Update UI
            UpdateUI();
        }
    }
    
    /// <summary>
    /// Dipanggil ketika kartu hilang dari tracking
    /// </summary>
    public void OnCardLost(VuforiaCardTracker card)
    {
        if (detectedCards.Contains(card))
        {
            detectedCards.Remove(card);
            Debug.Log($"[CardSequenceValidator] Card removed from sequence: {card.cardName}");
            
            // Update RAM usage
            CalculateRAMUsage();
            
            // Validate sequence
            ValidateSequence();
            
            // Update UI
            UpdateUI();
        }
    }
    
    /// <summary>
    /// Hitung total RAM usage berdasarkan kartu yang terdeteksi
    /// </summary>
    private void CalculateRAMUsage()
    {
        currentRAMUsage = 0;
        
        foreach (var card in detectedCards)
        {
            switch (card.cardType)
            {
                case VuforiaCardTracker.CardType.Command:
                    currentRAMUsage += commandCardRAM;
                    break;
                case VuforiaCardTracker.CardType.Logic:
                    currentRAMUsage += logicCardRAM;
                    break;
                case VuforiaCardTracker.CardType.Glitch:
                    currentRAMUsage += glitchCardRAM;
                    break;
            }
        }
        
        Debug.Log($"[CardSequenceValidator] Current RAM usage: {currentRAMUsage}/{maxRAM}");
    }
    
    /// <summary>
    /// Validasi sequence kartu
    /// Cek apakah sequence valid (misal: Loop harus punya closing, RAM tidak over limit)
    /// </summary>
    private void ValidateSequence()
    {
        isSequenceValid = true;
        
        // Rule 1: RAM tidak boleh melebihi limit
        if (currentRAMUsage > maxRAM)
        {
            isSequenceValid = false;
            Debug.LogWarning($"[CardSequenceValidator] RAM over limit! {currentRAMUsage}/{maxRAM}");
        }
        
        // Rule 2: Cek apakah ada Loop card tanpa closing (future enhancement)
        // TODO: Implement loop bracket validation
        
        // Rule 3: Cek apakah ada Function card yang valid (future enhancement)
        // TODO: Implement function validation
        
        Debug.Log($"[CardSequenceValidator] Sequence valid: {isSequenceValid}");
    }
    
    /// <summary>
    /// Update UI untuk menampilkan sequence dan RAM usage
    /// </summary>
    private void UpdateUI()
    {
        // Update sequence text
        if (sequenceText != null)
        {
            if (detectedCards.Count == 0)
            {
                sequenceText.text = "No cards detected";
            }
            else
            {
                string sequence = "Sequence: ";
                foreach (var card in detectedCards)
                {
                    sequence += $"{card.cardName} → ";
                }
                sequence = sequence.TrimEnd(' ', '→', ' ');
                sequenceText.text = sequence;
            }
        }
        
        // Update RAM usage text
        if (ramUsageText != null)
        {
            ramUsageText.text = $"RAM: {currentRAMUsage}/{maxRAM}";
            
            // Change color based on usage
            if (currentRAMUsage > maxRAM)
            {
                ramUsageText.color = invalidColor;
            }
            else if (currentRAMUsage > maxRAM * 0.7f)
            {
                ramUsageText.color = neutralColor;
            }
            else
            {
                ramUsageText.color = validColor;
            }
        }
        
        // Update validation indicator
        if (validationIndicator != null)
        {
            if (detectedCards.Count == 0)
            {
                validationIndicator.color = neutralColor;
            }
            else
            {
                validationIndicator.color = isSequenceValid ? validColor : invalidColor;
            }
        }
    }
    
    /// <summary>
    /// Clear semua detected cards (untuk reset)
    /// </summary>
    public void ClearSequence()
    {
        detectedCards.Clear();
        currentRAMUsage = 0;
        isSequenceValid = true;
        UpdateUI();
        Debug.Log("[CardSequenceValidator] Sequence cleared");
    }
    
    /// <summary>
    /// Get current sequence untuk debugging
    /// </summary>
    public List<string> GetCurrentSequence()
    {
        List<string> sequence = new List<string>();
        foreach (var card in detectedCards)
        {
            sequence.Add(card.cardName);
        }
        return sequence;
    }
    
    /// <summary>
    /// Check apakah sequence valid
    /// </summary>
    public bool IsSequenceValid()
    {
        return isSequenceValid && detectedCards.Count > 0;
    }
}
