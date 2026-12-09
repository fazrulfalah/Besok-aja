using System.Collections;
using System.Collections.Generic;
using System.Collections;
using System.Collections;
using System.Collections;
using UnityEngine;
using TMPro;

// Pasang di object Canvas (yang selalu aktif), bukan di Panel-nya.
public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }
    public static bool IsOpen => Instance != null && Instance.isOpen;

    [Header("UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;
    [Tooltip("Opsional: teks nama pembicara")]
    [SerializeField] private TMP_Text speakerText;

    [Header("Efek ketik")]
    [Tooltip("Jeda per huruf (detik). Isi 0 untuk langsung tampil semua.")]
    [SerializeField] private float typeSpeed = 0.03f;

    [Header("Suara ketik (lewat AudioManager)")]
    [Tooltip("Suara pendek yang berbunyi saat huruf muncul")]
    [SerializeField] private AudioClip typingSound;
    [Tooltip("Bunyi tiap berapa huruf. 1 = tiap huruf, 2 = tiap 2 huruf.")]
    [SerializeField] private int soundEveryNLetters = 2;

    private string[] lines;
    private int index;
    private bool isOpen;
    private bool isTyping;
    private Coroutine typingRoutine;

    private void Awake()
    {
        Instance = this;
        dialoguePanel.SetActive(false);
    }

    public void StartDialogue(string speaker, string[] dialogueLines)
    {
        if (isOpen || dialogueLines == null || dialogueLines.Length == 0)
        {
            return;
        }

        lines = dialogueLines;
        index = 0;
        isOpen = true;

        if (speakerText != null)
        {
            speakerText.text = speaker;
        }

        dialoguePanel.SetActive(true);
        ShowLine();
    }

    // Dipanggil saat pemain menekan E ketika dialog sedang terbuka
    public void Advance()
    {
        if (!isOpen)
        {
            return;
        }

        // Kalau teks masih diketik, langsung tampilkan seluruh kalimat
        if (isTyping)
        {
            StopCoroutine(typingRoutine);
            dialogueText.text = lines[index];
            isTyping = false;
            return;
        }

        index++;

        if (index >= lines.Length)
        {
            Close();
        }
        else
        {
            ShowLine();
        }
    }

    private void ShowLine()
    {
        if (typingRoutine != null)
        {
            StopCoroutine(typingRoutine);
        }

        if (typeSpeed <= 0f)
        {
            dialogueText.text = lines[index];
            isTyping = false;
        }
        else
        {
            typingRoutine = StartCoroutine(TypeLine(lines[index]));
        }
    }

    private IEnumerator TypeLine(string line)
    {
        isTyping = true;
        dialogueText.text = "";
        int letterCount = 0;

        foreach (char c in line)
        {
            dialogueText.text += c;

            // Suara ketik lewat AudioManager (spasi tidak dihitung)
            if (typingSound != null && AudioManager.Instance != null && !char.IsWhiteSpace(c))
            {
                letterCount++;

                if (letterCount % Mathf.Max(1, soundEveryNLetters) == 0)
                {
                    AudioManager.Instance.PlaySFX(typingSound);
                }
            }

            yield return new WaitForSeconds(typeSpeed);
        }

        isTyping = false;
    }

    private void Close()
    {
        isOpen = false;
        isTyping = false;
        dialoguePanel.SetActive(false);
    }
}