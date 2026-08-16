using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillSlotsUI : MonoBehaviour
{
    [Header("技能槽设置")]
    [SerializeField] private GameObject skillSlotPrefab;
    [SerializeField] private Transform skillSlotParent;
    private PlayerSkillManager skillManager;
    private SkillSlotUI[] skillSlots;
    private bool initialized;
    // 统一入口
    public void Initialize()
    {
        if (initialized) return;
        initialized = true;
        StartCoroutine(WaitForPlayer());
    }
    IEnumerator WaitForPlayer()
    {
        GameObject player = null;
        while (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
            yield return null;
        }
        skillManager = player.GetComponent<PlayerSkillManager>();
        if (skillManager == null)
            yield break;
        CreateSkillSlots();
    }
    private void Update()
    {
        if (!initialized || skillSlots == null) return;
        for (int i = 0; i < skillSlots.Length; i++)
        {
            skillSlots[i].UpdateSlot(skillManager, i);
        }
    }
    void CreateSkillSlots()
    {
        if (skillManager == null || skillSlotPrefab == null) return;
        int count = skillManager.equippedSkills.Length;
        skillSlots = new SkillSlotUI[count];
        for (int i = 0; i < count; i++)
        {
            GameObject go = Instantiate(skillSlotPrefab, skillSlotParent);
            SkillSlotUI slot = go.GetComponent<SkillSlotUI>();
            if (slot == null) slot = go.AddComponent<SkillSlotUI>();
            string keyDisplay = GetKeyDisplay(i);
            slot.Initialize(skillManager.equippedSkills[i]);
            skillSlots[i] = slot;
        }
    }
    private string GetKeyDisplay(int index)
    {
        if (skillManager.skillKeys == null || index >= skillManager.skillKeys.Length)
            return (index + 1).ToString();   // 如果没配置，则显示默认数字
        KeyCode key = skillManager.skillKeys[index];
        string keyName = key.ToString();
        // 处理字母数字键：去掉 "Alpha" 前缀
        if (keyName.StartsWith("Alpha"))
            keyName = keyName.Replace("Alpha", "");
        // 处理小键盘：去掉 "Keypad" 前缀（可选）
        else if (keyName.StartsWith("Keypad"))
            keyName = keyName.Replace("Keypad", "KP_");
        return keyName;
    }
}

