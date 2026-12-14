using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToStart : MonoBehaviour
{
    public float delay = 3f;
    public string sceneName = "Hallway";

    IEnumerator Start()
    {
        yield return new WaitForSeconds(delay);
        GameTimer.ResetRun();
        PlayerInventory.Reset();
        SceneDoor.NextSpawnId = "";
        SceneManager.LoadScene(sceneName);
    }
}