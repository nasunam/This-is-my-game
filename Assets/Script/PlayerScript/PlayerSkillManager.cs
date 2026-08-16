using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSkillManager : MonoBehaviour
{
    [SerializeField] private SkillPresenter skillPresenter;
    public SkillData[] equippedSkills;
    private SkillInstance[] skillInstances;
    private PlayerAttributes attributes;
    public KeyCode[] skillKeys;
    private void Awake()
    {
        attributes = GetComponent<PlayerAttributes>();
        skillPresenter = GetComponent<SkillPresenter>();
        skillInstances = new SkillInstance[equippedSkills.Length];
        for (int i = 0; i < equippedSkills.Length; i++)
        {
            skillInstances[i] = new SkillInstance(equippedSkills[i], attributes, this);
        }
    }
    private void Update()
    {
        // 更新冷却
        foreach (var skill in skillInstances)
            skill.UpdateCooldown(Time.deltaTime);
        for (int i = 0; i < Mathf.Min(skillKeys.Length, skillInstances.Length); i++)
        {
            if (Input.GetKeyDown(skillKeys[i]))
                UseSkill(i);
        }
    }
    public bool UseSkill(int index)
    {
        if (index < 0 || index >= skillInstances.Length)
            return false;
        var skill = skillInstances[index];
        if (!skill.CanUse())
        {
            Debug.Log($"技能 [{skill.Data.skillName}] 无法使用：冷却={skill.IsOnCooldown}, 法力足够={attributes.HasEnoughMana(skill.Data.ManaCost)}");
            return false;
        }
        if (skillPresenter != null) skillPresenter.BindSkill(skill);
        skill.Use();
        return true;
    }
    // UI 查询冷却进度（0～1）
    public float GetCooldownPercent(int index)
    {
        if (index < 0 || index >= skillInstances.Length) return 0;
        var data = equippedSkills[index];
        var ins = skillInstances[index];
        return data.Cooldown > 0 ? ins.RemainingCooldown / data.Cooldown : 0;
    }
}
