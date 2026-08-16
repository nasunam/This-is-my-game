using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunAttack : MonoBehaviour, IPlayerCombat
{
    [Header("射击设置")]
    [SerializeField] private Transform GunPoint; // 射击点
    [SerializeField] private float spreadAngle = 90f; // 扇形总角度
    [SerializeField] private float bulletSpeed = 8f; // 子弹速度
    [SerializeField] private KeyCode fireKey = KeyCode.Mouse0; // 攻击键
    private PlayerStats stats;
    private Camera mainCam;
    private float lastAttackTime;
    private void Awake()
    {
        stats = GetComponent<PlayerStats>();
        mainCam = Camera.main;
        if (GunPoint == null) GunPoint = transform;
    }
    private void Update()
    {
        if (Input.GetKey(fireKey))
        {
            UpdateFacingMouse();
            TryAttack();
        }
    }
    private void UpdateFacingMouse()
    {
        Vector3 mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        bool mouseOnRight = mousePos.x < transform.position.x;   
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (mouseOnRight ? 1 : -1);
        transform.localScale = scale;
    }
    public void TryAttack()
    {
        if (stats == null) return;
        if (Time.time < stats.AttackInterval + lastAttackTime) return;
        Vector2 mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        bool mouseOnRight = mousePos.x < transform.position.x;
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (mouseOnRight ? 1 : -1);
        transform.localScale = scale;
        lastAttackTime = Time.time;
        FireBullets();
    }
    private void FireBullets()
    {
        // 鼠标坐标
        Vector2 mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        // 射击中心方向
        Vector2 centerDir = ((Vector2)(mousePos - (Vector2)GunPoint.position)).normalized;
        // 每轮子弹数
        int bulletCount = Mathf.RoundToInt(stats.AttackCount) * 5;
        // 扇形总角度
        float centerAngle = Mathf.Atan2(centerDir.y, centerDir.x) * Mathf.Rad2Deg;
        for (int i = 0; i < bulletCount; i++)
        {
            // 计算第i颗子弹的偏移
            float offset = 0f;
            if (bulletCount > 1)
                offset = -spreadAngle / 2f + (spreadAngle / (bulletCount - 1)) * i;
            float angle = (centerAngle + offset) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            // 发射子弹
            BulletManager.Instance.Fire(GunPoint.position, dir, bulletSpeed, stats.Attack, stats.AttackRange);
        }
    }
    public bool IsAttackFlipLocked()
    {
        return Input.GetKey(fireKey); // 射击时不移动
    }
}
