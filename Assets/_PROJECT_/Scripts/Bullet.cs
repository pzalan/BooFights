using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float _damage = 1f;

    private void OnTriggerEnter2D(Collider2D collision){
        if(collision.TryGetComponent<Enemy>(out Enemy enemy)){ // deal damage to enemy and destroy bullet on impact
            enemy.EnemyTakeDamage(_damage);
            Destroy(gameObject);
        }
    }

    
}
