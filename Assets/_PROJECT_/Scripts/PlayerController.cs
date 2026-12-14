using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using TMPro;


public class PlayerController : MonoBehaviour
{
    private PlayerStats _stats; 

    // dashing 
    [SerializeField] private float _dashSpeed;
    [SerializeField] private float _dashDuration;
    [SerializeField] private float _dashCooldown = 1.5f;
    [SerializeField] private Transform _dashParticleSpawn;
    private float _nextTimeDash = 0f;

    [SerializeField] private GameObject _dashParticle;

    private Rigidbody2D _playerRigidbody;
    private bool _isDashing;
    private bool _isReloading = false; 

    private InputAction _moveAction;
    private InputAction _dashAction;
    private InputAction _attackAction;
    private InputAction _reloadAction;

    private Vector2 _movement;
    private Vector2 _dashDirection;
    private Vector2 _shootDirection;
    

    // shooting 
    public GameObject _bulletPrefab;
    public Transform _shootPoint;
    [SerializeField] private Transform _aimPivot;
    public float _bulletVelo = 10f;
    private float _nextFireTime = 0f;   

    private int _currentAmmo;
    [SerializeField] private float _reloadDuration = 1.5f;
    [SerializeField] private TextMeshProUGUI _ammoText;  

    private Animator _animator;
    private Vector2 _facingDirection = Vector2.down;

    void Awake()
    {
        _playerRigidbody = GetComponent<Rigidbody2D>();
        _stats = GetComponent<PlayerStats>(); //will get the stats for the player
        _animator = GetComponent<Animator>();

        _moveAction = InputSystem.actions.FindAction("Move");
        _dashAction = InputSystem.actions.FindAction("Dash");
        _attackAction = InputSystem.actions.FindAction("Attack");
        _reloadAction = InputSystem.actions.FindAction("Reload");

        _currentAmmo = _stats.MaxAmmo;
        UpdateAmmo();
    }

    private void OnEnable(){
        _moveAction.Enable();
        _dashAction.Enable();
        _attackAction.Enable();
        _reloadAction.Enable();
    }

    private void OnDisable(){
        _moveAction.Disable();
        _dashAction.Disable();
        _attackAction.Disable();
        _reloadAction.Disable();

    }

    void Update()
    {
        MouseAiming();

        if(_isDashing){
            return;
        }

        _movement = _moveAction.ReadValue<Vector2>(); // will read lastest movement direction
        if(_movement != Vector2.zero){
            _dashDirection = _movement.normalized;
        }

        if(!_isReloading && _dashAction.WasPressedThisFrame() && Time.time >= _nextTimeDash){
            _nextTimeDash = Time.time + _dashCooldown;

            if(AudioManager.instance != null){
                AudioManager.instance.PlayDashSound();
            }
            StartCoroutine(Dash());
        }

        if(!_isReloading && _reloadAction.WasPressedThisFrame() && _currentAmmo < _stats.MaxAmmo){
            StartCoroutine(Reload());
            return;}

        if(!_isReloading && _attackAction.IsPressed() && Time.time >= _nextFireTime){
            Shoot();
            _nextFireTime = Time.time + _stats.FireRate;}

        if(_animator != null){
            Vector2 directionToUse = _facingDirection;
            if(_isDashing){
                directionToUse = _dashDirection;
            }

            _animator.SetFloat("MoveX", directionToUse.x);
            _animator.SetFloat("MoveY", directionToUse.y);

            bool isWalking = false;
            if(!_isDashing && _movement.sqrMagnitude > 0.01){
                isWalking = true;
            }
            _animator.SetBool("IsWalking", isWalking);

            bool isShooting = false;
            if(!_isDashing && !_isReloading && _attackAction.IsPressed() && _currentAmmo > 0){
                isShooting = true;
            }
            _animator.SetBool("IsShooting", isShooting);
        }
    }

    private void FixedUpdate(){
        if(_isDashing){
            return;
        }
        _playerRigidbody.linearVelocity = _movement * _stats.MovementSpeed;  // will move the player
    }

    private IEnumerator Dash(){ // overrides normal movement for a bit then move in last input 
        _isDashing = true;

        if(_animator != null){
            _animator.SetBool("IsDashing", _isDashing);
        }

        if(_dashParticle != null){
            float angle = Mathf.Atan2(_dashDirection.y, _dashDirection.x) * Mathf.Rad2Deg - 90f;
            Vector3 dashPartSpawn = _dashParticleSpawn.position;
            Instantiate(_dashParticle,dashPartSpawn ,Quaternion.Euler(0f, 0f, angle));
        }

        _playerRigidbody.linearVelocity = _dashDirection * _dashSpeed;

        yield return new WaitForSeconds(_dashDuration);

        _playerRigidbody.linearVelocity = Vector2.zero;

        _isDashing = false;

        if(_animator != null){
            _animator.SetBool("IsDashing", _isDashing);
        }
    }

    private void MouseAiming(){
        Vector3 mouseScreenPos = Mouse.current.position.ReadValue();

        mouseScreenPos.z = Mathf.Abs(Camera.main.transform.position.z);

        Vector3 mouseWrldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);

        Vector2 lookDirection = new Vector2(mouseWrldPos.x - transform.position.x, mouseWrldPos.y - transform.position.y);

        if(lookDirection != Vector2.zero){
            _facingDirection = lookDirection.normalized;
            float angle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg - 90f;
            if(_aimPivot != null){
                _aimPivot.rotation = Quaternion.Euler(0f, 0f, angle);

            }
        }
    }
    public void Shoot(){
        if(_currentAmmo <= 0){
            return;
        }
        _currentAmmo--;
        UpdateAmmo();

        if(AudioManager.instance != null){
            AudioManager.instance.PlayShootSound();
        }

        Quaternion bulletRotation = transform.rotation; // this will make sure where ever the mouse is pointing, will shoot
        Vector2 bulletDirection = transform.up;

        if(_aimPivot != null){
            bulletRotation = _aimPivot.rotation;
            bulletDirection = _aimPivot.up;
        }

        GameObject tempBullet = Instantiate(_bulletPrefab, _shootPoint.position, bulletRotation);
        tempBullet.GetComponent<Rigidbody2D>().linearVelocity = bulletDirection * _bulletVelo;

        Bullet bulletScript = tempBullet.GetComponent<Bullet>();
        if(bulletScript != null){
            bulletScript.SetDamage(_stats.Damage); // will update the damage of the bullets when the player gets a damage boost
        }
        
        Destroy(tempBullet, 7f);
    }

    private IEnumerator Reload(){
        if(_isReloading){
            yield break;}

        _isReloading = true;

        if(AudioManager.instance != null){
            AudioManager.instance.PlayReloadSound();
        }

        if(_animator != null){
            _animator.SetBool("IsReloading", _isReloading);
        }

        yield return new WaitForSeconds(_reloadDuration);

        _currentAmmo = _stats.MaxAmmo;
        _isReloading = false;

        if(_animator != null){
            _animator.SetBool("IsReloading", _isReloading);
        }

        UpdateAmmo();
    }

    private void UpdateAmmo(){
        if(_ammoText != null){
            _ammoText.text = "Bullets: " + _currentAmmo;
        }
    }
}
