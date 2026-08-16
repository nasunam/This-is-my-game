using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerExperienceUI : MonoBehaviour
{
    [SerializeField] private Slider slider;
    private PlayerExperience playerExp;
    private bool initialized;
    public void Initialize()
    {
        if (initialized) return;
        initialized = true;
        StartCoroutine(WaitForPlayer());
    }
    IEnumerator WaitForPlayer()
    {
        GameObject player = null;
        while (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
            yield return null;
        }
        playerExp = player.GetComponent<PlayerExperience>();
        if (playerExp == null)
            yield break;
    }
    private void Update()
    {
        if (playerExp == null || slider == null) return;
        slider.maxValue = playerExp.ExpToNextLevel;
        slider.value = playerExp.CurrentExp;
    }
}
