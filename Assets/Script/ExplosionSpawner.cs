using UnityEngine;
using UnityEngine.Pool;

public class ExplosionSpawner : Singleton<ExplosionSpawner>
{
    [SerializeField] private int _poolSize = 10;
    [SerializeField] private GameObject _explosionPrefab;
    [SerializeField] private ObjectPool<GameObject> _objectPool;

    private void Start()
    {
        _objectPool = new ObjectPool<GameObject>(
            CreateCube,
            OnTakeFromPool,
            OnReturnedToPool,
            OnDestroyPoolObject,
            true,
            _poolSize,
            10
        );
    }

    private GameObject CreateCube()
    {
        GameObject explosion = Instantiate(_explosionPrefab);
        explosion.gameObject.SetActive(false);
        return explosion;
    }

    private void OnTakeFromPool(GameObject cube)
    {
        cube.gameObject.SetActive(true);
    }
    
    private void OnReturnedToPool(GameObject cube)
    {
        cube.gameObject.SetActive(false);
    }

    private void OnDestroyPoolObject(GameObject cube)
    {
        Destroy(cube.gameObject);
    }

    public void SpawnCubeAtPos(Vector2 pos)
    {
        WaitToKill obj = _objectPool.Get().GetComponent<WaitToKill>();
        obj.Init();
        obj.transform.position = pos;
    }
}
