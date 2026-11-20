
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossEnemy : Enemy
{
    private enum BossState{
        Tank, 
        PreparingCharge, 
        Charging
    }

    [SerializeField] private float _sightRadius = 7f; // tanke/turret attributes
    [SerializeField] private float _fireCooldown = 1.5f;
    [SerializeField] private GameObject  _bulletPrefab;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private float _bulletSpeed = 10f;

    [SerializeField] private float _tankPhaseDuration = 6f;
    [SerializeField] private float _chargePhaseDuration = 5f;

    [SerializeField] private float _chargeDelay = 0.4f; // the brawler/dash attributes
    [SerializeField] private float _chargeDuration = 0.8f; 
    [SerializeField] private float _chargeSpeed = 8f;

    private BossState _currentState = BossState.Tank;

    private float _phaseTimer; 
    private float _nextFireTime;
    private float _chargeTimer;
    
    private Vector2 _dashDirection;

    public override void Initialize(Transform playerTarget, EnemyManager managerRef){
        base.Initialize(playerTarget, managerRef);

        _currentState = BossState.Tank;
        _phaseTimer = 0f;
        _nextFireTime = 0f;

        Debug.Log("Boss has spawned");
    }

    private void Update(){
        if(_target == null) return;

        Vector2 toPlayer = _target.position - transform.position;

        float angle = Mathf.Atan2(toPlayer.y, toPlayer.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        switch(_currentState){
            case BossState.Tank:
                TankUpdate();
                break;

            case BossState.PreparingCharge:
                break;

            case BossState.Charging:
                break;
        }
    }

    private void FixedUpdate(){
        if(_rigidBody == null || _target == null) return;

        if(_currentState == BossState.Tank){
            float distance = Vector2.Distance(transform.position, _target.position);

            if(distance <= _sightRadius){
                _rigidBody.linearVelocity = Vector2.zero;
            }else{
                Vector2 direction = (_target.position - transform.position).normalized;
                _rigidBody.linearVelocity = direction * _moveSpeed;
            }
        }
        else if(_currentState == BossState.PreparingCharge){
            _rigidBody.linearVelocity = Vector2.zero;
        }
        else if(_currentState == BossState.Charging){
            _rigidBody.linearVelocity = _dashDirection * _chargeSpeed;
            _chargeTimer += Time.fixedDeltaTime;

            if(_chargeTimer >= _chargeDuration){
                EndCharge();
            }
        }
    }

    private void TankUpdate(){
        _phaseTimer += Time.deltaTime;
        
        float distance = Vector2.Distance(transform.position, _target.position);

        if(distance <= _sightRadius){
            if(Time.time >= _nextFireTime){
                Shoot((_target.position - transform.position).normalized);
                _nextFireTime = Time.time + _fireCooldown;
            }
        }

        if(_phaseTimer >= _tankPhaseDuration){
            StartChargePhase();
        }
    }

    private void StartChargePhase(){
        _currentState = BossState.PreparingCharge;
        _phaseTimer = 0f;

        _dashDirection = (_target.position - transform.position).normalized;

        Debug.Log("Boss preparing to charge");
        Invoke(nameof(BeginCharge), _chargeDelay);
    }

    private void BeginCharge(){
        if(_target == null) return;

        _currentState = BossState.Charging;
        _chargeTimer = 0f;
        Debug.Log("Boss Charging");
    }

    private void EndCharge(){
        _currentState = BossState.Tank;
        _phaseTimer = 0f;

        _rigidBody.linearVelocity = Vector2.zero;

        Debug.Log("Boss returning to tank phase");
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
