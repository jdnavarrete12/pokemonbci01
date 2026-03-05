using TMPro;
using UnityEngine;

public class GameUI : MonoBehaviour
{
    public TextMeshProUGUI counterText;
    public int goal = 5;

    private int collected = 0;
    private bool hasWon = false;

    void Start()
    {
        UpdateText();
    }

    void Update()
    {
        if (hasWon && Input.GetKeyDown(KeyCode.R))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
            );
        }
    }

    public void AddPokemon(int amount = 1)
    {
        if (hasWon) return;

        collected += amount;

        if (collected >= goal)
        {
            hasWon = true;
            counterText.text = "YOU WIN!\nPress R to Restart";
        }
        else
        {
            UpdateText();
        }
    }

    void UpdateText()
    {
        counterText.text = $"Pokemon: {collected} / {goal}";
    }
}