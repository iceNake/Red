using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDCanvasController : MonoBehaviour
{
    [Header("Health UI")]
    [SerializeField] private Image healthFillImage;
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
        if (healthFillImage != null)
            healthFillImage.fillAmount = maxHealth > 0f ? (currentHealth / maxHealth) : 0f;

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
