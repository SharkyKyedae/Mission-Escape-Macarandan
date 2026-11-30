
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Objectives")]
    public int terminalsActivated = 0;
    public TMP_Text objectiveText;
    public GameObject exitPortal;

    [Header("Timer")]
    public float timeRemaining = 180f;
    public TMP_Text timerText;

    [Header("Health")]
    public int maxHealth = 3;
    public int currentHealth = 3;
    public TMP_Text healthText;

    private bool gameEnded = false;

    // Results used by the Feedback Scene
    public static bool missionWon;
    public static string failureReason;
    public static int finalTerminals;
    public static int finalHealth;
    public static float finalTime;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        currentHealth = maxHealth;

        UpdateCounter();
        UpdateHealth();
        UpdateTimer();
    }

    void Update()
    {
        if (gameEnded) return;

        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;

            if (timeRemaining <= 0)
            {
                timeRemaining = 0;
                LoseGame("Time ran out!");
            }

            UpdateTimer();
        }
    }

    public void ActivateTerminal()
    {
        if (gameEnded || terminalsActivated >= 3) return;

        terminalsActivated++;
        UpdateCounter();

        if (terminalsActivated >= 3)
        {
            if (exitPortal != null)
            {
                exitPortal.SetActive(true);
            }

            Debug.Log("ALL TERMINALS ACTIVATED! EXIT UNLOCKED!");
        }
    }

    public void TakeDamage(int damage)
    {
        if (gameEnded) return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        UpdateHealth();

        if (currentHealth <= 0)
        {
            LoseGame("You ran out of health!");
        }
    }

    public void WinGame()
    {
        if (gameEnded) return;

        gameEnded = true;

        missionWon = true;
        failureReason = "";
        SaveResults();

        SceneManager.LoadScene("FeedbackScene");
    }

    public void LoseGame(string reason)
    {
        if (gameEnded) return;

        gameEnded = true;

        missionWon = false;
        failureReason = reason;
        SaveResults();

        SceneManager.LoadScene("FeedbackScene");
    }

    void SaveResults()
    {
        finalTerminals = terminalsActivated;
        finalHealth = currentHealth;
        finalTime = timeRemaining;
    }

    void UpdateCounter()
    {
        objectiveText.text = "Terminals: " + terminalsActivated + " / 3";
    }

    void UpdateHealth()
    {
        healthText.text = "Health: " + currentHealth + " / " + maxHealth;
    }

    void UpdateTimer()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);

        timerText.text = "Time: " +
            minutes.ToString("00") + ":" +
            seconds.ToString("00");
    }
}
