using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrawlerEnemy : Enemy
{
    [SerializeField] private float _sightDistance = 6f;
    [SerializeField] private float _chargeDelay = 0.4f;
    [SerializeField] private float _chargeDuration = 0.8f;
    [SerializeField] private float _chargeSpeed = 8f;

    [SerializeField] private Color _walkColor = Color.white; 
    [SerializeField] private Color _prepareColor = Color.yellow;
    [SerializeField] private Color _chareColor = Color.red;

    private bool _isCharging = false;
    private bool _isWaiting = false; 
    private float _chargeTimer = 0f;
    private Vector2 _dashDirection;

    public override void Initialize(Transform playerTarget, EnemyManager managerRef){
        base.Initialize(playerTarget, managerRef);

        if (_animator != null){
        _animator.SetBool("IsDashing", false);}
        Debug.Log("Brawler Enemy has spawned");
    }

    private void Update(){ // looks for player if not charging or waiting
        if(!_isCharging && !_isWaiting && _target != null){
            LookForPlayer();
        }
    }

    private void FixedUpdate(){

    if(_rigidBody == null || _target == null) return;

    if(_isWaiting){
        _rigidBody.linearVelocity = Vector2.zero;
        return;
    }

    if(_isCharging){
        _rigidBody.linearVelocity = _dashDirection * _chargeSpeed;

        _chargeTimer += Time.fixedDeltaTime;

        if(_chargeTimer >= _chargeDuration){
            StopCharging();
        }

        return;
    }

    // Normal walking when not charging or waiting
    Vector2 moveDir = (_target.position - transform.position).normalized;
    _rigidBody.linearVelocity = moveDir * _moveSpeed;
}
    private void LookForPlayer(){
       if (_target == null) return;

        Vector2 toPlayer = _target.position - transform.position;
        float distance = toPlayer.magnitude;

        if (distance <= _sightDistance){
            PrepareCharge(toPlayer.normalized);
        }
    }

    private void PrepareCharge(Vector2 dir){
        if(_isWaiting || _isCharging) return;

        _isWaiting = true; 
        _dashDirection = dir; // lock in dash direction

        Invoke(nameof(BeginCharging), _chargeDelay); //pause briefly for wind up, then trigger dash
    }

    private void BeginCharging(){
        _isWaiting = false; 
        _isCharging = true;
        _chargeTimer = 0f;

        if (_animator != null){
        _animator.SetBool("IsDashing", true);}
    }

    private void StopCharging(){
        _isCharging = false;
        _chargeTimer = 0f; 

        if (_animator != null){
        _animator.SetBool("IsDashing", false);}
    }

    private void OnCollisionEnter2D(Collision2D collision){
        if(_isCharging && !collision.gameObject.CompareTag("Player")){ // Stop charging early if it slams into
            StopCharging();
        }
    }

    private void OnDrawGizmosSelected(){
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + (transform.right * _sightDistance));
    }
}
