using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInitializer : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;
    private void Start()
    {
        Debug.Log("PlayerInitializer Start called");
        if (GameSettings.selectedCharacter == null)
        {
            Debug.LogError("No character selected!");
            Debug.LogError("没有选择角色！");
            return;
        }
        // 实例化角色
        GameObject player = Instantiate(GameSettings.selectedCharacter.characterPrefab,
                                        spawnPoint.position, spawnPoint.rotation);
        player.tag = "Player";
        // 初始化PlayerStats
        PlayerStats stats = player.GetComponent<PlayerStats>();
        if (stats != null)
            stats.Initialize(GameSettings.selectedCharacter);
        // 设置全局引用
        PlayerInstance.gameObject = player;
        PlayerInstance.Stats = stats;
        PlayerInstance.Attributes = player.GetComponent<PlayerAttributes>();
        PlayerInstance.Experience = player.GetComponent<PlayerExperience>();
        PlayerInstance.SkillManager = player.GetComponent<PlayerSkillManager>();
    }
}
