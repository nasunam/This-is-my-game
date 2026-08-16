using UnityEngine;
public enum UpgradeEffectType
{
    AttackUp,
    AttackRangeUp,
    AttackSpeedUp,
    AttackCountUp,
    MoveSpeedUp,
    MaxHealthUp,
    ManaUp,
    ManaRateUp,
    CritChanceUp,
    CritMultiplierUp,
}
[CreateAssetMenu(fileName = "NewUpgrade", menuName = "Upgrade/Upgrade Data")]
public class UpgradeData : ScriptableObject
{
    public string upgradeName;
    [TextArea] public string description;
    public Sprite icon;
    public UpgradeEffectType effectType;
    public float effectValue;       // 攻击力增加值、移速增加值、百分比等
}