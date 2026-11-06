using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankEnemy : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 1.5f; 
    [SerializeField] private float _maxHealth = 15f; 

    [SerializeField] private float _healthScaleMultiplier = 1.3f; 
    [SerializeField] private float _speedIncreasePerWave = 0.05f; 
    [SerializeField] private float _maxPossibleSpeed = 2.5f; 

    private Rigidbody2D _rigidBody;
    private Transform _target; 
    private Vector2 _moveDirection;
    private float _currentHealth; 
    private EnemyManager _manager; 

    void Start(){
        _rigidBody = GetComponent<Rigidbody2D>();
    }

    public void Initialize(Transform playerTarget, EnemyManager managerRef){
        _target = playerTarget;
        _manager = managerRef; 

        float waveScaleFactor = Mathf.Pow(_healthScaleMultiplier, _manager.CurrentWave - 1); 
        _maxHealth = _maxHealth * waveScaleFactor;
        _currentHealth = _maxHealth;

        float scaledSpeed = _moveSpeed + ((_manager.CurrentWave - 1) * _speedIncreasePerWave);
        _moveSpeed = Mathf.Min(scaledSpeed, _maxPossibleSpeed);

        Debug.Log($"Tank Enemy Spawning, Massive Health {_maxHealth}, and Slow Speed {_moveSpeed}");
    }

    void Update()
    {
        if(_target != null){
            _moveDirection = (_target.position - transform.position).normalized;
        }
    }
    
    private void FixedUpdate(){
        if(_target != null){
            _rigidBody.linearVelocity = _moveDirection * _moveSpeed;
        }
    }

    public void EnemyTakeDamage(float damageAmount){
        _currentHealth -= damageAmount;

        if(_currentHealth <= 0){
            Die();
        }
    }

    private void Die(){
        if(_manager != null){
            _manager.DestroyEnemy(gameObject); 
        }
        Destroy(gameObject);
    }
}