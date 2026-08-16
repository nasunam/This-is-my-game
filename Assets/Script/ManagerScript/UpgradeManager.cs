using System.Collections;
using System.Collections.Generic;
// using UnityEditor.Search;
using UnityEngine;
using UnityEngine.Events;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance;
    [Header("可选升级池")]
    [SerializeField] private List<UpgradeData> allUpgrades;
    [Range(1, 6)]
    [SerializeField] private int choicesPerLevel = 3;
    [Header("UI 画面引用")]
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private UpgradeOptionUI[] optionSlots; // 预置3个选项UI
    // 当前待处理的升级数据和选择回调
    private List<UpgradeData> currentChoices;
    private System.Action<UpgradeData> onChoiceSelected;
    private PlayerUpgradeHandler upgradeHandler;
    private PlayerExperience playerExperience;
    private void Awake()
    {
        Instance = this;
        upgradePanel.SetActive(false);
    }
    private void Start()
    {
        StartCoroutine(WaitForPlayer());
    }
    IEnumerator WaitForPlayer()
    {
        
        // 等待玩家生成
        while (PlayerInstance.gameObject == null)
        {
            yield return null;
        }
        // 从playerInstance中获取所需组件
        upgradeHandler = PlayerInstance.gameObject.GetComponent<PlayerUpgradeHandler>();
        playerExperience = PlayerInstance.gameObject.GetComponent<PlayerExperience>();
        if (upgradeHandler == null)
            Debug.LogError("UpgradeManager: 玩家身上找不到 PlayerUpgradeHandler 组件！");
        if (playerExperience == null)
            Debug.LogError("UpgradeManager: 玩家身上找不到 PlayerExperience 组件！");
        if (playerExperience != null)
        {
            playerExperience.OnLevelUp.AddListener(StartUpgrade);
            Debug.Log("UpgradeManager: 成功绑定 PlayerExperience.OnLevelUp");
        }
    }
    /// <summary>
    /// 当玩家升级时由 PlayerExperience 的 OnLevelUp 事件调用
    /// </summary>
    public void StartUpgrade()
    {
        // 随机抽取选项
        currentChoices = GetRandomUpgrades(choicesPerLevel);
        // 显示UI
        ShowUpgradeUI(currentChoices);
    }
    List<UpgradeData> GetRandomUpgrades(int count)
    {
        // 简单随机不重复抽取
        List<UpgradeData> pool = allUpgrades.FindAll(u => upgradeHandler.CanSelectUpgrade(u.upgradeName));
        List<UpgradeData> selected = new List<UpgradeData>();
        for (int i = 0; i < count && pool.Count > 0; i++)
        {
            int index = Random.Range(0, pool.Count);
            selected.Add(pool[index]);
            pool.RemoveAt(index);
        }
        return selected;
    }
    void ShowUpgradeUI(List<UpgradeData> choices)
    {
        // 暂停游戏
        Time.timeScale = 0f;
        upgradePanel.SetActive(true);
        // 填充选项UI
        for (int i = 0; i < optionSlots.Length; i++)
        {
            if (i < choices.Count)
            {
                optionSlots[i].Setup(choices[i], OnUpgradeSelected);
                optionSlots[i].gameObject.SetActive(true);
            }
            else
            {
                optionSlots[i].gameObject.SetActive(false);
            }
        }
    }
    void OnUpgradeSelected(UpgradeData chosen)
    {
        // 应用升级效果
        ApplyUpgrade(chosen);
        // 关闭UI
        upgradePanel.SetActive(false);
        Time.timeScale = 1f;
    }
    void ApplyUpgrade(UpgradeData data)
    {
        if (upgradeHandler != null)
        {
            upgradeHandler.ApplyUpgrade(data);  // 应用升级
        }
        else
        {
            Debug.LogError("PlayerUpgradeHandler 为空，无法应用升级！");
        }
        Debug.Log($"Applied upgrade: {data.upgradeName}");
    }
}
