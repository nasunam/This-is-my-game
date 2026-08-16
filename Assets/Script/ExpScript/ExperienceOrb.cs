    using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExperienceOrb : MonoBehaviour
{
    public float expAmount { get; private set; }
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float magnetRange = 3f;
    [SerializeField] private float acceleration = 12f;
    private Transform player;
    private float currentSpeed;
    private void Start()
    {
        StartCoroutine(WaitForPlayer());
        currentSpeed = moveSpeed;
    }
    IEnumerator WaitForPlayer()
    {
        while (PlayerInstance.gameObject == null)
            yield return null;
        player = PlayerInstance.gameObject.transform;
    }
    public void SetExpAmount(float amount)
    {
        expAmount = amount;
    }
    public void ResetOrb()
    {
        currentSpeed = moveSpeed;
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }
    private void Update()
    {
        if (player == null) return;
        float distance = Vector2.Distance(transform.position, player.position);
        if (distance < magnetRange)
        {
            // 加速飞向玩家
            currentSpeed += acceleration * Time.deltaTime;
            transform.position = Vector2.MoveTowards(transform.position, player.position, currentSpeed * Time.deltaTime);
        }
        else
        {
            currentSpeed = moveSpeed; // 重置速度
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerExperience playerExp = other.GetComponent<PlayerExperience>();
            if (playerExp != null)
            {
                playerExp.AddExp(expAmount);
            }
            // 回收到池中
            ExpOrbPool.Instance.ReturnToPool(gameObject);
        }
    }
}
