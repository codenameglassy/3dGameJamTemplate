using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI scoreText_Gameover;
    [SerializeField] private TextMeshProUGUI multiplierText;

    private Tween scoreTween;
    private Tween multiplierTween;

    private Vector3 scoreTextScale;
    private Vector3 multiplierTextScale;
    private Quaternion multipierTextRotation;

    private void OnDisable()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged -= UpdateScoreUI;
            ScoreManager.Instance.OnMultiplierChanged -= UpdateMultiplierUI;
        }
    }

    private void Start()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged += UpdateScoreUI;
            ScoreManager.Instance.OnMultiplierChanged += UpdateMultiplierUI;

            // Initialize UI with current values
            UpdateScoreUI(ScoreManager.Instance.CurrentScore);
            UpdateMultiplierUI(ScoreManager.Instance.CurrentMultiplier);
            scoreTextScale = scoreText.transform.localScale;
            multiplierTextScale = multiplierText.transform.localScale;
            multipierTextRotation = multiplierText.transform.localRotation;
        }
    }

    private void UpdateScoreUI(int newScore)
    {
        Debug.Log($"UI Updated Score: {newScore}");
        scoreText.text = $"Score: {newScore}";

        if(scoreText_Gameover != null)
        scoreText_Gameover.text = $"Current Score: {newScore}";


        // Punch scale
        scoreText.transform.DOPunchScale(Vector3.one * 0.3f, 0.3f, 8, 0.5f);

        // Flash green
        scoreText.DOColor(Color.green, 0.15f).OnComplete(() =>
            scoreText.DOColor(Color.white, 0.15f).OnComplete(() => {
                scoreText.transform.DOScale(scoreTextScale, .2f);
            }));

        // Shake panel slightly
        //transform.DOShakeScale(0.2f, 0.1f, 6, 90f, true);
    }

    private void UpdateMultiplierUI(int newMultiplier)
    {
        Debug.Log($"UI Updated Multiplier: {newMultiplier}");

        multiplierText.text = $"x{newMultiplier}";

        // Kill old tween if still running
        multiplierTween?.Kill();

        // Punch scale (stronger if multiplier > 1)
        float punchIntensity = newMultiplier > 1 ? 0.5f : 0.2f;
        multiplierTween = multiplierText.transform.DOPunchScale(Vector3.one * punchIntensity, 0.3f, 8, 0.5f);

        if (newMultiplier > 1)
        {
            // Yellow flash when multiplier active
            multiplierText.DOColor(Color.yellow, 0.15f).OnComplete(() =>
                multiplierText.DOColor(Color.white, 0.15f));

            // Glow effect (scale up then back down)
            multiplierText.transform.DOScale(1.3f, 0.2f).SetLoops(2, LoopType.Yoyo).OnComplete(()=> {
                multiplierText.transform.DOScale(multiplierTextScale, .2f);
            });

            // Optional shake for extra feedback
            multiplierText.transform.DOShakeRotation(0.3f, new Vector3(0, 0, 20), 10, 90f).OnComplete(() => {
                multiplierText.transform.DORotateQuaternion(multipierTextRotation, .2f);
            }); ;
        }

    }

    private void DoMultiplierFeedback(
        float punchIntensity,
        Color flashColor,
        float scaleSize,
        bool shake = false,
        bool glow = false,
        bool rotateShake = false)
    {
        // Punch pop
        multiplierTween = multiplierText.transform.DOPunchScale(Vector3.one * punchIntensity, 0.3f, 8, 0.5f);

        // Flash color
        multiplierText.DOColor(flashColor, 0.15f).OnComplete(() =>
            multiplierText.DOColor(Color.white, 0.2f));

        // Glow (scale up and down)
        if (glow)
        {
            multiplierText.transform.DOScale(scaleSize, 0.2f).SetLoops(2, LoopType.Yoyo);
        }

        // Shake (position jitter)
        if (shake)
        {
            multiplierText.transform.DOShakePosition(0.3f, strength: new Vector3(5f, 0, 0), vibrato: 10);
        }

        // Rotate shake (like a vibrating coin)
        if (rotateShake)
        {
            multiplierText.transform.DOShakeRotation(0.4f, new Vector3(0, 0, 20), 10, 90f);
        }
    }
}
