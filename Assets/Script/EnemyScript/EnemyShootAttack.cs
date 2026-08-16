using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShootAttack : MonoBehaviour
{
    [Header("射击参数")]
    [SerializeField] private Transform firePoint; // 枪口方向
    [SerializeField] private float fireInterval = 1.5f;
    [SerializeField] private float bulletSpeed = 5f;
    [SerializeField] private float fireRange = 15f;
    private Transform player;
    private EnemyStats stats;
    private void Awake() => stats = GetComponent<EnemyStats>();
    private float fireTimer;
    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        fireTimer = fireInterval;
    }
    private void Update()
    {
        if (player == null || firePoint == null) return;
        // 计算与玩家的距离
        float distance = Vector2.Distance(player.position, firePoint.position);
        // 超出距离,不射击,重置计时器
        if (distance > fireRange)
        {
            fireTimer = fireInterval;
            return;
        }
        // 在范围内，正常计时并射击
        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f)
        {
            FireBullet();
            fireTimer = fireInterval;
        }
    }
    private void FireBullet()
    {
        if (firePoint == null)
            return;
        Vector2 dir = (player.position - firePoint.position).normalized;
        EnemyBulletPool.Instance.Fire(firePoint.position, dir, bulletSpeed, stats);
    }
}
