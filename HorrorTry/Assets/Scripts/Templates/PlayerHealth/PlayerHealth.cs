using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("UI")]
    public Image hpFillImage;        // fill image
    public RectTransform hpBar;      // parent bar for feedbacks

    [Header("Feedback Colors")]
    public Color healthyColor = Color.green;
    public Color midColor = Color.yellow;
    public Color lowColor = Color.red;

    [Header("Feedback Settings")]
    public float tweenDuration = 0.4f;
    public float punchScale = 0.2f;
    public float punchDuration = 0.2f;



    private void Start()
    {
        currentHealth = maxHealth;
        UpdateUI(true);
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateUI();

        // Feedback on damage
        hpBar.DOPunchScale(Vector3.one * punchScale, punchDuration, 5, 0.7f);

        if (currentHealth <= 0)
        {
            OnDeath();
        }
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateUI();

        // Nice bounce feedback on heal
        hpBar.DOPunchScale(Vector3.one * (punchScale * 1.2f), punchDuration, 5, 1f);
    }

    private void UpdateUI(bool instant = false)
    {
        float fillValue = currentHealth / maxHealth;

        if (instant)
        {
            hpFillImage.fillAmount = fillValue;
            hpFillImage.color = GetColor(fillValue);
        }
        else
        {
            // Smooth fill tween
            hpFillImage.DOFillAmount(fillValue, tweenDuration).SetEase(Ease.OutCubic);

            // Smooth color tween
            hpFillImage.DOColor(GetColor(fillValue), tweenDuration);
        }
    }

    private Color GetColor(float fill)
    {
        if (fill > 0.6f) return healthyColor;
        if (fill > 0.3f) return midColor;
        return lowColor;
    }

    private void OnDeath()
    {
        Debug.Log("💀 Player Dead!");
        // Add death feedback (fade out, shake, etc.)
        hpBar.DOKill(true);
        hpBar.DOPunchScale(Vector3.one * punchScale, punchDuration, 5, 0.7f);

    }
}
