// SkillPresenter.cs
using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(AudioSource))]
public class SkillPresenter : MonoBehaviour
{
    private Animator animator;
    private AudioSource audioSource;
    private SkillInstance currentSkill;

    // 记录当前施法特效，方便结束时销毁
    private GameObject activeCastVFX;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    // 由 PlayerSkillManager 在技能释放前调用绑定
    public void BindSkill(SkillInstance skill)
    {
        // 解绑上一个技能
        if (currentSkill != null)
        {
            currentSkill.OnCastStarted -= HandleCastStarted;
            currentSkill.OnCastCompleted -= HandleCastCompleted;
            currentSkill.OnCastPerformed -= HandleCastPerformed;
            // 避免残留回调
            if (currentSkill.CurrentContext != null)
                currentSkill.CurrentContext.onEffectApplied -= HandleEffectApplied;
        }

        currentSkill = skill;
        if (skill == null) return;

        skill.OnCastStarted += HandleCastStarted;
        skill.OnCastCompleted += HandleCastCompleted;
        skill.OnCastPerformed += HandleCastPerformed;
    }

    // ========== 事件处理 ==========

    // 按下技能键，开始吟唱
    private void HandleCastStarted()
    {
        // 播放施法开始动画（例如蓄力）
        animator.SetTrigger(Data.castAnimationTrigger);
    }

    // 吟唱结束，效果即将执行
    private void HandleCastCompleted()
    {
        // 播放施法动作（与开始时相同或不同，这里用同一个Trigger触发）
        animator.SetTrigger(Data.castAnimationTrigger);

        // 播放施法音效
        if (Data.castSFX != null)
            audioSource.PlayOneShot(Data.castSFX);

        // 生成施法特效（跟随施法者）
        if (Data.castVFXPrefab != null)
        {
            activeCastVFX = Instantiate(Data.castVFXPrefab, transform.position, Quaternion.identity, transform);
        }

        // 注册命中回调（此时CurrentContext已存在）
        if (currentSkill.CurrentContext != null)
        {
            currentSkill.CurrentContext.onEffectApplied += HandleEffectApplied;
        }
    }

    // 所有效果执行完毕
    private void HandleCastPerformed()
    {
        // 重置动画状态，以免Trigger残留
        animator.ResetTrigger(Data.castAnimationTrigger);

        // 销毁施法特效
        if (activeCastVFX != null)
        {
            Destroy(activeCastVFX);
            activeCastVFX = null;
        }

        // 注销命中回调
        if (currentSkill.CurrentContext != null)
        {
            currentSkill.CurrentContext.onEffectApplied -= HandleEffectApplied;
        }
    }

    // 命中特效处理（由 DamageEffectData 触发）
    private void HandleEffectApplied(EffectAppliedInfo info)
    {
        // 根据类型处理（当前主要用于伤害）
        if (info.type != skillEffectType.Damage) return;

        // 生成命中特效
        if (Data.hitVFXPrefab != null)
        {
            GameObject vfx;
            if (info.target != null)
            {
                vfx = Instantiate(Data.hitVFXPrefab, info.target.transform.position, Quaternion.identity);
                vfx.transform.SetParent(info.target.transform);
            }
            else
            {
                vfx = Instantiate(Data.hitVFXPrefab, info.position, Quaternion.identity);
            }
            Destroy(vfx, 2f); // 简单销毁，后续可用对象池优化
        }

        // 播放命中音效
        if (Data.hitSFX != null)
            audioSource.PlayOneShot(Data.hitSFX);
    }

    // 便捷属性，获取当前技能数据
    private SkillData Data => currentSkill?.Data;
}