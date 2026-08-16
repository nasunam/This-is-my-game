using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ManaBarUI : MonoBehaviour
{
    [Header("蓝条")]
    [SerializeField] private Image manaFillImage; // 填充Image
    // 运行缓存
    private PlayerAttributes attributes;
    private bool initialized;
    public void Initialize()
    {
        if (initialized) return;
        initialized = true;
        StartCoroutine(WaitForPlayer());
    }
    IEnumerator WaitForPlayer()
    {
        GameObject player = null;
        while (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
            yield return null;
        }
        attributes = player.GetComponent<PlayerAttributes>();
        if (attributes == null)
            yield break;
    }
    private void Update()
    {
        if (!initialized || attributes == null || manaFillImage == null) return;
        manaFillImage.fillAmount = attributes.CurrentMana / attributes.MaxMana;
    }
}
