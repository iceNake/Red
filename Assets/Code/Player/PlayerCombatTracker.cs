using UnityEngine;

public class PlayerCombatTracker : MonoBehaviour
{
    [Header("Combo Settings")]
    [SerializeField] private float comboResetTime = 3.5f;
    [SerializeField] private bool resetComboOnDamage = true;

    public int CurrentCombo { get; private set; }
    public int MaxCombo { get; private set; }
    public float CurrentHealth { get; private set; }
    public float MaxHealth { get; private set; }

    private float _comboTimer;
    private bool _isPaused;

    private void OnEnable()
    {
        GameEvents.OnPlayerLandedHit += HandleLandedHit;
        GameEvents.OnPlayerHit += HandlePlayerDamaged;
        GameEvents.OnPlayerDied += ResetCombo;
        GameEvents.OnPlayerHealthChanged += HandleHealthChanged;
        GameEvents.OnGameStateChanged += HandleGameStateChanged;
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerLandedHit -= HandleLandedHit;
        GameEvents.OnPlayerHit -= HandlePlayerDamaged;
        GameEvents.OnPlayerDied -= ResetCombo;
        GameEvents.OnPlayerHealthChanged -= HandleHealthChanged;
        GameEvents.OnGameStateChanged -= HandleGameStateChanged;
    }

    private void Update()
    {
        if (_isPaused || CurrentCombo <= 0) return;

        _comboTimer -= Time.deltaTime;

        if (_comboTimer <= 0f)
        {
            ResetCombo();
        }
        else
        {
            float normalizedTime = Mathf.Clamp01(_comboTimer / comboResetTime);
            GameEvents.OnComboChanged?.Invoke(CurrentCombo, normalizedTime);
        }
    }

    private void HandleLandedHit()
    {
        CurrentCombo++;
        
        if (CurrentCombo > MaxCombo) MaxCombo = CurrentCombo;

        _comboTimer = comboResetTime;
        GameEvents.OnComboChanged?.Invoke(CurrentCombo, 1f);
    }

    private void HandlePlayerDamaged()
    {
        if (resetComboOnDamage) ResetCombo();
    }

    private void HandleHealthChanged(float current, float max)
    {
        CurrentHealth = current;
        MaxHealth = max;
    }

    private void HandleGameStateChanged(GameState newState)
    {
        _isPaused = (newState == GameState.Paused);

        if (newState == GameState.Generating)
        {
            MaxCombo = 0;
            ResetCombo();
        }
    }

    public void ResetCombo()
    {
        if (CurrentCombo == 0 && _comboTimer <= 0f) return;

        CurrentCombo = 0;
        _comboTimer = 0f;
        GameEvents.OnComboChanged?.Invoke(0, 0f);
    }
}
