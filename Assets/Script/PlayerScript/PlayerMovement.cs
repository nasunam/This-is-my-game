using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("移动设置")]
    [SerializeField] private float acceleration = 0;
    [SerializeField] private bool useRawInput = false;
    [Header("动画")]
    [SerializeField] private Animator anim;
    [SerializeField] private string isRunningBool = "IsRunning";

    private Rigidbody2D rb;
    private SpriteRenderer spriteRanderer;
    private Vector2 currentVelocity;
    private Vector2 moveInput;
    private IPlayerCombat combat;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRanderer = GetComponent<SpriteRenderer>();
        if (anim == null) anim = GetComponent<Animator>();
        combat = GetComponent<IPlayerCombat>();
    }

    private void Update()
    {
        // 读取移动输入（无论是否锁定翻转，都允许移动输入）
        float moveX = useRawInput ? Input.GetAxisRaw("Horizontal") : Input.GetAxis("Horizontal");
        float moveY = useRawInput ? Input.GetAxisRaw("Vertical") : Input.GetAxis("Vertical");
        moveInput = new Vector2(moveX, moveY).normalized;
        // 翻转：仅在未锁定翻转时由移动方向控制
        bool isFlipLocked = (combat != null && combat.IsAttackFlipLocked());
        if (!isFlipLocked)
        {
            if (moveInput.x != 0)
                FlipCharacter(moveInput.x < 0);
        }
        // 动画
        if (anim != null)
        {
            bool isRunning = moveInput.magnitude > 0.01f;
            anim.SetBool(isRunningBool, isRunning);
        }
    }
    private void FlipCharacter(bool faceRight)
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (faceRight ? 1 : -1);
        transform.localScale = scale;
    }
    private void FixedUpdate()
    {
        // 始终允许移动（不再因攻击而强制速度为0）
        float currentMoveSpeed = PlayerStats.Instance.MoveSpeed;
        if (acceleration > 0)
        {
            Vector2 targetVelocity = moveInput * currentMoveSpeed;
            currentVelocity = Vector2.MoveTowards(currentVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);
        }
        else
        {
            currentVelocity = moveInput * currentMoveSpeed;
        }
        rb.velocity = currentVelocity;
    }

    /// <summary>击退力（暂时保留，可以直接调用 Rigidbody 的 AddForce）</summary>
    public void AddForceKnockback(Vector2 force)
    {
        rb.AddForce(force, ForceMode2D.Impulse);
    }
}