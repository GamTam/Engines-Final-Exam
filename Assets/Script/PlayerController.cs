using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : Singleton<PlayerController>
{
    [SerializeField] private GameObject _explosionPrefab;
    [SerializeField] private Bullet _bulletPrefab;
    [SerializeField] private float _moveSpeed = 10f;
    [SerializeField] private float _bulletCooldown = 0.1f;
    
    private Vector2 _moveVector;
    private float _cooldownTimer;
    private Vector2 _startPos;
    
    private void Start()
    {
        _startPos = transform.position;
        InputManager.Controls.Player.Move.performed += OnMoveInput;
        InputManager.Controls.Player.Move.canceled += OnMoveInput;
        InputManager.Controls.Player.Fire.performed += FireBullet;
    }

    private void OnMoveInput(InputAction.CallbackContext context)
    {
        _moveVector = context.ReadValue<Vector2>();
        Debug.Log(_moveVector);
    }

    private void FireBullet(InputAction.CallbackContext context)
    {
        if (_cooldownTimer > 0) return;

        _cooldownTimer = _bulletCooldown;
        Instantiate(_bulletPrefab, transform.position, Quaternion.identity);
    }

    private void Update()
    {
        _cooldownTimer -= Time.deltaTime;
        Vector2 pos = transform.position;

        pos.x += (_moveVector.x * _moveSpeed) * Time.deltaTime;

        transform.position = pos;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            other.gameObject.GetComponent<Bullet>().OnHitEnemy();
            Kill();
        }
    }

    public void ReInit()
    {
        transform.position = _startPos;
    }

    public void Kill()
    {
        Instantiate(_explosionPrefab, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
