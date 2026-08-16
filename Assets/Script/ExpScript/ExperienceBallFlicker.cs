using System.Collections;
using UnityEngine;

public class ExperienceBallFlicker : MonoBehaviour
{
    [Header("表现参数")]
    public float delayBeforeFlicker = 3f;   // 掉落几秒后开始闪烁
    public float flickerDuration = 1.5f;    // 闪烁+淡出总时长（需和Shader中 _FadeDuration 匹配）
    public float flickerSpeed = 8f;         // 闪烁速度

    private Renderer targetRenderer;
    private MaterialPropertyBlock propertyBlock;

    void Awake()
    {
        targetRenderer = GetComponent<Renderer>();
        propertyBlock = new MaterialPropertyBlock();

        // 初始将触发时间设为极远，防止开局闪烁
        SetFlickerStartTime(-1);
        // 同步 Shader 参数
        SetFloat("_FlickerSpeed", flickerSpeed);
        SetFloat("_FadeDuration", flickerDuration);
    }

    void Start()
    {
        // 掉落几秒后开始闪烁
        StartCoroutine(FlickerAfterDelay());
    }

    IEnumerator FlickerAfterDelay()
    {
        yield return new WaitForSeconds(delayBeforeFlicker);
        StartFlicker();
    }

    public void StartFlicker()
    {
        // 关键：把当前时间写入 Shader 属性
        SetFlickerStartTime(Time.timeSinceLevelLoad);
        Invoke(nameof(Finish), flickerDuration);
    }

    void Finish()
    {
        gameObject.SetActive(false);
        // 或 Destroy(gameObject);
    }

    void SetFlickerStartTime(float value)
    {
        SetFloat("_FlickerStartTime", value);
    }

    void SetFloat(string property, float value)
    {
        targetRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetFloat(property, value);
        targetRenderer.SetPropertyBlock(propertyBlock);
    }
}