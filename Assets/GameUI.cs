using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUI : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI counterText;
    public RectTransform counterTransform;
    public GameObject endScreenPanel;

    public GameObject arrowUp;
    public GameObject arrowDown;
    public GameObject arrowLeft;
    public GameObject arrowRight;

    [Header("Audio")]
    public AudioSource musicSource;
    public AudioClip victoryJingle;

    [Header("Game Settings")]
    public float gameDuration = 90f;

    private float timeLeft;
    private int score = 0;
    private int highScore = 0;
    private bool gameOver = false;

    private Dictionary<string, int> normalCounts = new Dictionary<string, int>();
    private Dictionary<string, int> legendaryCounts = new Dictionary<string, int>();

    public bool IsLocked => gameOver;

    void Start()
    {
        timeLeft = gameDuration;
        highScore = PlayerPrefs.GetInt("HighScore", 0);

        if (endScreenPanel != null)
            endScreenPanel.SetActive(false);

        UpdateText();
    }

    void Update()
    {
        if (!gameOver)
        {
            timeLeft -= Time.deltaTime;

            if (timeLeft <= 0f)
            {
                timeLeft = 0f;
                EndRun();
                return;
            }

            UpdateText();
        }

        if (gameOver && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void AddScore(int amount)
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

    public void RemoveScore(int amount)
    {
        if (gameOver) return;

        score -= amount;
        if (score < 0) score = 0;

        UpdateText();
    }

    public void RegisterCatch(string pokemonName, bool isLegendary)
    {
        if (gameOver) return;
        if (string.IsNullOrEmpty(pokemonName)) return;

        Dictionary<string, int> targetDict = isLegendary ? legendaryCounts : normalCounts;

        if (targetDict.ContainsKey(pokemonName))
            targetDict[pokemonName]++;
        else
            targetDict[pokemonName] = 1;
    }

    void EndRun()
    {
        gameOver = true;

        if (endScreenPanel != null)
            endScreenPanel.SetActive(true);

        StartCoroutine(FadeAndDisable(arrowUp, 0.35f));
        StartCoroutine(FadeAndDisable(arrowDown, 0.35f));
        StartCoroutine(FadeAndDisable(arrowLeft, 0.35f));
        StartCoroutine(FadeAndDisable(arrowRight, 0.35f));

        if (musicSource != null)
        {
            musicSource.Stop();

            if (victoryJingle != null)
                musicSource.PlayOneShot(victoryJingle);
        }

        if (counterTransform != null)
        {
            counterTransform.anchorMin = new Vector2(0.5f, 0.5f);
            counterTransform.anchorMax = new Vector2(0.5f, 0.5f);
            counterTransform.pivot = new Vector2(0.5f, 0.5f);
            counterTransform.anchoredPosition = Vector2.zero;
            counterTransform.sizeDelta = new Vector2(900, 750);
        }

        if (counterText != null)
        {
            counterText.fontSize = 42;
            counterText.alignment = TextAlignmentOptions.Center;
        }

        StringBuilder sb = new StringBuilder();

        sb.AppendLine("COLLECTION COMPLETE!");
        sb.AppendLine();
        sb.AppendLine($"Score: {score}");
        sb.AppendLine($"High Score: {highScore}");
        sb.AppendLine();

        sb.AppendLine("Caught:");
        sb.AppendLine();

        if (normalCounts.Count == 0 && legendaryCounts.Count == 0)
        {
            sb.AppendLine("None");
            sb.AppendLine();
        }
        else
        {
            if (normalCounts.Count > 0)
            {
                sb.AppendLine("Normals:");
                foreach (var entry in normalCounts)
                    sb.AppendLine($"{entry.Key} x{entry.Value}");
                sb.AppendLine();
            }

            if (legendaryCounts.Count > 0)
            {
                sb.AppendLine("Legendaries:");
                foreach (var entry in legendaryCounts)
                    sb.AppendLine($"{entry.Key} x{entry.Value}");
                sb.AppendLine();
            }
        }

        sb.AppendLine("Press R to Restart");

        counterText.text = sb.ToString();
    }

    void UpdateText()
    {
        if (counterText == null) return;

        counterText.text =
            $"Time: {Mathf.CeilToInt(timeLeft)}\n" +
            $"Score: {score}\n" +
            $"High Score: {highScore}";
    }

    IEnumerator FadeAndDisable(GameObject target, float duration)
    {
        if (target == null) yield break;

        CanvasGroup cg = target.GetComponent<CanvasGroup>();
        if (cg == null)
            cg = target.AddComponent<CanvasGroup>();

        float startAlpha = cg.alpha;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            cg.alpha = Mathf.Lerp(startAlpha, 0f, timer / duration);
            yield return null;
        }

        cg.alpha = 0f;
        target.SetActive(false);
    }
}