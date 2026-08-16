using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CinemachineTargetSetter : MonoBehaviour
{
    [SerializeField] private CinemachineVirtualCamera virtualCamera;
    private void Start()
    {
        StartCoroutine(WaitForPlayer());
    }
    IEnumerator WaitForPlayer()
    {
        // 等待玩家生成
        while (GameObject.FindGameObjectWithTag("Player") == null)
            yield return null;
        // 设置跟随目标
        if (virtualCamera != null)
        {
            virtualCamera.Follow = PlayerInstance.gameObject.transform;
            virtualCamera.LookAt = PlayerInstance.gameObject.transform;
        }
    }
}
