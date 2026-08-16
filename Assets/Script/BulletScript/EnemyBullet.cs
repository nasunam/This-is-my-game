using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    private float speed;
    private Vector2 direction;
    private EnemyBulletPool pool;
    private EnemyStats stats;
    // 初始化方法，由对象池调用
    public void Setup(Vector2 dir, float bulletSpeed, EnemyBulletPool ownerPool, EnemyStats ownerStats)
    {
        direction = dir.normalized;
        speed = bulletSpeed;
        pool = ownerPool;
        stats = ownerStats;                       // 保存敌人属性
        CancelInvoke();
        Invoke(nameof(Deactivate), 5f);
    }
    private void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }
    void Deactivate()
    {
        if (gameObject.activeSelf)
        {
            CancelInvoke();
            pool?.ReturnToPool(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 撞到玩家
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerHealth>()?.TakeDamage(stats.baseShootDamage);
            Deactivate();
        }
    }
    private void OnDisable()
    {
        CancelInvoke(); // 防止定时器残留
    }
}
