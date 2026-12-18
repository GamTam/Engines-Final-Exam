using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] private List<EnemyRow> _enemyRows = new List<EnemyRow>();

    private void Awake()
    {
        foreach (EnemyRow row in _enemyRows)
        {
            foreach (Enemy enemy in row._enemyList)
            {
                enemy.OnKilled += CheckIfWaveCleared;
            }
        }
    }

    private void CheckIfWaveCleared()
    {
        foreach (EnemyRow row in _enemyRows)
        {
            if (!row.IsRowDead()) return;
        }
    }
}
