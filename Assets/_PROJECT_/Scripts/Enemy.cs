using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] protected float _moveSpeed = 2.5f;
    [SerializeField] private float _maxHealth = 5f; //default enemy health

    [SerializeField] private float _healthScaleMultiplier = 1.2f;

    [SerializeField] private float _speedIncreasePerWave = 0.15f;
    [SerializeField] private float _maxPossibleSpeed = 4.5f;
    [SerializeField] public float _damage = 1f;


    protected Rigidbody2D _rigidBody;
    protected Transform _target; 
    private Vector2 _moveDirection;
    private float _currentHealth; 
    private EnemyManager _manager; 

    [SerializeField] private GameObject _deathParticle; 

    void Start(){
        _rigidBody = GetComponent<Rigidbody2D>();
    }

    public virtual void Initialize(Transform playerTarget, EnemyManager managerRef){
        _target = playerTarget;
        _manager = managerRef; 

        float waveScaleFactor = Mathf.Pow(_healthScaleMultiplier, _manager.CurrentWave - 1); // this will scale the enemy hp depending on the wave
        _maxHealth = _maxHealth * waveScaleFactor;
        _currentHealth = _maxHealth;

        float scaledSpeed = _moveSpeed + ((_manager.CurrentWave - 1) * _speedIncreasePerWave);
        _moveSpeed = Mathf.Min(scaledSpeed, _maxPossibleSpeed);



        Debug.Log($"Enemy Spawning, Scaled Enemy Health {_maxHealth}, and Speed {_moveSpeed}");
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
            _manager.DestroyEnemy(gameObject); // will tell manager to remove from list 
        }
        if(_deathParticle != null){
            Instantiate(_deathParticle, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }
    
}
