using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSkill", menuName = "技能系统/技能数据")]
public class SkillData : ScriptableObject
{
    [Header("基本信息")]
    public string skillName = "澄净闪耀";
    public Sprite icon;
    [Header("数值配置")]
    public SkillStats stats;
    [Header("效果列表")]
    public SkillEffectData[] effects;
    [Header("动画表现")]
    public string castAnimationTrigger = "Cast";       // 施法动作的 Animator Trigger 名
    public string hitAnimationTrigger = "Hit";         // 敌人受击动画的 Trigger 名
    [Header("特效预制体")]
    public GameObject castVFXPrefab;                   // 施法时在施法者身上生成的特效
    public GameObject hitVFXPrefab;                    // 命中目标时生成的特效
    public bool attachHitVFXToTarget = false;          // 命中特效是否跟随目标
    [Header("音效")]
    public AudioClip castSFX;                          // 施法音效
    public AudioClip hitSFX;                           // 命中音效

    // 便捷只读属性
    public float ManaCost => stats.manaCost;
    public float Cooldown => stats.cooldown;
    public float CastTime => stats.castTime;
}
