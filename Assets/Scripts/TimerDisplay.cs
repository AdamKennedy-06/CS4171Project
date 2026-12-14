using UnityEngine;
using TMPro;

public class TimerDisplay : MonoBehaviour
{
    public TextMeshProUGUI timerText;

    void Update()
    {
        if (GameTimer.Instance == null) { timerText.text = ""; return; }
        int secs = Mathf.CeilToInt(GameTimer.Instance.TimeLeft);
        timerText.text = $"{secs / 60}:{secs % 60:00}";
        timerText.color = secs <= 20 ? Color.red : Color.white;
    }
}