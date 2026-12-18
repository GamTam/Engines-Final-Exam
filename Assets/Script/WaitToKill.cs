using UnityEngine;

public class WaitToKill : MonoBehaviour
{
    [SerializeField] private float _timeUntilDeath = 1f;
    [SerializeField] private AK.Wwise.Event _explosionSound;

    public void Init()
    {
        gameObject.SetActive(true);
        _explosionSound.Post(gameObject);
        _timeUntilDeath = 1f;
    }
    
    private void Update()
    {
        _timeUntilDeath -= Time.deltaTime;

        if (_timeUntilDeath <= 0f)
        {
            gameObject.SetActive(false);
        }
    }
}
