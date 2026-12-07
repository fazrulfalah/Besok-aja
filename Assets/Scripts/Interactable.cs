using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class Interactable : MonoBehaviour
{
    public string promptText = "Interaksi";
    public UnityEvent onInteract;

    public void Interact()
    {
        Debug.Log("Interaksi dengan: " + gameObject.name);
        onInteract.Invoke();
    }

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }
}