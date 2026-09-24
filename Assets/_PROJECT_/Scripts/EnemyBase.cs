using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float _moveSpeed;
    Rigidbody2D _rigidBody;
    Transform target; 
    Vector2 moveDirection;

    private void Awake(){
        _rigidBody = GetComponent<Rigidbody2D>();
    }   

    void Start(){
        target = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if(target){
            Vector3 direction = (target.position - transform.position).normalized;
            moveDirection = direction; 
        }
    }
    
    private void FixedUpdate(){
        if(target){
            _rigidBody.linearVelocity = new Vector2(moveDirection.x, moveDirection.y) * _moveSpeed;
        }
    }
    
}
