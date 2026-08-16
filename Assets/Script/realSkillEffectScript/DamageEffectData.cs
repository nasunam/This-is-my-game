using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DamageEffect", menuName = "技能效果/效果/范围伤害")]
public class DamageEffectData : SkillEffectData
{
    public override void Execute(SkillContext context)
    {
        float radius = context.stats.rangeRadius;
        float damage = context.stats.baseDamage;
        // 以centerPoint为原点检测敌人
        Collider2D[] hits = Physics2D.OverlapCircleAll(context.centerPoint, radius);
        foreach (Collider2D hit in hits)
        {
            EnemyHealth health = hit.GetComponent<EnemyHealth>();
            if (health != null)
            {
                health.TakeDamage(damage);
                context.onEffectApplied?.Invoke(new EffectAppliedInfo
                {
                    position = hit.transform.position,
                    value = damage,
                    type = skillEffectType.Damage,
                    target = hit.gameObject
                });
            }
        }
    }
}
