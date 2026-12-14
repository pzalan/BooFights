
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{   
    private PlayerStats _stats;
    private float _currentPlayerHealth;
    [SerializeField] private GameObject _deathPanel;

    [SerializeField] private HealthBar _healthBar;

    private Animator _animator;

    private void Awake(){
        _stats = GetComponent<PlayerStats>();
        _animator = GetComponent<Animator>();
    }

    private void Start(){
        _currentPlayerHealth = _stats.MaxHealth; 

        if(_healthBar != null){
            _healthBar.SetMaxHealth(_stats.MaxHealth);
        }

    } 

    private void OnCollisionEnter2D(Collision2D collision){
        Enemy enemy = collision.gameObject.GetComponent<Enemy>();
        if(enemy){
            TakeDamage(enemy._damage);
        }
    }
    
    public void TakeDamage(float damage){
        _currentPlayerHealth -= damage; 
        Debug.Log("Player got hit, health decreased by 1");

        if(_healthBar != null){
            _healthBar.SetHealth(_currentPlayerHealth);
        }

        if(_currentPlayerHealth <= 0){
            Debug.Log("Player has died");
            Die();
        }else{
            if(AudioManager.instance != null){
                AudioManager.instance.PlayHurtSound();
            }
        }
    }

    public void ResetHealthToMax(){
        _currentPlayerHealth = _stats.MaxHealth;

        if(_healthBar != null){
            _healthBar.slider.maxValue = _stats.MaxHealth;
            _healthBar.SetHealth(_currentPlayerHealth);
        }
        Debug.Log("Player health fully restored for new wave: " + _currentPlayerHealth);
    }
    
    private void Die(){
        if(_animator != null){
            _animator.SetBool("IsDeath", true);
        }

        if(AudioManager.instance != null){
            AudioManager.instance.PlayDeathClip();
        }

        Time.timeScale = 0f;
        if(_deathPanel != null){
            _deathPanel.SetActive(true);}
    }
}
