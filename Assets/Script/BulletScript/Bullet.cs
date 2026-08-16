using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public bool IsActive { get; private set; }
    public Vector2 Direction { get; private set; }
    public float Speed { get; private set; }
    public float Damage { get; private set; }
    public float CurrentLifeTime { get; private set; }
    public float MaxLifeTime { get; private set; }
    public void Activate(Vector2 position, Vector2 direction, float speed, float damage, float lifetime)
    {
        transform.position = position;
        Direction = direction.normalized;
        Speed = speed;
        Damage = damage;
        CurrentLifeTime = 0;
        MaxLifeTime = lifetime;
        // 旋转子弹朝向指向
        float angle = Mathf.Atan2(Direction.y, Direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
        IsActive = true;
        gameObject.SetActive(true);
    }
    public void Move(float dt)
    {
        CurrentLifeTime += dt;
        transform.position += (Vector3)(Direction * Speed * dt);
    }
    public bool IsExpired()
    {
        return CurrentLifeTime >= MaxLifeTime;
    }
    public void Deactivate()
    {
        IsActive = false;
        gameObject.SetActive(false);
    }
}
