using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    //movement
    [SerializeField] private float _speed; 

    // dashing 
    [SerializeField] private float _dashSpeed;
    [SerializeField] private float _dashDuration;

    private Rigidbody2D _playerRigidbody;
    private bool _isDashing;

    private InputAction _moveAction;
    private InputAction _dashAction;
    private InputAction _attackAction;

    private Vector2 _movement;
    private Vector2 _dashDirection;

    // shooting 
    public GameObject _bulletPrefab;
    public Transform _shootPoint;
    public float _bulletVelo = 10f;


    void Awake()
    {
        _playerRigidbody = GetComponent<Rigidbody2D>();

        _moveAction = InputSystem.actions.FindAction("Move");
        _dashAction = InputSystem.actions.FindAction("Dash");
        _attackAction = InputSystem.actions.FindAction("Attack");
    }

    private void OnEnable(){
        _moveAction.Enable();
        _dashAction.Enable();
    }

    private void OnDisable(){
        _moveAction.Disable();
        _dashAction.Disable();
    }

    void Update()
    {
        if(_isDashing){
            return;
        }

        _movement = _moveAction.ReadValue<Vector2>(); // will read lastest movement direction
        if(_movement != Vector2.zero){
            _dashDirection = _movement.normalized;
        }

        if(_dashAction.WasPressedThisFrame()){
            StartCoroutine(Dash());
        }

        if(_attackAction.WasPressedThisFrame()){
            Shoot();
        }
    }

    private void FixedUpdate(){
        if(_isDashing){
            return;
        }
        _playerRigidbody.linearVelocity = _movement * _speed;  // will move the player
    }

    private IEnumerator Dash(){ // overrides normal movement for a bit then move in last input 
        _isDashing = true;

        _playerRigidbody.linearVelocity = _dashDirection * _dashSpeed;

        yield return new WaitForSeconds(_dashDuration);

        _playerRigidbody.linearVelocity = Vector2.zero;

        _isDashing = false;
    }

    public void Shoot(){
        GameObject tempBullet = Instantiate(_bulletPrefab, _shootPoint.position, _shootPoint.rotation);
        tempBullet.GetComponent<Rigidbody2D>().linearVelocity = _shootPoint.up * _bulletVelo;
        Destroy(tempBullet, 7f);
    }
}
