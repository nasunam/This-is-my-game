using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IEnemyDamageable
{
    // [SerializeField] private float maxHealth = 3.0f;
    [Header("受击反馈")]
    [SerializeField] private float konckbackForce = 4.0f;
    [SerializeField] private float hurtFlashDuration = 0.1f;
    [Header("受击特效")]
    [SerializeField] private Transform hitEffectSpawnPoint;
    /// <summary>
    ///  [Header("经验球系统")]
    ///[SerializeField] private GameObject expOrbPrefab;
    ///[SerializeField] private float scatterRadius = 0.5f;
    ///[SerializeField] private int minExpOrbs = 1;
    ///[SerializeField] private int maxExpOrbs = 3;
    /// </summary>
    private EnemyStats stats;
    private Animator anim;
    private SpriteRenderer sprite;
    private EnemyMovement movement;
    private EnemyContactDamage contactDamage;
    private Collider2D col;
    private Rigidbody2D rb;
    public bool isDead { get; private set; }

    void Start()
    {
        stats = GetComponent<EnemyStats>();
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        movement = GetComponent<EnemyMovement>();
        contactDamage = GetComponent<EnemyContactDamage>();
        col = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
        if (stats != null)
            stats.CurrentHealth = stats.MaxHealth;   // 初始满血
    }
    public void OnReset()
    {
        isDead = false;
        StopAllCoroutines();
        if (movement != null) movement.enabled = true;
        if (contactDamage != null) contactDamage.enabled = true;
        if (col != null) col.enabled = true;
        if (sprite != null) sprite.color = Color.white;   // 重置颜色
        // 重置动画状态
        if (anim != null)
        {
            anim.gameObject.SetActive(true);
            anim.Rebind();
            anim.Update(0f);
            // anim.Play("Idle"); // 假设有 Idle 状态
        }
    }

    public void TakeDamage(float dmg)
    {
        if (stats == null || stats.CurrentHealth <= 0) return;
        stats.TakeDamage(dmg);
        Vector3 popupPos = transform.position + Vector3.up * 1f;
        DamagePopupManager.Instance?.SpawnPopup(popupPos, dmg);
        if (sprite != null) StartCoroutine(FlashWhite());
        if (rb != null) StartCoroutine(Knockback());
        if (stats.CurrentHealth <= 0)
            Die();
    }
    IEnumerator FlashWhite()
    {
        sprite.color = Color.white;
        yield return new WaitForSeconds(hurtFlashDuration);
        sprite.color = Color.red; // 请根据你的美术调整
        yield return new WaitForSeconds(0.1f);
        sprite.color = Color.white;
    }

    IEnumerator Knockback()
    {
        if (rb == null) yield break;
        Transform player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (player != null)
        {
            Vector2 knockDir = (transform.position - player.position).normalized;
            rb.AddForce(knockDir * konckbackForce, ForceMode2D.Impulse);
        }
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;
        if (anim != null) anim.SetTrigger("Die");
        if (movement != null) movement.enabled = false;
        if (contactDamage != null) contactDamage.enabled = false;
        if (col != null) col.enabled = false;
        GameOverManager.Instance.AddKill();
        // 不再生成经验球和销毁，交给 WaveManager 回收
    }
    public void OnDeathAnimationEnd()
    {
        // 找到这个敌人对应的对象池，然后回收
        EnemyPool myPool = GetComponent<EnemyPoolReference>()?.pool;
        if (myPool != null)
            myPool.Return(gameObject);
        else
            gameObject.SetActive(false); // 备用
    }
}