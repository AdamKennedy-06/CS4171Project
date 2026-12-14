using UnityEngine;
using UnityEngine.SceneManagement;

public class GameTimer : MonoBehaviour
{
    public static GameTimer Instance;

    public float timeLimit = 120f;
    public string jumpscareScene = "JumpscareScene";
    public float TimeLeft { get; private set; }

    bool running = true;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);   
        TimeLeft = timeLimit;
        PlayerInventory.Reset();          
    }

    void Update()
    {
        if (!running) return;
        TimeLeft -= Time.deltaTime;
        if (TimeLeft <= 0f)
        {
            TimeLeft = 0f;
            running = false;
            SceneManager.LoadScene(jumpscareScene);
        }
    }

    public void StopTimer() { running = false; }

    public static void ResetRun()
    {
        if (Instance != null) Destroy(Instance.gameObject);
        Instance = null;
    }
}