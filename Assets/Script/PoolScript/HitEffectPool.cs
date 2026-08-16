using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class HitEffectPool : MonoBehaviour
{
    public static HitEffectPool Instance { get; private set; }
    [SerializeField] private int initialSizePerType = 5; // 每种特效预创建数量
    private Dictionary<GameObject, Queue<GameObject>> poolDict = new Dictionary<GameObject, Queue<GameObject>>(); 
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    public GameObject Spawn(GameObject prefab,Vector3 position, Quaternion rotation)
    {
        if (!poolDict.TryGetValue(prefab, out Queue<GameObject> queue))
        {
            queue = new Queue<GameObject>();
            poolDict.Add(prefab, queue);
            // 初始预创建
            for (int i = 0; i < initialSizePerType; i++)
                queue.Enqueue(CreateNewObject(prefab));
        }
        // 如果队列为空,动态扩容
        if (queue.Count == 0)
            queue.Enqueue(CreateNewObject(prefab));
        // 取出对象并激活
        GameObject obj = queue.Dequeue();
        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);
        // 通知自动回收组件(绑定池引用和预制体Key)
        var autoReturn = obj.GetComponent<EffectAutoReturn>();
        if (autoReturn != null)
            autoReturn.Init(this, prefab);
        return obj;
    }
    private GameObject CreateNewObject(GameObject prefab)
    {
        GameObject obj = Instantiate(prefab, transform);
        var ps = obj.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            var main = ps.main;
            main.playOnAwake = false;
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
        obj.SetActive(false);
        return obj;
    }
    public void Return(GameObject prefabKey, GameObject obj)
    {
        obj.SetActive(false);
        if (!poolDict.TryGetValue(prefabKey, out Queue<GameObject> queue))
        {
            queue = new Queue<GameObject>();
            poolDict.Add(prefabKey, queue);
        }
        queue.Enqueue(obj);
    }
}
