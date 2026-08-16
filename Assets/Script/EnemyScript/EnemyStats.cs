using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EnemyStats : MonoBehaviour
{
    [Header("基础属性")]
    public float baseMaxHealth = 10f;
    public float baseContactDamage = 1f;
    public float baseExpValue = 5f;
    public float baseShootDamage = 1f;
    // 实际属性(由波次初始化)
    public float MaxHealth { get; private set; }
    public float CurrentHealth { get; set; }
    public float Damage { get; private set; }
    public float ExpValue { get; private set; }
    public float ShootDamage { get; private set; }
    public UnityEvent OnDeath = new UnityEvent();
    private void Awake()
    {
        // 给默认值防止未初始化报错
        MaxHealth = baseMaxHealth;
        Damage = baseContactDamage;
        ExpValue = baseExpValue;
        CurrentHealth = MaxHealth;
        ShootDamage = baseShootDamage;
    }
    /// <summary>
    /// 生成时由 WaveManager 调用，传入当前波次
    /// </summary>
    public void Initialize(int waveNumber)
    {
        MaxHealth = baseMaxHealth;
        Damage = baseContactDamage;
        ExpValue = baseExpValue;
        CurrentHealth = MaxHealth;
        ShootDamage = baseShootDamage;
        // 通知其他组件重置状态
        SendMessage("OnReset", SendMessageOptions.DontRequireReceiver);
    }
    public void TakeDamage(float amount)
    {
        CurrentHealth -= amount;
        if (CurrentHealth <= 0f)
        {
            CurrentHealth = 0f;
            OnDeath?.Invoke();
        }
    }
}
