using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "TemporalUpgradeSO", menuName = "Scriptable Objects/TemporalUpgradeSO")]
public class TemporalUpgradeSO : ScriptableObject
{
    public enum Stats
    {
        JumpForce,
        DashForce,
        ExtraJump,
        Heal,
        DamageBoost,
        MaxHealth,
        WalkSpeed
    }

    [Header("Code")]
    public Stats statToBuff;
    public float statIncrease;

    [Header("UI")]
    public Sprite icon;
    public string uiString;

    public float GetStatIncrease()
    {
        return statIncrease;
    }

    public int GetStatIncreaseAsInt()
    {
        return Mathf.RoundToInt(statIncrease);
    }
}