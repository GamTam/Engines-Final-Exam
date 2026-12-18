using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class Enemy : MonoBehaviour
{
    [SerializeField] private GameObject _explosionPrefab;
    [SerializeField] private Bullet _bulletPrefab;
    [SerializeField] private float _bulletCooldown = 4f;

    private float _cooldownTimer;

    private void Awake()
    {
        _cooldownTimer = _bulletCooldown;
    }
    
    private void Update()
    {
        _cooldownTimer -= Time.deltaTime;
        
        if (_cooldownTimer >= 0) return;
        _cooldownTimer = _bulletCooldown;
        
        if (Random.Range(0, 50) < 45) return;

        Instantiate(_bulletPrefab, transform.position, Quaternion.identity);
    }
    
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Bullet"))
        {
            other.gameObject.GetComponent<Bullet>().OnHitEnemy();
            Destroy(gameObject);
            Instantiate(_explosionPrefab, transform.position, Quaternion.identity);
        }
    }
}
