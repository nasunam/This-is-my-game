using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LimitAddEffect", menuName = "技能效果/效果/效果添加/限时效果")]
public class LimitAddEffect : SkillEffectData
{
    [SerializeField, Tooltip("攻击力增加")]
    private float attackBonus;
    [SerializeField, Tooltip("攻击速度增加")]
    private float attackIntervalBonus;
    [SerializeField, Tooltip("暴击率增加")]
    private float CritChanceBonus;
    [SerializeField, Tooltip("持续时间")]
    private float duration = 10f;
    public override void Execute(SkillContext context)
    {
        GameObject targetObj = context.target != null ? context.target : context.caster;
        if (targetObj == null)
            return;
        IModifiableStats stats = targetObj.GetComponent<IModifiableStats>();
        if (stats == null)
            return;
        // 保存原始攻击间隔
        float originalInterval = stats.AttackInterval;   // 需要接口暴露这个属性
                                                         // 保存其他原始值
        float originalAttack = stats.Attack;
        float originalCrit = stats.CritChance;
        // 生效加成
        stats.ModifyAttack(attackBonus);
        stats.ModifyAttackIntervalMultiplier(attackIntervalBonus);
        stats.ModifyCritChance(CritChanceBonus);
        // 到期撤销
        if (duration > 0f)
        {
            TimedEffectRunner.Instance.StartCoroutine(RevertAfterDelay(targetObj, originalAttack, originalInterval, originalCrit, duration));
        }
    }
    IEnumerator RevertAfterDelay(GameObject target, float originalAttack, float originalInterval, float originalCrit, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        if (target == null)
            yield break;
        IModifiableStats stats = target.GetComponent<IModifiableStats>();
        if (stats == null)
        {
            Debug.LogWarning("撤销时目标身上没有 IModifiableStats 组件");
            yield break;
        }
        // 撤销加成
        Debug.Log("正在撤销加成");
        // 加法用负数撤销
        stats.ModifyAttack(-attackBonus);
        stats.ModifyCritChance(-CritChanceBonus);
        // 乘法用 Set 恢复原值
        stats.SetAttackInterval(originalInterval);
    }
}
