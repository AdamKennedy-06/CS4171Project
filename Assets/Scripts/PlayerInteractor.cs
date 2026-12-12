using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class PlayerInteractor : MonoBehaviour
{
    public Camera playerCamera;

    public float interactRange = 3f;
    public KeyCode interactKey = KeyCode.E;

    public TextMeshProUGUI promptText;

    private Interactable current;

    private void Start()
    {
        if (playerCamera == null) playerCamera = Camera.main;
        if (promptText != null) promptText.text = "";
    }

    private void Update()
    {
        current = null;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if(Physics.Raycast(ray, out RaycastHit hit, interactRange, ~0, QueryTriggerInteraction.Collide))
        {
            current = hit.collider.GetComponentInParent<Interactable>();
        }
        if (promptText != null)
            promptText.text = current != null ? current.GetPrompt() : "";
        if (current != null && Input.GetKeyDown(interactKey))
            current.Interact();
    }


    public void TryInteract()
    {
        if (current != null) current.Interact();
    }

}
