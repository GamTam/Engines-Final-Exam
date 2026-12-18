using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class Enemy : MonoBehaviour
{
    [SerializeField] private GameObject _explosionPrefab;
    [SerializeField] private Bullet _bulletPrefab;
    [SerializeField] private float _bulletCooldown = 4f;
    [SerializeField] private int _scoreValue = 100;

    public static event Action<int> OnKilled;
    private float _cooldownTimer;
    public bool IsDead;

    private void Awake()
    {
        ReInit();
    }

    public void ReInit()
    {
        IsDead = false;
        gameObject.SetActive(true);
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
            Instantiate(_explosionPrefab, transform.position, Quaternion.identity);
            gameObject.SetActive(false);
            IsDead = true;
            OnKilled?.Invoke(_scoreValue);
        }
    }
}
