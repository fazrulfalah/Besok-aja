using System.Collections;
using System.Collections.Generic;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Player Settings")]
    [SerializeField] private float moveSpeed = 5.0f;

    [Header("Interaction")]
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    [Header("Suara Langkah")]
    [Tooltip("Isi satu atau lebih suara langkah. Kalau lebih dari satu, dipilih acak.")]
    [SerializeField] private AudioClip[] stepSounds;
    [Tooltip("Jeda antar langkah (detik)")]
    [SerializeField] private float stepInterval = 0.35f;

    private Rigidbody2D body2D;
    private SpriteRenderer sprite;
    private Animator animator;

    private float moveInput;
    private float stepTimer;
    private Interactable currentInteractable;

    // Variabel agar dialog awal hanya terpicu sekali saat pertama kali jalan
    private bool hasTriggeredDialogue = false;

    void Start()
    {
        body2D = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // ----- Saat transisi layar hitam Day 2: karakter diam -----
        if (DayManager.Instance != null && DayManager.Instance.isDayTransitioning)
        {
            moveInput = 0f;
            stepTimer = 0f;
            if (animator != null)
            {
                animator.SetBool("isWalking", false);
            }
            return;
        }

        // ----- Saat gambar terbuka: karakter diam -----
        if (ImagePopup.IsOpen)
        {
            moveInput = 0f;
            stepTimer = 0f;
            if (animator != null)
            {
                animator.SetBool("isWalking", false);
            }

            if (Input.GetKeyDown(interactKey) || Input.GetKeyDown(KeyCode.Escape))
            {
                if (ImagePopup.IsEndingOpen)
                {
                    ImagePopup.ContinueCurrentEndingToCredits();
                }
                else
                {
                    ImagePopup.CloseCurrent();
                }
            }

            return;
        }

        // ----- Saat dialog terbuka: karakter diam, E untuk lanjut -----
        if (DialogueManager.IsOpen)
        {
            moveInput = 0f;
            stepTimer = 0f;
            if (animator != null)
            {
                animator.SetBool("isWalking", false);
            }

            if (Input.GetKeyDown(interactKey) && DialogueManager.Instance != null)
            {
                DialogueManager.Instance.Advance();
            }

            return;
        }

        // ----- Gerakan -----
        moveInput = Input.GetAxisRaw("Horizontal");

        if (moveInput != 0f)
        {
            // Picu dialog saat pertama kali pemain menekan tombol gerak
            if (!hasTriggeredDialogue)
            {
                hasTriggeredDialogue = true;

                int day = DayManager.Instance != null ? DayManager.Instance.currentDay : 1;
                string[] initialDialogue = GetInitialDialogueByDay(day);

                if (DialogueManager.Instance != null)
                {
                    DialogueManager.Instance.StartDialogue("Karakter", initialDialogue);

                    // Karakter langsung diam di frame ini, tidak sempat melangkah
                    moveInput = 0f;
                    if (animator != null)
                    {
                        animator.SetBool("isWalking", false);
                    }

                    return;
                }
            }

            if (sprite != null)
            {
                if (moveInput > 0f)
                {
                    sprite.flipX = false;
                }
                else if (moveInput < 0f)
                {
                    sprite.flipX = true;
                }
            }

            if (animator != null)
            {
                animator.SetBool("isWalking", true);
            }

            // ----- Suara langkah -----
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
                PlayStepSound();
                stepTimer = stepInterval;
            }
        }
        else
        {
            // Berhenti: langkah pertama berikutnya langsung berbunyi
            stepTimer = 0f;

            if (animator != null)
            {
                animator.SetBool("isWalking", false);
            }
        }

        // ----- Interaksi -----
        if (currentInteractable != null && Input.GetKeyDown(interactKey))
        {
            currentInteractable.Interact();
        }
    }

    private string[] GetInitialDialogueByDay(int day)
    {
        switch (day)
        {
            case 2:
                return new string[]
                {
                    "Sudah saatnya produktif",
                    "Tapi kasur enak banget.",
                    "Ini mending produktif apa-",
                    "Ah, kasur sayang, aku datang..."
                };

            case 1:
            default:
                return new string[]
                {
                    "Aduh cape kuliah...",
                    "Mana dosen batalin kelas lagi.",
                    "Enaknya ngapain ya?",
                    "Hmm..."
                };
        }
    }

    private void PlayStepSound()
    {
        if (stepSounds == null || stepSounds.Length == 0 || AudioManager.Instance == null)
        {
            return;
        }

        AudioClip clip = stepSounds[Random.Range(0, stepSounds.Length)];
        AudioManager.Instance.PlaySFX(clip);
    }

    void FixedUpdate()
    {
        if (body2D != null)
        {
            body2D.velocity = new Vector2(moveInput * moveSpeed, body2D.velocity.y);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Interactable interactable = other.GetComponent<Interactable>();
        if (interactable != null)
        {
            currentInteractable = interactable;
            Debug.Log("Tekan " + interactKey + " untuk: " + interactable.promptText);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (currentInteractable != null && other.GetComponent<Interactable>() == currentInteractable)
        {
            currentInteractable = null;
        }
    }
}