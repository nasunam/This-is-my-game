using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("布局")]
    [SerializeField] private Transform heartContainer;
    [SerializeField] private GameObject heartPrefab;
    [Header("血量换算")]
    [SerializeField] private int hpPerHeart = 1;
    [Header("Shader 控制")]
    [SerializeField] private string litProperty = "_Lit";
    [SerializeField] private float litValue = 1f;
    [SerializeField] private float unlitValue = 0f;
    private readonly List<Image> hearts = new List<Image>();
    private PlayerStats stats;
    private bool initialized = false;

    public void Initialize()
    {
        if (initialized) return;
        initialized = true;
        StartCoroutine(WaitForPlayer());
    }
    IEnumerator WaitForPlayer()
    {
        //  等待玩家生成
        GameObject player = null;
        while (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
            yield return null;
        }
        // 绑定玩家
        stats = player.GetComponent<PlayerStats>();
        if (stats == null)
            yield break;
        // 订阅事件
        stats.OnHealthChanged += OnHealthChanged;
        // 初始化心形
        EnsureHeartCount(stats.MaxHealth);
        OnHealthChanged(stats.CurrentHealth, stats.MaxHealth);
    }
    private void OnDestroy()
    {
        if (PlayerStats.Instance != null)
            PlayerStats.Instance.OnHealthChanged -= OnHealthChanged;
    }

    private void EnsureHeartCount(float maxHealth)
    {
        int target = Mathf.CeilToInt(maxHealth / (float)hpPerHeart);

        // 最大血量提升
        while (hearts.Count < target)
        {
            GameObject go = Instantiate(heartPrefab, heartContainer);
            Image img = go.GetComponent<Image>();
            if (img == null)
            {
                Destroy(go);
                continue;
            }
            img.material = new Material(img.material);
            SetHeartLit(img, false);
            hearts.Add(img);
        }
        // 最大血量减少
        while (hearts.Count > target)
        {
            Image last = hearts[hearts.Count - 1];
            hearts.RemoveAt(hearts.Count - 1);
            Destroy(last.gameObject);
        }
    }
    private void OnHealthChanged(float currentHealth, float maxHealth)
    {
        Debug.Log($"[UI] OnHealthChanged: current={currentHealth}, max={maxHealth}, hearts.Count={hearts.Count}");
        EnsureHeartCount(maxHealth);
        int litCount = Mathf.CeilToInt(currentHealth / (float)hpPerHeart);
        litCount = Mathf.Clamp(litCount, 0, hearts.Count);
        for (int i = 0; i < hearts.Count; i++)
            SetHeartLit(hearts[i], i < litCount);
        Debug.Log($"血量变化: {currentHealth}/{maxHealth}, 亮 {litCount}/{hearts.Count}");
    }
    private void SetHeartLit(Image heart, bool lit)
    {
        if (heart != null && heart.material != null)
            heart.material.SetFloat(litProperty, lit ? litValue : unlitValue);
    }
}