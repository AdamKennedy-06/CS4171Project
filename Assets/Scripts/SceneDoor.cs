using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneDoor : Interactable
{
    public string sceneToLoad = "Room1";
    public string spawnpointId = "Default";

    public string requiredKeyId = "";
    public bool consumeKey = false;
    public string lockedMessage = "It's locked. You need a key.";

    public AudioSource unlockSound;
    public AudioSource lockedSound;

    public float loadDelay = 0.6f;
    private bool loading;

    public static string NextSpawnId = "";
    private bool showLockedMessage;

    private void Awake()
    {
        prompt = "Tap Use to open door";
    }

    public override string GetPrompt()
    {
        bool locked = !string.IsNullOrEmpty(requiredKeyId) && !PlayerInventory.Has(requiredKeyId);
        return locked ? "Locked" : "Tap Use to open door";
    }

    public override void Interact()
    {
        if(!string.IsNullOrEmpty(requiredKeyId) && !PlayerInventory.Has(requiredKeyId))
        {
            if (lockedSound != null) lockedSound.Play();
            MessageDisplay.Show(lockedMessage);
            return;
        }

        if (loading) return;
        loading = true;

        if (consumeKey && !string.IsNullOrEmpty(requiredKeyId))
            PlayerInventory.Remove(requiredKeyId);

        if (unlockSound != null) unlockSound.Play();
        StartCoroutine(LoadAfterDelay());
    }

    private IEnumerator LoadAfterDelay()
    {
        NextSpawnId = spawnpointId;
        yield return new WaitForSeconds(loadDelay);
        SceneManager.LoadScene(sceneToLoad);
    }

}
