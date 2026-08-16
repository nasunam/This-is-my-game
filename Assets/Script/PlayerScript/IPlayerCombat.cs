using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IPlayerCombat
{
    void TryAttack();
    bool IsAttackFlipLocked();
}
