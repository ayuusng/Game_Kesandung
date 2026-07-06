using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public TextMeshProUGUI scoreText;

    private int score = 0;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UpdateUI();
    }

    public void AddPoint()
    {
        score += 10;

        UpdateUI();
    }

    void UpdateUI()
    {
        scoreText.text = score.ToString();
    }
}