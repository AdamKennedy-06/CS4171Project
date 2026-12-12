using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SearchableFurniture : Interactable
{
   public enum OpenType { Rotate, Slide }

    public Transform movingPart;
    public OpenType openType = OpenType.Rotate;
    public Vector3 openAmount = new Vector3(0, 90, 0);
    public float openDuration = 0.6f;
    public bool canClose = true;

    public string keyIdInside = "";
    public string foundMessage = "You found a key!";
    public string emptyMessage = "Nothing here.";


    public AudioSource openSound;
    public AudioSource keyFoundSound;
    public GameObject keyVisual;

    private bool isOpen;
    private bool isMoving;
    private bool keyTaken;
    private Vector3 closedPos;
    private Quaternion closedRot;
    private string lastMessage = "";

    private void Awake()
    {
        if (movingPart == null) movingPart = transform;
        closedPos = movingPart.localPosition;
        closedRot = movingPart.localRotation;
        prompt = "Tap Use to open";
    }

    public override string GetPrompt()
    {
        if (isMoving) return "";
        if (!isOpen) return "Tap Use to open";
        return canClose ? "Tap Use to close" : "";
    }

    public override void Interact()
    {
        if (isMoving) return;

        if (!isOpen)
        {
            StartCoroutine(Move(true));
            isOpen = true;

            if(!string.IsNullOrEmpty(keyIdInside) && !keyTaken)
            {
                keyTaken = true;
                PlayerInventory.Add(keyIdInside);
                if (keyVisual != null) keyVisual.SetActive(false);
                lastMessage = foundMessage;
                if (keyFoundSound != null) keyFoundSound.Play();
            } else
            {
                lastMessage = string.IsNullOrWhiteSpace(emptyMessage) ? "Nothing Here." : emptyMessage; 
            }
            MessageDisplay.Show(lastMessage); 
        }
        else if (canClose)
        {
            StartCoroutine(Move(false));
            isOpen = false;
        }
    }

    private IEnumerator Move(bool open)
    {
        isMoving = true;
        if (openSound != null) openSound.Play();

        Vector3 startPos = movingPart.localPosition;
        Quaternion startRot = movingPart.localRotation;

        Vector3 endPos = startPos;
        Quaternion endRot = startRot;

        if (openType == OpenType.Rotate)
            endRot = open ? closedRot * Quaternion.Euler(openAmount) : closedRot;
        else
            endPos = open ? closedPos + openAmount : closedPos;

        float t = 0f;
        while(t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.01f, openDuration);
            float eased = Mathf.SmoothStep(0f, 1f, t);
            movingPart.localPosition = Vector3.Lerp(startPos, endPos, eased);
            movingPart.localRotation = Quaternion.Slerp(startRot, endRot, eased);
            yield return null;
        }
        isMoving = false;
    }
}


