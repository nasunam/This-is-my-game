using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

[System.Serializable]
public class EnemyPool
{
    [Header("基础配置")]
    public GameObject enemyPrefab; // 敌人预制体
    public int unlockWave = 1; // 波次解锁
    public int initialSize = 10; // 初始池大小
    [Header("波次配置")]
    [Tooltip("权重越高, 敌人越容易被选中")]
    public float weight = 1f;
    [HideInInspector] public Queue<GameObject> pool = new Queue<GameObject>();
    
    private Transform poolParent;
    /// <summary>
    /// 初始化对象池，在 WaveManager 中调用
    /// </summary>
    public void Initialize(Transform parent)
    {
        poolParent = parent;
        if (enemyPrefab == null)
        {
            Debug.LogError($"EnemyPool 中 enemyPrefab 为空！请检查哪个池子没配置");
            return;
        }
        SpriteRenderer sr = enemyPrefab.GetComponent<SpriteRenderer>();
        if (sr == null)
            Debug.LogWarning($"预制体 {enemyPrefab.name} 没有 SpriteRenderer，可能不是普通敌人？");
        else if (sr.sprite == null)
        {
            Debug.LogError($"预制体 {enemyPrefab.name} 的 SpriteRenderer 没有贴图！请到预制体上拖拽 Sprite。已停止初始化此池。");
            return; // 不创建实例，避免黑线
        }
        for (int i = 0; i < initialSize; i++)
        {
            CreateNewInstance();
        }
    }
    private void CreateNewInstance()
    {
        GameObject obj = Object.Instantiate(enemyPrefab, poolParent);
        SpriteRenderer objSr = obj.GetComponent<SpriteRenderer>();
        if (objSr != null && objSr.sprite == null)
        {
            Debug.LogError($"实例化 {enemyPrefab.name} 时 Sprite 为空，对象将被销毁以避免黑线", obj);
            Object.Destroy(obj);  // 销毁这个不合格实例，不入池
            return;
        }
            obj.SetActive(false);
        pool.Enqueue(obj);
    }
    /// <summary>
    /// 从池中取出一个激活的敌人（不设置位置）
    /// </summary>
    public GameObject Get(Vector3 position, Quaternion rotation = default)
    {
        // 如果池空了，再创建一个（同样会经过 Sprite 检查）
        if (pool.Count == 0)
        {
            CreateNewInstance();
            if (pool.Count == 0) // 如果还是空，说明创建失败
                return null; // 或者抛异常，由调用方处理
        }
        GameObject enemy = pool.Dequeue();
        SpriteRenderer sr = enemy.GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite == null)
        {
            Debug.LogError($"取出敌人 {enemy.name} 时 Sprite 为空！检查是否有外部代码改动了它。已跳过这次生成。", enemy);
            // 不合格的对象不再入池，直接销毁，避免污染
            Object.Destroy(enemy);
            return null;
        }
        // 重置 Transform，彻底清除异常缩放/旋转
        enemy.transform.position = position;
        enemy.transform.rotation = rotation == default ? Quaternion.identity : rotation;
        enemy.transform.localScale = Vector3.one;   // 如果你需要不同缩放，请自己改，但务必保证是有意义的
        // 重置刚体速度，防止残留
        Rigidbody2D rb = enemy.GetComponent<Rigidbody2D>();
        if (rb != null) rb.velocity = Vector2.zero;
        // 重新激活并返回
        enemy.SetActive(true);
        return enemy;
    }
    /// <summary>
    /// 回收敌人到池中
    /// </summary>
    public void Return(GameObject enemy)
    {
        // 先重置状态，再入池
        enemy.transform.position = Vector3.zero;
        enemy.transform.rotation = Quaternion.identity;
        enemy.transform.localScale = Vector3.one;
        Rigidbody2D rb = enemy.GetComponent<Rigidbody2D>();
        if (rb != null) rb.velocity = Vector2.zero;
        // 停止所有粒子（如死亡特效记得在别处播放）
        var particles = enemy.GetComponentsInChildren<ParticleSystem>();
        foreach (var p in particles) p.Stop();
        // 你的业务逻辑
        var enemyHealth = enemy.GetComponent<EnemyHealth>();
        if (enemyHealth != null && !enemyHealth.isDead)
            WaveManager.Instance?.OnEnemyReclaimed(enemy);
        enemy.SetActive(false);
        pool.Enqueue(enemy);
    }
}
