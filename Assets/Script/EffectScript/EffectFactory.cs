using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectFactory : MonoBehaviour
{
    public static EffectFactory Instance;
    [System.Serializable]
    public struct EffectConfig
    {
        public EffectType type;
        public GameObject prefab;
    }
    [Header("特效注册表")]
    [SerializeField] private EffectConfig[] effectConfigs;
    private Dictionary<EffectType, GameObject> effectMap;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        // 将数组转为字典
        effectMap = new Dictionary<EffectType, GameObject>();
        foreach (var config in effectConfigs)
        {
            if (config.prefab != null && !effectMap.ContainsKey(config.type))
                effectMap.Add(config.type, config.prefab);
        }
    }
    /// <summary>
    /// 生成特效。
    /// 传入位置和特效类型，由池负责实例化。
    /// </summary>
    public void SpawnEffect(Vector3 position, EffectType type)
    {
        if (!effectMap.TryGetValue(type, out GameObject prefab))
        {
            Debug.LogWarning($"EffectFactory: 找不到 {type} 对应的预制体！");
            return;
        }
        if (HitEffectPool.Instance != null)
            HitEffectPool.Instance.Spawn(prefab, position, Quaternion.identity);
        else
            Debug.LogError("HitEffectPool.Instance 为空，无法生成特效！");
    }
}
