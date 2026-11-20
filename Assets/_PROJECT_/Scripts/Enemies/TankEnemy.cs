using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankEnemy : Enemy
{
    [SerializeField] private float _sightRadius = 7f;
    [SerializeField] private float _fireCooldown = 1.5f;
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private Transform _firePoint; 
    [SerializeField] private float _bulletSpeed = 10f;

    private float _nextFireTime = 0f;

    public override void Initialize(Transform playerTarget, EnemyManager managerRef){
        base.Initialize(playerTarget, managerRef);
        Debug.Log("Tank has spawned");
    }

    private void Update(){
        if(_target == null) return;

        Vector2 toPlayer = _target.position - transform.position;
        float distance = toPlayer.magnitude;

        if(distance > 0.01f){
            float angle = Mathf.Atan2(toPlayer.y, toPlayer.x) * Mathf.Rad2Deg -90f;
            transform.rotation = Quaternion.Euler(0f, 0f,angle);
        }

        if(distance <= _sightRadius){
            if(Time.time >= _nextFireTime){
                Shoot(toPlayer.normalized);
                _nextFireTime = Time.time + _fireCooldown;
            }
        }
    }

    private void FixedUpdate(){
        if(_rigidBody == null || _target == null) return;

    float distance = Vector2.Distance(transform.position, _target.position);

    if(distance <= _sightRadius)
    {
        _rigidBody.linearVelocity = Vector2.zero;
    }
    else
    {
        Vector2 moveDir = (_target.position - transform.position).normalized;
        _rigidBody.linearVelocity = moveDir * _moveSpeed;
    }
    }

    private void Shoot(Vector2 direction){
        if (_bulletPrefab == null) return;

        Vector3 spawnPos = transform.position;
        if (_firePoint != null)
        {
            spawnPos = _firePoint.position;
        }

        GameObject bullet = Instantiate(_bulletPrefab, spawnPos, transform.rotation);

        if (bullet.TryGetComponent<Rigidbody2D>(out Rigidbody2D bulletRb))
        {
            bulletRb.linearVelocity = direction * _bulletSpeed;
        }

        if (bullet.TryGetComponent<EnemyBullet>(out EnemyBullet bulletScript))
        {
            bulletScript.SetDamage(_damage);
        }

        Destroy(bullet, 5f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, _sightRadius);
    }
}