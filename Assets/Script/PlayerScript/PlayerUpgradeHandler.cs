using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerUpgradeHandler : MonoBehaviour
{
    [System.Serializable]
    public struct UpgradeLimit
    {
        public string upgradeName;
        public int maxCount;
    }
    [Header("各升级最大次数")]
    [SerializeField] private List<UpgradeLimit> upgradeLimits = new List<UpgradeLimit>();
    private Dictionary<string, int> upgradeCounts = new Dictionary<string, int>();
    private void Awake()
    {
        foreach (var limit in upgradeLimits)
        {
            if (!upgradeCounts.ContainsKey(limit.upgradeName))
            {
                upgradeCounts[limit.upgradeName] = 0;
            }
        }
    }
    public void ApplyUpgrade(UpgradeData data)
    {
        Debug.Log($"[Upgrade] 收到升级数据：{data?.upgradeName}，效果：{data?.effectType}，值：{data?.effectValue}");
        if (data == null) return;
        string key = data.upgradeName;
        int max = GetMaxCount(key);
        if (upgradeCounts.TryGetValue(key, out int current) && current >= max)
        {
            Debug.LogWarning($"升级[{key}]已达最大次数({max})");
            return;
        }
        // 应用效果
        switch (data.effectType)
        {
            case UpgradeEffectType.AttackUp:
                PlayerStats.Instance.ModifyAttack(data.effectValue);
                break;
            case UpgradeEffectType.AttackRangeUp:
                PlayerStats.Instance.ModifyAttackRange(data.effectValue);
                break;
            case UpgradeEffectType.AttackSpeedUp:
                PlayerStats.Instance.ModifyAttackIntervalMultiplier(1f / (1f + data.effectValue));
                break;
            case UpgradeEffectType.MoveSpeedUp:
                PlayerStats.Instance.ModifyMoveSpeed(data.effectValue);
                break;
            case UpgradeEffectType.MaxHealthUp:
                PlayerStats.Instance.ModifyMaxHealth(data.effectValue);
                break;
            case UpgradeEffectType.ManaUp:
                PlayerStats.Instance.ModifyMana(data.effectValue);
                break;
            case UpgradeEffectType.ManaRateUp:
                PlayerStats.Instance.ModifyManaRate(data.effectValue);
                break;
            case UpgradeEffectType.AttackCountUp:
                PlayerStats.Instance.ModifyAttackCount(data.effectValue);
                break;
            case UpgradeEffectType.CritChanceUp:
                PlayerStats.Instance.ModifyCritChance(data.effectValue);
                break;
            case UpgradeEffectType.CritMultiplierUp:
                PlayerStats.Instance.ModifyCritMultiplier(data.effectValue);
                break;
        }
        // 更新计数
        if (upgradeCounts.ContainsKey(key))
            upgradeCounts[key]++;
        else
            upgradeCounts[key] = 1;
        Debug.Log($"升级 [{key}] 已选择 {upgradeCounts[key]}/{max} 次");
    }
    public bool CanSelectUpgrade(string upgradeName)
    {
        int max = GetMaxCount(upgradeName);
        if (upgradeCounts.TryGetValue(upgradeName, out int current))
            return current < max;
        return max > 0;
    }
    private int GetMaxCount(string upgradeName)
    {
        foreach (var limit in upgradeLimits)
            if (limit.upgradeName == upgradeName)
                return limit.maxCount;
        return 1; // 默认一次
    }
    public bool HasAvailableUpgrades()
    {
        foreach (var limit in upgradeLimits)
        {
            if (CanSelectUpgrade(limit.upgradeName))
                return true;
        }
        // 检查运行时动态添加的升级项
        foreach (var kvp in upgradeCounts)
        {
            if (!upgradeLimits.Exists(l => l.upgradeName == kvp.Key))
            {
                if (kvp.Value < GetMaxCount(kvp.Key))
                    return true;
            }
        }
        return false;
    }
}
