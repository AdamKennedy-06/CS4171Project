using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class MessageDisplay : MonoBehaviour
{
    public TextMeshProUGUI messageText;
    public float showTime = 2.5f;
    public float fadeTime = 0.5f;

    private static MessageDisplay instance;
    private Coroutine running;

    private void Awake()
    {
        instance = this;
        if(messageText != null)
        {
            messageText.text = "";
            messageText.raycastTarget = false;
        }
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    public static void Show(string message)
    {
        Debug.Log(message);
        if (instance != null) instance.Display(message);
    }

    private void Display(string message)
    {
        if (messageText == null) return;
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(ShowRoutine(message));
    }

    private IEnumerator ShowRoutine(string message)
    {
        messageText.text = message;
        SetAlpha(1f);

        yield return new WaitForSeconds(showTime);

        float t = 0f;
        while(t < fadeTime)
        {
            t += Time.deltaTime;
            SetAlpha(1f - Mathf.Clamp01(t / fadeTime));
            yield return null;
        }
        messageText.text = "";
        running = null;
    }

    private void SetAlpha(float a)
    {
        Color c = messageText.color;
        c.a = a;
        messageText.color = c;
    }
}

