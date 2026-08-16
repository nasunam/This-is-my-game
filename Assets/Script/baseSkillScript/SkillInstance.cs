using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SkillInstance
{
    public SkillData Data { get; private set; }
    public float RemainingCooldown { get; private set; }
    public bool IsOnCooldown => RemainingCooldown > 0;
    public bool IsCasting { get; private set; }
    public SkillContext CurrentContext { get; private set; }
    private readonly PlayerAttributes ownerAttributes;
    private readonly MonoBehaviour ownerBehaviour;
    // 事件
    public event Action OnCastStarted; // 开始吟唱(冷却/魔力检查)
    public event Action OnCastCompleted; // 吟唱完成，效果即将执行
    public event Action OnCastPerformed; // 所有效果执行完毕

    public SkillInstance(SkillData data, PlayerAttributes attributes, MonoBehaviour behaviour)
    {
        Data = data;
        ownerAttributes = attributes;
        ownerBehaviour = behaviour;
    }
    public bool CanUse() // 检查能否生效
    {
        return (!IsOnCooldown && ownerAttributes.HasEnoughMana(Data.ManaCost));
    }
    public void Use() // 执行生效
    {
        if (!CanUse() || IsCasting) return;
        IsCasting = true;
        OnCastStarted?.Invoke(); // 表现层播放动画
        ownerBehaviour.StartCoroutine(CastRoutine());
    }
    IEnumerator CastRoutine()
    {
        // 吟唱等待
        if (Data.CastTime > 0)
            yield return new WaitForSeconds(Data.CastTime);
        // 消耗资源
        ownerAttributes.ConsumeMana(Data.ManaCost);
        RemainingCooldown = Data.Cooldown;
        // 构建上下文
        CurrentContext= new SkillContext
        {
            caster = ownerBehaviour.gameObject,
            centerPoint = ownerBehaviour.transform.position,
            stats = Data.stats
        };
        // 执行效果前的通知表现层
        OnCastCompleted?.Invoke(); // 开始施法动作、音效
        foreach(var effect in Data.effects)
        {
            effect.Execute(CurrentContext);
        }
        // 效果执行完毕
        OnCastCompleted?.Invoke(); // 收尾粒子、结束动画
        IsCasting = false;
        CurrentContext = null;
    }
    public void UpdateCooldown(float delta)
    {
        if (RemainingCooldown > 0)
            RemainingCooldown -= delta;
    }
}
