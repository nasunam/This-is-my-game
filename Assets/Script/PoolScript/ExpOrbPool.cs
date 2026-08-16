using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExpOrbPool : MonoBehaviour
{
    public static ExpOrbPool Instance;
    [Header("经验球设置")]
    [SerializeField] private GameObject expOrbPrefab;
    [SerializeField] private int initialPoolSize = 20;
    private Queue<GameObject> pool = new Queue<GameObject>();
    private void Awake()
    {
        // 单例处理
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        // 预生成池
        for (int i = 0; i < initialPoolSize; i++)
        {
            GameObject orb = Instantiate(expOrbPrefab, transform);
            orb.SetActive(false);
            pool.Enqueue(orb);
        }
    }
    /// <summary>
    /// 生成经验球并设置经验值
    /// </summary>
    public void Spawn(Vector3 position, float expAmount)
    {
        GameObject orb;
        if (pool.Count > 0)
        {
            orb = pool.Dequeue();
        }
        else
        {
            orb = Instantiate(expOrbPrefab, transform);
        }
        orb.transform.position = position;
        orb.SetActive(true);
        // 调用经验球重置方法
        ExperienceOrb orbScript = orb.GetComponent<ExperienceOrb>();
        if (orbScript != null)
        {
            orbScript.ResetOrb();
            orbScript.SetExpAmount(expAmount);
        }
    }
    /// <summary>
    /// 将经验球回收到池中（由经验球自身调用）
    /// </summary>
    public void ReturnToPool(GameObject orb)
    {
        orb.SetActive(false);
        pool.Enqueue(orb);
    }
}
