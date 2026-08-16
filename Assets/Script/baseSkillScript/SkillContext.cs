using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillContext
{
    public GameObject caster;
    public GameObject target;
    public Vector3 centerPoint;
    public SkillStats stats;
    public System.Action<EffectAppliedInfo> onEffectApplied;
}
// 轻量级数据载体
public struct EffectAppliedInfo
{
    public Vector3 position;
    public float value;
    public skillEffectType type;
    public GameObject target;
}
// 效果类型枚举
public enum skillEffectType
{
    Damage,
    Heal,
    Buff,
    DeBuff
}
