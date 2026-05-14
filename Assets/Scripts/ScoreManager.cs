using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [Header("UI")]
    public Text scoreText;
    public GameObject congratsPopup;

    [Header("Win Condition")]
    public int pointsToWin = 200;

    private int totalScore = 0;
    private bool hasWon = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        targets = FindObjectsByType<ScoreTarget>(FindObjectsSortMode.None);
        Debug.Log($"ScoreManager found {targets.Length} targets");

        if (congratsPopup != null)
            congratsPopup.SetActive(false);

        UpdateUI();
    }

    private ScoreTarget[] targets;

    public void AddScore(int points)
    {
        totalScore += points;
        UpdateUI();

        if (!hasWon && totalScore >= pointsToWin)
        {
            hasWon = true;
            ShowCongrats();
        }
    }

    public void ResetAndRespawn()
    {
        totalScore = 0;
        hasWon = false;
        UpdateUI();

        if (congratsPopup != null)
            congratsPopup.SetActive(false);

        foreach (ScoreTarget target in targets)
        {
            if (target != null)
                target.Respawn();
        }

        Debug.Log("Score reset and all targets respawned");
    }

    void ShowCongrats()
    {
        if (congratsPopup != null)
            congratsPopup.SetActive(true);

        // Unlock and show cursor so player can click the button
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ClosePopup()
    {
        if (congratsPopup != null)
            congratsPopup.SetActive(false);

        // Lock cursor again for gameplay
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + totalScore;
    }
}