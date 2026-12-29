using TMPro;
using UnityEngine;

public class ScoreCounter : MonoBehaviour
{

    public static ScoreCounter Instance { get; private set; }
    [SerializeField] private TMP_Text scoreText;
    private int score = 0;

    private void Start()
    {

        Instance = this;
        UpdateText();
    }

    public void AddScore(int amount)
    {
        score = Mathf.Max(0, score + amount);
        UpdateText();
    }

    private void UpdateText()
    {
        if (scoreText != null)
        {
            scoreText.text = $"SCORE {score}";
        }
    }

}