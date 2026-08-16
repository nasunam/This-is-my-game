using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerAttack : MonoBehaviour, IPlayerCombat
{
    [Header("视野与攻击范围")]
    [SerializeField] private CircleCollider2D sightCollider;
    [Header("攻击参数")]
    [SerializeField] private float attackDuration = 0.4f;

    private List<Transform> enemiesInSight = new List<Transform>();
    private Dictionary<Transform, Action> deathListeners = new Dictionary<Transform, Action>();
    private float lastAttackTime;
    private Animator anim;
    private SpriteRenderer sr;
    private float attackFlipLockEndTime;
    public bool IsAttacking { get; private set; }

    // 本地缓存，避免每帧访问单例（可选优化）
    private float cachedAttack;
    private float cachedAttackInterval;
    private float cachedAttackRange;
    private float cachedAttackCount;

    void Start()
    {
        if (sightCollider == null)
            sightCollider = GetComponentInChildren<CircleCollider2D>(true);
        sightCollider.isTrigger = true;
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        // 从 PlayerStats 获取初始值并同步
        cachedAttack = PlayerStats.Instance.Attack;
        cachedAttackInterval = PlayerStats.Instance.AttackInterval;
        cachedAttackRange = PlayerStats.Instance.AttackRange;
        cachedAttackCount = PlayerStats.Instance.AttackCount;
        sightCollider.radius = cachedAttackRange;
        

        // 订阅属性变化事件，实时更新缓存
        PlayerStats.Instance.OnAttackChanged += (v) => cachedAttack = v;
        PlayerStats.Instance.OnAttackIntervalChanged += (v) => cachedAttackInterval = v;
        PlayerStats.Instance.OnAttackRangeChanged += (v) =>
        {
            cachedAttackRange = v;
            sightCollider.radius = v;
        };
        PlayerStats.Instance.OnAttackCountChanged += (v) => cachedAttackCount = v;

        lastAttackTime = -cachedAttackInterval;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
            TryAttack();
    }

    public void TryAttack()
    {
        CleanEnemyList();
        if (enemiesInSight.Count == 0) return;
        // 按距离排序
        Vector2 playerPos = transform.position;
        var sortedEnemies = enemiesInSight
            .Where(e => e != null)
            .OrderBy(e => ((Vector2)e.position - playerPos).sqrMagnitude)
            .ToList();
        if (sortedEnemies.Count == 0) return;
        // 实际攻击判定数量
        float attackCount = Mathf.Clamp(cachedAttackCount, 1f, int.MaxValue);
        float targetCount = Mathf.Min(attackCount, sortedEnemies.Count);
        // 检查攻击冷却
        if (!(Time.time >= lastAttackTime + cachedAttackInterval)) return;
        lastAttackTime = Time.time;
        // 播放动画与翻转
        Transform primaryTarget = sortedEnemies[0];
        if (anim != null)
            anim.SetTrigger("Attack");
        if (sr != null)
            sr.flipX = primaryTarget.position.x > transform.position.x;
        attackFlipLockEndTime = Time.time + attackDuration;
        // 对选定敌人造成伤害
        for (int i = 0; i < targetCount; i++)
            AttackEnemy(sortedEnemies[i]);
    }

    void AttackEnemy(Transform enemy)
    {
        if (enemy == null) return;
        EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(cachedAttack);  // 使用缓存攻击力
            if (EffectFactory.Instance != null)
                EffectFactory.Instance.SpawnEffect(enemy.position, EffectType.MageHit);
            else
                Debug.LogWarning("EffectFactory.Instance 为空，无法生成特效！");
        }
            
    }

    void CleanEnemyList()
    {
        for (int i = enemiesInSight.Count - 1; i >= 0; i--)
        {
            if (enemiesInSight[i] == null)
                enemiesInSight.RemoveAt(i);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Transform enemy = other.transform;
            enemiesInSight.Add(enemy);
            EnemyStats stats = enemy.GetComponent<EnemyStats>();
            if (stats != null && !deathListeners.ContainsKey(enemy))
            {
                Action onDeath = () => RemoveEnemyFromSight(enemy);
                stats.OnDeath.AddListener(onDeath.Invoke);
                deathListeners[enemy] = onDeath;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Transform enemy = other.transform;
            enemiesInSight.Remove(enemy);
            if (deathListeners.TryGetValue(enemy, out var action))
            {
                EnemyStats stats = enemy.GetComponent<EnemyStats>();
                if (stats != null)
                    stats.OnDeath.RemoveListener(action.Invoke);
                deathListeners.Remove(enemy);
            }
        }
    }

    private void RemoveEnemyFromSight(Transform enemy)
    {
        enemiesInSight.Remove(enemy);
        deathListeners.Remove(enemy);
    }

    public bool IsAttackFlipLocked()
    {
        return Time.time < attackFlipLockEndTime;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        // 运行时使用缓存范围，编辑器下直接使用缓存或初始值
        float range = Application.isPlaying ? cachedAttackRange : PlayerStats.Instance?.AttackRange ?? 1.5f;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}