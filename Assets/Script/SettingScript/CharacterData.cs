using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "Game/CharacterData")]
public class CharacterData : ScriptableObject
{
    public string characterName;
    public GameObject characterPrefab;
    public Sprite portrait;
    [Header("角色选择背景")]
    public Sprite characterBackground;
    [Header("基础属性")]
    public float baseMaxHealth = 100f;
    public float baseAttack = 10f;
    public float baseAttackRange = 1.5f;
    public float baseAttackInterval = 0.5f;
    public float baseAttackCount = 1f;
    public float baseMoveSpeed = 5f;
    public float baseMana = 100f;
    public float baseManaRate = 1f;
    public float baseCritChance = 0.02f;
    public float baseCritMultiplier = 1.5f;
}
