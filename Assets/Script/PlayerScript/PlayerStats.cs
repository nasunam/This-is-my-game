using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour, IModifiableStats
{
    public static PlayerStats Instance { get; private set; }
    [Header("基础属性（初始值）")]
    [SerializeField] private float baseMaxHealth = 100f; // 基础血量
    [SerializeField] private float baseAttack = 10f; // 基础攻击力
    [SerializeField] private float baseAttackRange = 1.5f; // 基础攻击范围
    [SerializeField] private float baseAttackInterval = 0.5f;   // 数值越小攻速越快
    [SerializeField] private float baseAttackCount = 1f; // 同时攻击敌人个数
    [SerializeField] private float baseMoveSpeed = 5f; // 基础移速
    [SerializeField] private float baseMana = 100f; // 基础魔力
    [SerializeField] private float baseManaRate = 1f; // 基础魔力回复速率
    [SerializeField] private float baseCritChance = 0.02f; // 基础暴击率
    [SerializeField] private float baseCritMultiplier = 1.5f; // 基础暴击倍率
    // 当前属性
    public float MaxHealth { get; private set; }
    public float CurrentHealth { get; private set; }
    public float Attack { get; private set; }
    public float AttackRange { get; private set; }
    public float AttackCount { get; private set; }
    public float AttackInterval { get; private set; }   // 使用间隔代替攻速
    public float MoveSpeed { get; private set; }
    public float Mana { get; private set; }
    public float ManaRate { get; private set; }
    public float CritChance { get; private set; }
    public float CritMultiplier { get; private set; }
    // 属性变化事件
    public event Action<float> OnMaxHealthChanged;
    public event Action<float, float> OnHealthChanged;
    public event Action<float> OnAttackChanged;
    public event Action<float> OnAttackRangeChanged;
    public event Action<float> OnAttackIntervalChanged;
    public event Action<float> OnAttackCountChanged;
    public event Action<float> OnMoveSpeedChanged;
    public event Action<float> OnManaChanged;
    public event Action<float> OnManaRateChanged;
    public event Action<float> OnCritChanceChanged;
    public event Action<float> OnCritMultiplierChanged;
    public event Action OnDeath;
    private void Awake()
    {
        // 单例模式
        if (Instance == null)
        {
            Instance = this;
            InitializeStats();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void Initialize(CharacterData data)
    {
        baseMaxHealth = data.baseMaxHealth;
        baseAttack = data.baseAttack;
        baseAttackRange = data.baseAttackRange;
        baseAttackInterval = data.baseAttackInterval;
        baseAttackCount = data.baseAttackCount;
        baseMoveSpeed = data.baseMoveSpeed;
        baseMana = data.baseMana;
        baseManaRate = data.baseManaRate;
        baseCritChance = data.baseCritChance;
        baseCritMultiplier = data.baseCritMultiplier;
        InitializeStats();
    }
    private void InitializeStats()
    {
        MaxHealth = baseMaxHealth;
        CurrentHealth = MaxHealth;
        Attack = baseAttack;
        AttackRange = baseAttackRange;
        AttackInterval = baseAttackInterval;
        AttackCount = baseAttackCount;
        MoveSpeed = baseMoveSpeed;
        Mana = baseMana;
        ManaRate = baseManaRate;
        CritChance = baseCritChance;
        CritMultiplier = baseCritMultiplier;
    }
    public void ModifyMaxHealth(float amount)
    {
        float oldMax = MaxHealth;
        MaxHealth += amount;
        if (oldMax > 0)
            CurrentHealth = CurrentHealth / oldMax * MaxHealth;
        Debug.Log($"[PlayerStats] 提升最大血量: oldMax={oldMax}, newMax={MaxHealth}, newCurrent={CurrentHealth}");
        OnMaxHealthChanged?.Invoke(MaxHealth);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }
    public void TakeDamage(float damage)
    {
        if (CurrentHealth <= 0) return;
        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        if (CurrentHealth <= 0)
            OnDeath?.Invoke();
    }
    public void Heal(float amount)
    {
        if (CurrentHealth <= 0) return;
        CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }
    public void ModifyAttack(float amount)
    {
        Attack += amount;
        OnAttackChanged?.Invoke(Attack);
    }
    public void ModifyAttackRange(float amount)
    {
        AttackRange += amount;
        OnAttackRangeChanged?.Invoke(AttackRange);
    }
    public void ModifyAttackIntervalMultiplier(float multiplier)
    {
        AttackInterval *= multiplier;
        AttackInterval = Mathf.Max(0.1f, AttackInterval);
        OnAttackIntervalChanged?.Invoke(AttackInterval);
    }
    public void ModifyAttackCount(float amount)
    {
        AttackCount += amount;
        OnAttackCountChanged?.Invoke(AttackCount);
    }
    public void ModifyMoveSpeed(float amount)
    {
        MoveSpeed += amount;
        OnMoveSpeedChanged?.Invoke(MoveSpeed);
    }
    public void ModifyMana(float amount)
    {
        Mana += amount;
        OnManaChanged?.Invoke(Mana);
    }
    public void ModifyManaRate(float amount)
    {
        ManaRate += amount;
        OnManaRateChanged?.Invoke(ManaRate);
    }
    public void ModifyCritChance(float addPercent)
    {
        CritChance += addPercent;
        OnCritChanceChanged?.Invoke(CritChance);
    }
    public void ModifyCritMultiplier(float addValue)
    {
        CritMultiplier += addValue;
        OnCritMultiplierChanged?.Invoke(CritMultiplier);
    }
    // 可用于直接设置满血（如复活）
    public void SetFullHealth()
    {
        CurrentHealth = MaxHealth;
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }
    public void SetAttackInterval(float value)
    {
        AttackInterval = Mathf.Max(0.1f, value);
        OnAttackIntervalChanged?.Invoke(AttackInterval);
    }
}
