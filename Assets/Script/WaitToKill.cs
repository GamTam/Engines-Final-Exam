using UnityEngine;

public class WaitToKill : MonoBehaviour
{
    [SerializeField] private float _timeUntilDeath = 1f;
    [SerializeField] private AK.Wwise.Event _explosionSound;
    
    private void Update()
    {
        _timeUntilDeath -= Time.deltaTime;

        if (_timeUntilDeath <= 0f)
        {
            _explosionSound.Post(gameObject);
            Destroy(gameObject);
        }
    }
}
