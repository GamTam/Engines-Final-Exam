using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 15f;
    [SerializeField] private float _timeToLive = 5f;
    [SerializeField] private AK.Wwise.Event _fireSound;

    private void Start()
    {
        _fireSound.Post(gameObject);
    }
    
    private void Update()
    {
        _timeToLive -= Time.deltaTime;

        if (_timeToLive <= 0)
        {
            Destroy(gameObject);
            return;
        }

        Vector2 pos = transform.position;
        pos.y += _moveSpeed * Time.deltaTime;
        transform.position = pos;
    }

    public void OnHitEnemy()
    {
        Destroy(gameObject);
    }
}
