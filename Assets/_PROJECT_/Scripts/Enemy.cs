using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _maxHealth = 5f; //default enemy health


    private Rigidbody2D _rigidBody;
    private Transform _target; 
    private Vector2 _moveDirection;
    private float _currentHealth; 
    private EnemyManager _manager; 

    void Start(){
        _rigidBody = GetComponent<Rigidbody2D>();
        _currentHealth = _maxHealth;

    }

    public void Initialize(Transform playerTarget, EnemyManager managerRef){
        _target = playerTarget;
        _manager = managerRef; 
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
        Destroy(gameObject);
    }
    
}
