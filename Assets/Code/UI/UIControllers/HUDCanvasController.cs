using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDCanvasController : MonoBehaviour
{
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
    }

    private void OnEnable()
    {
        GameEvents.OnPlayerHealthChanged += UpdateHealthUI;
        GameEvents.OnComboChanged += UpdateComboUI;
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerHealthChanged -= UpdateHealthUI;
        GameEvents.OnComboChanged -= UpdateComboUI;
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
}
