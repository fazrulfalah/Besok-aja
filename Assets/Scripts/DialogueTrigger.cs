using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Isi dialog untuk satu object. Bisa dipakai dua cara:
// 1) Dialog otomatis saat game mulai: centang "Play On Start".
// 2) Dialog saat pemain menekan E: pasang bersama Interactable,
//    lalu di On Interact () pilih DialogueTrigger -> StartDialogue().
public class DialogueTrigger : MonoBehaviour
{
    public string speakerName = "";

    [TextArea(2, 5)]
    public string[] lines;

    [Tooltip("Centang agar dialog langsung muncul saat game dimulai")]
    public bool playOnStart = false;

    private void Start()
    {
        if (playOnStart)
        {
            StartDialogue();
        }
    }

    public void StartDialogue()
    {
        if (DialogueManager.Instance == null)
        {
            Debug.LogWarning("DialogueManager tidak ditemukan di scene.");
            return;
        }

        DialogueManager.Instance.StartDialogue(speakerName, lines);
    }
}