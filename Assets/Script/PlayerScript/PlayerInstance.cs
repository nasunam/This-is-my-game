using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class PlayerInstance
{
    public static PlayerStats Stats;
    public static PlayerAttributes Attributes;
    public static PlayerExperience Experience;
    public static PlayerSkillManager SkillManager;
    public static GameObject gameObject;
    public static void Clear()
    {
        Stats = null;
        Attributes = null;
        Experience = null;
        SkillManager = null;
        gameObject = null;
    }
}
