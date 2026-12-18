using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Bullet _bulletPrefab;
    private float _moveSpeed = 10f;
    
    private Vector2 _moveVector;
    
    private void Start()
    {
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
        Instantiate(_bulletPrefab, transform.position, Quaternion.identity);
    }

    private void Update()
    {
        Vector2 pos = transform.position;

        pos.x += (_moveVector.x * _moveSpeed) * Time.deltaTime;

        transform.position = pos;
    }
}
