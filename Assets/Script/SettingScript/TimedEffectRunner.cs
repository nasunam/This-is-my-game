using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimedEffectRunner : MonoBehaviour
{
    public static TimedEffectRunner _Instance;
    public static TimedEffectRunner Instance
    {
        get
        {
            if (_Instance == null)
            {
                GameObject go = new GameObject("[TimedEffectRunner");
                _Instance = go.AddComponent<TimedEffectRunner>();
            }
            return _Instance;
        }
    }
}
