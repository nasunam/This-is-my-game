using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttributes : MonoBehaviour
{
    private float currentMana;
    private float maxMana;

    public float CurrentMana => currentMana;
    public float MaxMana => maxMana;

    private void Start()
    {
        if (PlayerStats.Instance != null)
        {
            maxMana = PlayerStats.Instance.Mana;
            currentMana = maxMana;
        }
        else
            Debug.LogError("PlayerStats.Instance 为空");
    }
    private void Update()
    {
        // 自动回复魔力
        if (currentMana < maxMana)
        {
            currentMana += PlayerStats.Instance.ManaRate * Time.deltaTime;
            if (currentMana >= maxMana)
                currentMana = maxMana;
        }
    }
    public bool HasEnoughMana(float amount) => currentMana >= amount;
    public void ConsumeMana(float amount)
    {
        currentMana = Mathf.Max(0, currentMana - amount);
        Debug.Log($"剩余魔力值{ currentMana}");
    }
}
