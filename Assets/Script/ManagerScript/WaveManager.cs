using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;
    [Header("波次设置")]
    // [SerializeField] private float waveDuration = 20f; // 波次最长时长
    [SerializeField] private float enemyCountGrowthFactor = 1.2f; // 每波敌人增长倍率
    [SerializeField] private int baseEnemyCount = 5; // 第一波敌人基数
    [SerializeField] private int maxEnemyCount = 100; // 控制最大敌人数量，防止数量过多
    [Header("动态维持")]
    [SerializeField] private float minSpawnDistanceFromCamera = 2f;
    [SerializeField] private float maxSpawnDistanceFromCamera = 8f;
    [SerializeField] private int baseTargetAlive = 4; // 场上存活基数
    [SerializeField] private int targetAliveIncreasePerwave = 2;
    [Header("生成间隔")]
    [SerializeField] private float baseSpawnDelay = 0.8f; // 初始间隔时间
    [SerializeField] private float spawnDelayReductionPerWave = 0.05f; // 每波缩短量
    [SerializeField] private float minSpawnDelay = 0.15f; // 最低间隔
    [Header("敌人种类")]
    [SerializeField] private List<EnemyPool> enemyPools;
    // 内部状态
    private int currentWave = 0;
    private int targetAliveCount;
    private int totalToSpawn;
    private int spawnedCount;
    private int aliveCount;
    private Transform player;
    private Camera mainCam;
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    private void Start()
    {
        // 初始化对象池
        GameObject poolRoot = new GameObject("EnemyPoolRoot");
        foreach (EnemyPool ep in enemyPools)
            ep.Initialize(poolRoot.transform);
        // 缓存摄像机引用
        mainCam = Camera.main;
        StartCoroutine(WaitForPlayer());
    }
    IEnumerator WaitForPlayer()
    {
        // 等待玩家生成
        while (GameObject.FindGameObjectWithTag("Player") == null)
            yield return null;
        // 获取玩家引用
        player = GameObject.FindGameObjectWithTag("Player").transform;
        StartNewWave();
    }
    void StartNewWave()
    {
        currentWave++;
        // 非线性难度曲线: 指数增长
        totalToSpawn = Mathf.RoundToInt(baseEnemyCount * Mathf.Pow(enemyCountGrowthFactor, currentWave - 1));
        totalToSpawn = Mathf.Min(totalToSpawn, maxEnemyCount); // 限制上限
        // 目标存活数随波次增长
        targetAliveCount = baseTargetAlive + targetAliveIncreasePerwave * (currentWave - 1);
        spawnedCount = 0;
        aliveCount = 0;
        StartCoroutine(WaveSpawnContainer());
    }
    IEnumerator WaveSpawnContainer()
    {
        // 波次间准备
        yield return new WaitForSeconds(1.0f);
        while (spawnedCount < totalToSpawn)
        {
            if (aliveCount < targetAliveCount)
            {
                SpawnRandomEnemy();
                spawnedCount++;
                aliveCount++;
                // 生成间隔动态缩短
                float delay = Mathf.Max(minSpawnDelay, baseSpawnDelay - (currentWave - 1) * spawnDelayReductionPerWave);
                yield return new WaitForSeconds(delay);
            }
            else
            {
                // 等待下一个帧检测
                yield return null;
            }
        }
        while (aliveCount > 0)
        {
            yield return null;
        }
        yield return new WaitForSeconds(1.5f); // 清场休息
        StartNewWave();
    }
    void SpawnRandomEnemy()
    {
        // 根据权重生成敌人
        List<EnemyPool> available = new List<EnemyPool>();
        List<float> weights = new List<float>();
        foreach (EnemyPool ep in enemyPools)
        {
            if (currentWave >= ep.unlockWave)
            {
                available.Add(ep);
                // 动态权重
                float weight = ep.weight * Mathf.Max(1f, (currentWave - ep.unlockWave) * 0.8f + 0.2f);
                weights.Add(weight);
            }
        }
        if (available.Count == 0)
        {
            return;
        }
        // 根据权重随机
        EnemyPool chosen = available[GetWeightedRandomIndex(weights)];
        GameObject enemy = chosen.Get(GetSpawnPositionOutsideView());
        if (enemy == null) return;
        var stats = enemy.GetComponent<EnemyStats>();
        if (stats != null)
        {
            stats.Initialize(currentWave);
            stats.OnDeath.AddListener(() => OnEnemyKilled(enemy, chosen, stats));
        }
    }
    void OnEnemyKilled(GameObject enemyObj, EnemyPool pool, EnemyStats stats)
    {
        aliveCount--;
        // 掉落经验球
        if (ExpOrbPool.Instance != null)
        {
            ExpOrbPool.Instance.Spawn(enemyObj.transform.position, stats.ExpValue);
        }
    }
    public void OnEnemyReclaimed(GameObject enemyObj)
    {
        // 防止死亡回收时重复扣减：如果敌人已经处于死亡状态，则忽略
        var enemyHealth = enemyObj.GetComponent<EnemyHealth>();
        if (enemyHealth != null && enemyHealth.isDead)
            return;
        aliveCount--;
        aliveCount = Mathf.Max(0, aliveCount);
    }
    int GetWeightedRandomIndex(List<float> weights)
    {
        float total = 0f;
        foreach (float w in weights) total += w;
        float random = Random.Range(0f, total);
        float cumulative = 0f;
        for (int i = 0; i < weights.Count; i++)
        {
            cumulative += weights[i];
            if (random <= cumulative) return i;
        }
        return weights.Count - 1;
    }
    Vector2 GetSpawnPositionOutsideView()
    {
        if (player == null || mainCam == null) return Vector2.zero;
        float camHeight = mainCam.orthographicSize * 2f;
        float camWidth = camHeight * mainCam.aspect;
        float halfH = mainCam.orthographicSize;
        float halfW = camWidth / 2f;
        Vector2 camPos = mainCam.transform.position;
        int side = Random.Range(0, 4);
        float dist = Random.Range(minSpawnDistanceFromCamera, maxSpawnDistanceFromCamera);
        switch (side)
        {
            case 0: return new Vector2(Random.Range(camPos.x - halfW, camPos.x + halfW), camPos.y + halfH + dist);
            case 1: return new Vector2(Random.Range(camPos.x - halfW, camPos.x + halfW), camPos.y - halfH - dist);
            case 2: return new Vector2(camPos.x - halfW - dist, Random.Range(camPos.y - halfH, camPos.y + halfH));
            case 3: return new Vector2(camPos.x + halfW + dist, Random.Range(camPos.y - halfH, camPos.y + halfH));
        }
        return Vector2.zero;
    }
}
