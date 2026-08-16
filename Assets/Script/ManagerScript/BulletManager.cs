using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletManager : MonoBehaviour
{
    public static BulletManager Instance;
    [Header("子弹预制体")]
    [SerializeField] private GameObject bulletPrefab;
    [Header("子弹池容量")]
    [SerializeField] private int maxBullets = 500;
    [Header("碰撞检测")]
    [SerializeField] private float hitRadius = 0.15f;
    [SerializeField] private LayerMask enemyLayer;
    private Bullet[] bullets;
    private void Awake()
    {
        if (Instance == null)
            Instance = this;

        else
            Destroy(gameObject);
    }
    private void Start()
    {
        InitializePool();
    }
    
    private void InitializePool() // 预创建子弹池
    {
        bullets = new Bullet[maxBullets];
        for (int i = 0; i < maxBullets; i++)
        {
            GameObject go = Instantiate(bulletPrefab, transform);
            go.SetActive(false);
            bullets[i] = go.GetComponent<Bullet>();
            if (bullets[i] == null)
                bullets[i] = go.AddComponent<Bullet>();
        }
    }
    public void Fire(Vector2 position, Vector2 direction, float speed, float damage, float range) // 发射子弹
    {
        int index = GetAvailableBulletIndex();
        if (index < 0) return;
        float lifetime = range / speed;
        bullets[index].Activate(position, direction, speed, damage, lifetime);
    }
    private int GetAvailableBulletIndex() // 找可用的子弹，优先选择闲置的
    {
        for (int i = 0; i < bullets.Length; i++)
        {
            if (!bullets[i].IsActive)
                return i;
        }
        // 若是无闲置的子弹
        for (int i = 0; i < bullets.Length; i++)
        {
            if (bullets[i].IsActive)
            {
                bullets[i].Deactivate();
                return i;
            }
        }
        return -1;
    }
    private void Update()
    {
        float dt = Time.deltaTime;
        for (int i = 0; i < bullets.Length; i++)
        {
            if (!bullets[i].IsActive) continue;
            bullets[i].Move(dt);
            // 碰撞检测
            Collider2D hit = Physics2D.OverlapCircle(bullets[i].transform.position, hitRadius, enemyLayer);
            if (hit != null)
            {
                // 将命中处理委托给子弹行为组件
                var behaviour = bullets[i].GetComponent<BulletBehaviour>();
                if (behaviour != null)
                {
                    behaviour.OnHit(hit);
                }
                else
                {
                    var damageable = hit.GetComponent<IEnemyDamageable>();
                    damageable?.TakeDamage(bullets[i].Damage);
                }
                bullets[i].Deactivate();
                continue;
            }
            // 寿命超时回收
            if (bullets[i].IsExpired())
                bullets[i].Deactivate();
        }
    }
}
