using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SkillSlotUI : MonoBehaviour
{
    [Header("UI组件")]
    [SerializeField] private Image iconImage; // 技能图标
    [SerializeField] private Image cooldownOverlay; // 冷却遮罩
    [SerializeField] private TextMeshProUGUI cooldownText; // 剩余秒数文本
    [SerializeField] private TextMeshProUGUI keyText; // 按键提示
    private SkillData skillData;
    private float maxCooldown;

    public void Initialize(SkillData data, string keyDisplay = "")
    {
        skillData = data;
        maxCooldown = data.Cooldown;
        if (iconImage != null && data.icon != null)
            iconImage.sprite = data.icon;
        if (cooldownOverlay != null)
            cooldownOverlay.fillAmount = 0f; // 初始无冷却
        if (cooldownText != null)
            cooldownText.text = "";
        if (keyText != null)
            keyText.text = keyDisplay;
    }
    public void UpdateSlot(PlayerSkillManager manager, int index) // 每帧从PlayerSkillManager获取冷却信息
    {
        if (manager == null || skillData == null) return;
        float remaining = manager.GetCooldownPercent(index); // 返回技能冷却进度
        float totalCooldown = manager.equippedSkills[index].Cooldown; // 公共字段
        // 更新遮罩
        if (cooldownOverlay != null)
            cooldownOverlay.fillAmount = remaining;
        // 更新读秒
        if (cooldownText != null)
        {
            float seconds = remaining * totalCooldown;
            cooldownText.text = remaining > 0 ? seconds.ToString("0.0") : "";
        }
        // 技能是否可用，调整图标透明度
        if (iconImage != null)
        {
            Color c = iconImage.color;
            c.a = manager.GetCooldownPercent(index) > 0 ? 0.5f : 1f;
            iconImage.color = c;
        }
    }
}
