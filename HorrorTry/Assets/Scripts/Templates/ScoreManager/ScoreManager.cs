using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;
using DG.Tweening;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    // Current score
    public int CurrentScore { get; private set; }

    // Multiplier values
    public int CurrentMultiplier { get; private set; } = 1;
    [SerializeField] private int maxMultiplier = 10;
    [SerializeField] private float multiplierDuration = 5f; // Time before multiplier resets

    private float multiplierTimer;

    // Events for UI or other systems
    public event Action<int> OnScoreChanged;
    public event Action<int> OnMultiplierChanged;

    private void Awake()
    {
        // Singleton

        Instance = this;

    }

    private void Update()
    {
        // Handle multiplier timer countdown
        if (CurrentMultiplier > 1)
        {
            multiplierTimer -= Time.deltaTime;
            if (multiplierTimer <= 0f)
            {
                ResetMultiplier();
            }
        }
    }

    /// <summary>
    /// Add score with multiplier applied.
    /// </summary>
    public void AddScore(int basePoints)
    {
        int finalPoints = basePoints * CurrentMultiplier;
        CurrentScore += finalPoints;
        Debug.Log($"Added {finalPoints}, Total Score = {CurrentScore}");
        OnScoreChanged?.Invoke(CurrentScore);
    }

    /// <summary>
    /// Increases the multiplier (resets its timer).
    /// </summary>
    public void IncreaseMultiplier(int amount = 1)
    {
        CurrentMultiplier = Mathf.Clamp(CurrentMultiplier + amount, 1, maxMultiplier);
        multiplierTimer = multiplierDuration;
        OnMultiplierChanged?.Invoke(CurrentMultiplier);
    }

    /// <summary>
    /// Resets the multiplier back to 1.
    /// </summary>
    public void ResetMultiplier()
    {
        CurrentMultiplier = 1;
        multiplierTimer = 0;
        OnMultiplierChanged?.Invoke(CurrentMultiplier);
    }

    /// <summary>
    /// Reset the entire score system.
    /// </summary>
    public void ResetScore()
    {
        CurrentScore = 0;
        ResetMultiplier();
        OnScoreChanged?.Invoke(CurrentScore);
    }
    public int GetCurrentScore()
    {
        return CurrentScore;
    }

  
}
