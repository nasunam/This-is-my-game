using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectAutoReturn : MonoBehaviour
{
    private HitEffectPool pool;
    private GameObject prefabKey;
    /// <summary> 由池调用，激活并绑定归属 </summary>
    public void Init(HitEffectPool ownerPool, GameObject keyPrefab)
    {
        pool = ownerPool;
        prefabKey = keyPrefab;
        gameObject.SetActive(true);
    }
    public void ReturnToPool()
    {
        if (pool == null) return;
        var owner = pool;
        var key = prefabKey;
        pool = null;
        prefabKey = null;
        owner.Return(key, gameObject);
    }
    // 粒子播放完后由ParticleSystem的Stop Action触发，或者手动调用
    private void OnDisable()
    {
        if (pool == null) return;
        var owner = pool;
        var key = prefabKey;
        pool = null;
        prefabKey = null;
        owner.Return(key, gameObject);
    }
}
