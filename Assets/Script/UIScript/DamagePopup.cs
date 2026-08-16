using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour
{
    [SerializeField] private float floatSpeed = 2f;   // 上浮速度
    [SerializeField] private float lifeTime = 0.8f;   // 存活时间
    [SerializeField] private float fadeSpeed = 2f;    // 淡出速度
    private TextMeshProUGUI text;
    private float currentLife;
    private bool isActive;
    private void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
    }
    // 由对象池调用初始方法
    public void Show(Vector3 screenPos, float damage)
    {
        transform.position = screenPos;
        text.text = damage.ToString();
        text.color = Color.yellow;
        currentLife = 0f;
        isActive = true;
        gameObject.SetActive(true);
    }
    private void Update()
    {
        if (!isActive) return;
        // 匀速上浮
        transform.position += Vector3.up * floatSpeed * Time.deltaTime;
        // 计时
        currentLife += Time.deltaTime;
        if (currentLife >= lifeTime)
        {
            // 淡出
            Color c = text.color;
            c.a -= fadeSpeed * Time.deltaTime;
            text.color = c;
            if (c.a <= 0)
            {
                Hide();
            }
        }
    }
    void Hide()
    {
        isActive = false;
        gameObject.SetActive(false);
        DamagePopupManager.Instance.ReturnPopup(this);
    }
}
