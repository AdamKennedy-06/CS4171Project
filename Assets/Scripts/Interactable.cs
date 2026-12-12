using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public string prompt = "Press E to interact";

    public abstract void Interact();

    public virtual string GetPrompt() => prompt;
}
