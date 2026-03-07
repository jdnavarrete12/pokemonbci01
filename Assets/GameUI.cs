using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUI : MonoBehaviour
{
    public TextMeshProUGUI counterText;

    private int score = 0;
    private int highScore = 0;
    private bool gameOver = false;

    public bool IsLocked => gameOver;

    void Start()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        UpdateText();
    }

    void Update()
    {
        if (gameOver && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void AddPokemon(int amount = 1)
    {
        if (gameOver) return;

        score += amount;

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        UpdateText();
    }

    public void ShowLose()
    {
        if (gameOver) return;

        gameOver = true;
        counterText.text = $"GAME OVER\nScore: {score}\nHigh Score: {highScore}\nPress R to Restart";
    }

    void UpdateText()
    {
        counterText.text = $"Score: {score}\nHigh Score: {highScore}";
    }
}