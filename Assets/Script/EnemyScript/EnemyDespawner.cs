using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDespawner : MonoBehaviour
{
    [SerializeField] private float despawnDistance = 40f;
    private Transform player;
    private EnemyPoolReference poolRef;
    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        poolRef = GetComponent<EnemyPoolReference>();
    }
    private void Update()
    {
        if (player == null || poolRef == null || poolRef.pool == null) return;
        if (Vector3.Distance(transform.position, player.position) > despawnDistance)
            poolRef.pool.Return(gameObject);
    }
}
