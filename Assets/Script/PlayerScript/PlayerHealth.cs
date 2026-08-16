using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private PlayerMovement playerMovement;
    private PlayerAttack playerAttack;

    private void Start()
    {
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerMovement = GetComponent<PlayerMovement>();
        playerAttack = GetComponent<PlayerAttack>();

        // 订阅生命变化事件（可在此处连接 UI 或音效）
        PlayerStats.Instance.OnHealthChanged += OnHealthChanged;
        // 订阅死亡事件
        PlayerStats.Instance.OnDeath += Die;

        // 初始化时手动触发一次，确保 UI 等已同步
        OnHealthChanged(PlayerStats.Instance.CurrentHealth, PlayerStats.Instance.MaxHealth);
    }

    private void OnDestroy()
    {
        // 取消订阅，防止对象销毁后事件调用
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.OnHealthChanged -= OnHealthChanged;
            PlayerStats.Instance.OnDeath -= Die;
        }
    }

    /// <summary>受到伤害（由攻击者调用）</summary>
    public void TakeDamage(float dmg)
    {
        // 表现逻辑
        if (anim != null)
            anim.SetTrigger("Hurt");
        StartCoroutine(FlashWhite());

        // 实际扣血交给 PlayerStats
        PlayerStats.Instance.TakeDamage(dmg);
    }

    /// <summary>生命值变化时更新表现（UI 可在其他脚本订阅）</summary>
    private void OnHealthChanged(float current, float max)
    {
        // 如果需要在 PlayerHealth 内部做额外处理（如低血量特效）可在此添加
    }

    /// <summary>死亡表现</summary>
    private void Die()
    {
        if (anim != null)
            anim.SetTrigger("Die");

        // 禁用移动和攻击
        if (playerMovement != null) playerMovement.enabled = false;
        if (playerAttack != null) playerAttack.enabled = false;

        // 延迟销毁
        Destroy(gameObject, 1f);
        GameOverManager.Instance.GameOver();
    }

    /// <summary>受伤白闪效果</summary>
    private IEnumerator FlashWhite()
    {
        if (spriteRenderer == null) yield break;

        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = Color.white;
    }
}