using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunBulletBehaviour : BulletBehaviour
{
    public override void OnHit(Collider2D enemy)
    {
        // 1. 从 PlayerStats 获取属性
        var stats = PlayerInstance.Stats;
        if (stats == null) return;

        float critChance = stats.CritChance;
        float critMultiplier = stats.CritMultiplier;

        // 2. 计算伤害
        float baseDamage = GetBaseDamage();
        bool isCrit = Random.value < critChance;
        float finalDamage = isCrit ? baseDamage * critMultiplier : baseDamage;

        // 3. 造成伤害
        DealDamage(enemy, finalDamage);

        // 4. 特效类型
        EffectType type = isCrit ? EffectType.GunnerCritHit : EffectType.GunnerHit;
        SpawnHitEffect(transform.position, type);
    }
}
