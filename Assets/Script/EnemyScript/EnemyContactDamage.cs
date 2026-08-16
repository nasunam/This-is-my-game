using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyContactDamage : MonoBehaviour
{
    // [SerializeField] private float damage = 1f;
    [SerializeField] private float cooldown = 2f;
    private float lastDamageTime;
    private EnemyStats stats;
    private void Start()
    {
        stats = GetComponent<EnemyStats>();
    }
    void OnReset()
    {
        lastDamageTime = 0f;
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && Time.time > lastDamageTime + cooldown)
        {
            if (stats == null) return;
            PlayerHealth player = collision.gameObject.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(stats.Damage);
                lastDamageTime = Time.time;
            }
        }
    }
}
