using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SkillEffectData : ScriptableObject
{
    public abstract void Execute(SkillContext context);
}
