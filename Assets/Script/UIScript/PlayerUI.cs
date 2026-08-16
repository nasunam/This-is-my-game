using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerUI : MonoBehaviour
{
    public static PlayerUI Instance;
    [Header("UI 模块")]
    [SerializeField] private PlayerHealthUI healthUI;
    [SerializeField] private ManaBarUI manaUI;
    [SerializeField] private PlayerExperienceUI expUI;
    [SerializeField] private SkillSlotsUI skillSlotsUI;
    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        // 统一初始化所有 UI 模块
        if (healthUI) healthUI.Initialize();
        if (manaUI) manaUI.Initialize();
        if (expUI) expUI.Initialize();
        if (skillSlotsUI) skillSlotsUI.Initialize();
    }
}
