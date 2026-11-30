
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class FeedbackManager : MonoBehaviour
{
    public TMP_Text resultTitle;
    public TMP_Text resultMessage;

    void Start()
    {
        // Unlock and show the mouse cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (GameManager.missionWon)
        {
            resultTitle.text = "MISSION COMPLETE!";
            resultMessage.text = "Congratulations! You escaped!\n\n" +
                "Terminals Activated: " + GameManager.finalTerminals + "\n" +
                "Health Remaining: " + GameManager.finalHealth + "\n" +
                "Time Remaining: " + FormatTime(GameManager.finalTime);
        }
        else
        {
            resultTitle.text = "MISSION FAILED!";
            resultMessage.text = GameManager.failureReason + "\n\n" +
                "Terminals Activated: " + GameManager.finalTerminals + "\n" +
                "Health Remaining: " + GameManager.finalHealth + "\n" +
                "Time Remaining: " + FormatTime(GameManager.finalTime);
        }
    }

    string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);

        return minutes.ToString("00") + ":" + seconds.ToString("00");
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
