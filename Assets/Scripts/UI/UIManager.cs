using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Image healthBar;
    public Text healthText;
    public Text waveText;
    public Text scoreText;
    
    private int score = 0;
    private int waveCount = 1;

    void Start()
    {
        UpdateWaveUI();
    }

    public void UpdateHealthBar(float healthPercent)
    {
        healthBar.fillAmount = healthPercent;
        healthText.text = Mathf.Round(healthPercent * 100) + "%";
    }

    public void AddScore(int points)
    {
        score += points;
        scoreText.text = "Score: " + score;
    }

    public void NextWave()
    {
        waveCount++;
        UpdateWaveUI();
    }

    void UpdateWaveUI()
    {
        waveText.text = "Wave: " + waveCount;
    }
}
