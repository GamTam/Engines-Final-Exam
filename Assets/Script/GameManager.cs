using System.Collections.Generic;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private List<EnemyRow> _enemyRows = new List<EnemyRow>();
    [SerializeField] private float _timeBetweenWaves = 5f;

    private int _currentScore = 0;
    private float _waveTransitionTimer;

    private bool _inWaveTransition;
    
    private void Awake()
    {
        Enemy.OnKilled += CheckIfWaveCleared;
    }

    private void Update()
    {
        if (_inWaveTransition)
        {
            _waveTransitionTimer -= Time.deltaTime;
            if (_waveTransitionTimer <= 0)
            {
                UIManager.Instance.HideWaveClearText();
                foreach (EnemyRow row in _enemyRows)
                {
                    row.ReInit();
                }

                PlayerController.Instance.ReInit();
                _inWaveTransition = false;
            }
        }
    }

    private void CheckIfWaveCleared(int scoreValue)
    {
        _currentScore += scoreValue;
        
        UIManager.Instance.UpdateScoreText(_currentScore);
        
        foreach (EnemyRow row in _enemyRows)
        {
            Debug.Log("ASHDSKJA");
            if (!row.IsRowDead()) return;
        }

        _waveTransitionTimer = _timeBetweenWaves;
        _inWaveTransition = true;
        UIManager.Instance.ShowWaveText();
    }
}
