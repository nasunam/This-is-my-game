using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSkillStats", menuName = "技能系统/技能数值")]
public class SkillStats : ScriptableObject
{
    [Header("消耗与冷却")]
    public float manaCost = 10f;
    public float cooldown = 2f;
    [Header("施法")]
    public float castTime = 0f;
    [Header("伤害")]
    public float baseDamage = 20f;
    [Header("范围")]
    public float rangeRadius = 3f;
}
