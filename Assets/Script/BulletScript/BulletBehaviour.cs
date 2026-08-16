using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 子弹行为抽象基类。
/// 为什么用抽象类而不是接口？
/// 1. 它需要挂载在子弹预制体上（继承MonoBehaviour）。
/// 2. 它可以提供公共方法（如  计算伤害、生成特效），子类直接复用。
/// 3. 不同子弹只需重写 OnHit 方法，定制自己的“命中逻辑”。
/// </summary>
public abstract class BulletBehaviour : MonoBehaviour
{
    /// <summary>
    /// 子弹命中敌人时，由 BulletManager 调用。
    /// 子类必须实现此方法，并在其中决定：伤害计算、是否暴击、特效类型、特效位置。
    /// </summary>
    public abstract void OnHit(Collider2D enemy);

    // ---------- 以下为子类共用的工具方法（protected） ----------

    /// <summary> 从PlayerStats获取当前攻击力 </summary>
    protected float GetBaseDamage()
    {
        return PlayerInstance.Stats != null ? PlayerInstance.Stats.Attack : 0f;
    }

    /// <summary> 通过接口对敌人造成伤害（不依赖具体EnemyHealth类型） </summary>
    protected void DealDamage(Collider2D enemy, float damage)
    {
        var damageable = enemy.GetComponent<IEnemyDamageable>();
        damageable?.TakeDamage(damage);  // 如果敌人实现了该接口，就调用
    }

    /// <summary> 通过特效工厂生成特效（位置和类型由子类决定） </summary>
    protected void SpawnHitEffect(Vector3 position, EffectType type)
    {
        if (EffectFactory.Instance != null)
            EffectFactory.Instance.SpawnEffect(position, type);
        else
            Debug.LogWarning("EffectFactory.Instance 为空！");
    }
}
