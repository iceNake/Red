using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDCanvasController : MonoBehaviour
{
    [Header("HUD Start")]
    [SerializeField] private CanvasGroup hudCanvasGroup;
    [SerializeField] private float hudFadeInDuration = 0.4f;
    
    [Header("Health UI")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TextMeshProUGUI healthText;

    [Header("Combo UI")]
    [SerializeField] private GameObject comboContainer;
    [SerializeField] private TextMeshProUGUI comboCountText;
    [SerializeField] private Image comboTimerFillImage;

    private void Awake()
    {
        if (comboContainer != null) comboContainer.SetActive(false);
        if (hudCanvasGroup != null) hudCanvasGroup.alpha = 0f;
    }

    private void OnEnable()
    {
        GameEvents.OnPlayerHealthChanged += UpdateHealthUI;
        GameEvents.OnComboChanged += UpdateComboUI;
        GameEvents.OnScreenFadeInComplete += HandleFadeInComplete;
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerHealthChanged -= UpdateHealthUI;
        GameEvents.OnComboChanged -= UpdateComboUI;
        GameEvents.OnScreenFadeInComplete -= HandleFadeInComplete;
    }

    private void UpdateHealthUI(float currentHealth, float maxHealth)
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        if (healthText != null)
            healthText.text = $"{Mathf.CeilToInt(currentHealth)} / {Mathf.CeilToInt(maxHealth)}";
    }

    private void UpdateComboUI(int comboCount, float normalizedTimer)
    {
        if (comboContainer == null) return;

        if (comboCount <= 0)
        {
            if (comboContainer.activeSelf) comboContainer.SetActive(false);
            
            return;
        }

        if (!comboContainer.activeSelf) comboContainer.SetActive(true);

        if (comboCountText != null) comboCountText.text = $"x{comboCount}";

        if (comboTimerFillImage != null) comboTimerFillImage.fillAmount = normalizedTimer;
    }
    
    private void HandleFadeInComplete()
    {
        if (hudCanvasGroup != null)
        {
            StopAllCoroutines();
            StartCoroutine(FadeInHUDRoutine());
        }
    }
    
    private IEnumerator FadeInHUDRoutine()
    {
        float elapsed = 0f;
        hudCanvasGroup.alpha = 0f;

        while (elapsed < hudFadeInDuration)
        {
            elapsed += Time.deltaTime;
            hudCanvasGroup.alpha = Mathf.Clamp01(elapsed / hudFadeInDuration);
            yield return null;
        }

        hudCanvasGroup.alpha = 1f;
    }
}
