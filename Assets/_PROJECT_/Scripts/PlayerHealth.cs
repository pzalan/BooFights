
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{   
    [SerializeField] public int _playerMaxHealth = 3;
    private int _currentPlayerHealth;

    private void Start(){
        _currentPlayerHealth = _playerMaxHealth; 

    } 

    private void OnCollisionEnter2D(Collision2D collision){
        Enemy enemy = collision.gameObject.GetComponent<Enemy>();
        if(enemy){
            TakeDamage(1);
        }
    }
    
    private void TakeDamage(int damage){
        _currentPlayerHealth -= damage; 
        Debug.Log("Player got hit, health decreased by 1");

        if(_currentPlayerHealth <= 0){
            Debug.Log("Player has died");
        }
    }
    
}
