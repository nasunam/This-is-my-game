using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PlayerExperience : MonoBehaviour
{
    [Header("经验设置")]
    [SerializeField] private float baseExpToLevel = 50f;
    [SerializeField] private float expIncreasePerLevel = 20f;
    [SerializeField] private int maxLevel = 100;
    private float currentExp;
    private int currentLevel = 1;
    private float expToNextLevel;
    public float CurrentExp => currentExp;
    public float ExpToNextLevel => expToNextLevel;
    public int CurrentLevel => currentLevel;
    // 升级事件
    public UnityEvent OnLevelUp;
    private PlayerUpgradeHandler upgradeHandler;
    private void Start()
    {
        expToNextLevel = baseExpToLevel;
    }
    public void AddExp(float amount)
    {
        if (upgradeHandler != null && !upgradeHandler.HasAvailableUpgrades())
            return;
        Debug.Log($"获得经验: {amount}, 当前经验: {currentExp}, 升级需要: {expToNextLevel}, 等级: {currentLevel}");
        currentExp += amount;
        CheckLevelUp();
    }
    private void CheckLevelUp()
    {
        if (upgradeHandler != null && !upgradeHandler.HasAvailableUpgrades())
        {
            currentExp = Mathf.Min(currentExp, expToNextLevel - 1f);
            return;
        }
        while (currentExp >= expToNextLevel && currentLevel < maxLevel)
        {
            currentExp -= expToNextLevel;
            currentLevel++;
            UpdateExpToNextLevel();
            // 触发升级事件
            OnLevelUp?.Invoke();
            if (upgradeHandler != null && !upgradeHandler.HasAvailableUpgrades())
                break;
        }
        // 达到最大值
        if (currentLevel >= maxLevel)
        {
            currentExp = 0;
        }
        else if (upgradeHandler != null && !upgradeHandler.HasAvailableUpgrades())
        {
            currentExp = Mathf.Min(currentExp, expToNextLevel - 1f);
        }
    }
    private void UpdateExpToNextLevel()
    {
        expToNextLevel = baseExpToLevel + (currentLevel - 1) * expIncreasePerLevel;
    }
    public float GetLevelProgress()
    {
        return currentExp / expToNextLevel;
    }
}
