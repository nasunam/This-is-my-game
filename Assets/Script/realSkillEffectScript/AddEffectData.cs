using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

[CreateAssetMenu(fileName = "AddEffect", menuName = "技能效果/效果/效果添加/持续效果")]
public class AddEffectData : SkillEffectData
{
    [SerializeField, Tooltip("攻击力增加")]
    private float attackBonus;
    [SerializeField, Tooltip("攻击次数增加")]
    private float attackCountBonus;
    [SerializeField, Tooltip("攻击范围增加")]
    private float attackRangeBonus;
    public override void Execute(SkillContext context)
    {
        // 优先使用指定的目标
        GameObject targetObj = context.target != null ? context.target : context.caster;
        if (targetObj == null)
        {
            Debug.LogWarning("AddEffectData: 缺少有效目标对象！");
            return;
        }
        // 通过接口获取可修改的属性组件
        IModifiableStats stats = targetObj.GetComponent<IModifiableStats>();
        if (stats == null)
        {
            Debug.LogWarning($"AddEffectData: 目标 {targetObj.name} 未实现 IModifiableStats 接口！");
            return;
        }
        // 应用属性增益
        stats.ModifyAttack(attackBonus);
        stats.ModifyAttackCount(attackCountBonus);
        stats.ModifyAttackRange(attackRangeBonus);
    }
}
