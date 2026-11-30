using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RewardCanvasController : MonoBehaviour
{
    [Serializable]
    public struct RewardOptionUI
    {
        public Button button;
        public Image iconImage;
        public TextMeshProUGUI descriptionText;
        public TextMeshProUGUI statValueText;
    }

    [Header("Upgrade Pool (7 SOs)")]
    [SerializeField] private List<TemporalUpgradeSO> availableUpgrades = new List<TemporalUpgradeSO>();

    [Header("UI Rows (3 Options)")]
    [SerializeField] private RewardOptionUI[] optionRows = new RewardOptionUI[3];

    private readonly TemporalUpgradeSO[] _currentChoices = new TemporalUpgradeSO[3];
    private readonly List<TemporalUpgradeSO> _shufflePool = new List<TemporalUpgradeSO>();

    private void Awake()
    {
        for (int i = 0; i < optionRows.Length; i++)
        {
            int index = i;
            
            if (optionRows[i].button != null)
                optionRows[i].button.onClick.AddListener(() => SelectOption(index));
        }
    }

    public void PopulateRandomRewards()
    {
        if (availableUpgrades == null || availableUpgrades.Count < optionRows.Length)
        {
            Debug.LogWarning("[RewardCanvasController] Asigna al menos 3 ScriptableObjects en 'Available Upgrades'.");
            return;
        }

        Debug.Log("[RewardCanvasController] Llenando las 3 opciones de reward...");
        
        if (availableUpgrades == null || availableUpgrades.Count < optionRows.Length)
        {
            Debug.LogWarning("[RewardCanvasController] Asigna al menos 3 ScriptableObjects en 'Available Upgrades'.");
            return;
        }

        _shufflePool.Clear();
        _shufflePool.AddRange(availableUpgrades);

        for (int i = 0; i < optionRows.Length; i++)
        {
            int randomIndex = UnityEngine.Random.Range(i, _shufflePool.Count);
            TemporalUpgradeSO chosen = _shufflePool[randomIndex];
            _shufflePool[randomIndex] = _shufflePool[i];
            _shufflePool[i] = chosen;

            _currentChoices[i] = chosen;
            BindRowUI(optionRows[i], chosen);
        }
    }

    private void BindRowUI(RewardOptionUI row, TemporalUpgradeSO upgrade)
    {
        if (row.iconImage != null)
        {
            row.iconImage.sprite = upgrade.icon;
            row.iconImage.enabled = upgrade.icon != null;
        }

        if (row.descriptionText != null)
            row.descriptionText.text = upgrade.uiString;

        if (row.statValueText != null)
            row.statValueText.text = $"+{upgrade.GetStatIncrease():0.##}";
    }

    private void SelectOption(int index)
    {
        if (index < 0 || index >= _currentChoices.Length) return;

        TemporalUpgradeSO selectedUpgrade = _currentChoices[index];
        
        if (selectedUpgrade == null) return;

        Debug.Log($"<color=lime><b>[Reward]</b></color> Elegiste: <b>{selectedUpgrade.statToBuff}</b> (+{selectedUpgrade.GetStatIncrease():0.##})");
        GameEvents.OnTemporalUpgradeSelected?.Invoke(selectedUpgrade);

        if (GameUIManager.Instance != null) GameUIManager.Instance.ShowHUD();
    }
}
