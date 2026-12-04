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

    private bool _isShooting = false;
    [SerializeField] private Transform _aimPivot;

    protected override void Start(){
        base.Start();
    }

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
            if(_aimPivot != null){
                _aimPivot.rotation = Quaternion.Euler(0f, 0f,angle);

            }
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

        Quaternion bulletRotation = transform.rotation;
        if(_aimPivot != null){
            bulletRotation = _aimPivot.rotation;
        }

        GameObject bullet = Instantiate(_bulletPrefab, spawnPos, bulletRotation);

        if(_animator != null){
            StartCoroutine(PlayShootAnimation());
        }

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

    private IEnumerator PlayShootAnimation(){
        if(_isShooting){
            yield break;
        }

        _isShooting = true;
        _animator.SetBool("IsAttacking", true);

        yield return new WaitForSeconds(0.25f);

        _animator.SetBool("IsAttacking", false);
        _isShooting = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, _sightRadius);
    }
}