using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public interface IModifiableStats
{
    float Attack { get; }
    float AttackInterval { get; }
    float CritChance { get; }
    void ModifyAttack(float amount);
    void ModifyAttackCount(float amount);
    void ModifyAttackRange(float amount);
    void ModifyCritChance(float amount);
    void ModifyAttackIntervalMultiplier(float multiplier);
    void SetAttackInterval(float value);
}
