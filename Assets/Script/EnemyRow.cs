using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRow : MonoBehaviour
{
    [SerializeField] public List<Enemy> _enemyList = new List<Enemy>();

    private Vector2 _startingPos;
    
    private static float _moveInterval = 2f;
    private static float _moveAmount = 0.5f;
    
    private float _moveTimer;
    private bool _goingLeft = true;
    private bool _queueUpMoveDown;

    private void Start()
    {
        _startingPos = transform.position;
        foreach (Enemy enemy in GetComponentsInChildren<Enemy>())
        {
            _enemyList.Add(enemy);
        }
    }

    public void ReInit()
    {
        transform.position = _startingPos;
        _goingLeft = true;
        foreach (Enemy enemy in _enemyList)
        {
            enemy.ReInit();
        }
    }

    public bool IsRowDead()
    {
        foreach (Enemy enemy in _enemyList)
        {
            if (!enemy.IsDead) return false;
        }

        return true;
    }

    private void Update()
    {
        _moveTimer -= Time.deltaTime;

        if (_moveTimer <= 0f)
        {
            Vector2 pos = transform.position;
            if (_queueUpMoveDown)
            {
                pos.y -= _moveAmount;
                _goingLeft = !_goingLeft;
                _queueUpMoveDown = false;
            }
            else
            {
                pos.x += _goingLeft ? -_moveAmount : _moveAmount;
            }

            transform.position = pos;
            _moveTimer = _moveInterval;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Wall"))
        {
            _queueUpMoveDown = true;
        }
        else if (other.gameObject.CompareTag("PlayerArea"))
        {
            if (IsRowDead()) return;
            
            PlayerController.Instance.Kill();
        }
    }
}
