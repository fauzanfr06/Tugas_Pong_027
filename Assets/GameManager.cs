using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("Skor UI")]
    [SerializeField] private TextMeshProUGUI playerText;
    [SerializeField] private TextMeshProUGUI aiText;

    [Header("Win/Lose UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI statusText;

    private int playerScore = 0;
    private int aiScore = 0;
    private bool isGameOver = false;

    void Start()
    {
        gameOverPanel.SetActive(false);
        UpdateUI();
    }

    public void AddScore(bool isPlayer)
    {
        if (isGameOver) return;

        if (isPlayer) playerScore++;
        else aiScore++;

        UpdateUI();
        CheckWinner();
    }

    void UpdateUI()
    {
        playerText.text = playerScore.ToString();
        aiText.text = aiScore.ToString();
    }

    private void CheckWinner()
    {
        if (playerScore >= 11)
        {
            StartCoroutine(EndGameRoutine("WIN!"));
        }
        else if (aiScore >= 11)
        {
            StartCoroutine(EndGameRoutine("LOSE!"));
        }
    }


    IEnumerator EndGameRoutine(string message)
    {
        isGameOver = true;
        statusText.text = message;
        gameOverPanel.SetActive(true);

        Time.timeScale = 0;

        yield return new WaitForSecondsRealtime(5f);

        ResetGame();
    }

    void ResetGame()
    {
        Time.timeScale = 1;

        playerScore = 0;
        aiScore = 0;
        isGameOver = false;
        UpdateUI();

        gameOverPanel.SetActive(false);

        Ball ball = Object.FindFirstObjectByType<Ball>();
        if (ball != null) ball.ResetPosition();

        Debug.Log("Game Restarted!");
    }
}