using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class WinScreen : MonoBehaviour
{
    public TextMeshProUGUI resultText;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (GameTimer.Instance != null)
        {
            GameTimer.Instance.StopTimer();
            float used = GameTimer.Instance.timeLimit - GameTimer.Instance.TimeLeft;
            resultText.text = $"You escaped!\nTime: {used:0.0} seconds";
        }
        else resultText.text = "You escaped!";
    }

    public void PlayAgain()
    {
        GameTimer.ResetRun();
        PlayerInventory.Reset();
        SceneDoor.NextSpawnId = "";
        SceneManager.LoadScene("Hallway");
    }
}