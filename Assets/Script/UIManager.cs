using TMPro;
using UnityEngine;

public class UIManager : Singleton<UIManager>
{
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _waveClearText;
    
    public void UpdateScoreText(int score)
    {
        _scoreText.text = "Score: " + score + "\nHigh:   " + score;
    }

    public void ShowWaveText()
    {
        _waveClearText.gameObject.SetActive(true);
    }

    public void HideWaveClearText()
    {
        _waveClearText.gameObject.SetActive(false);
    }
}
