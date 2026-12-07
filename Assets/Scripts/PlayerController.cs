using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Player Settings")]
    [SerializeField] private float moveSpeed = 5.0f;

    [Header("Interaction")]
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    private Rigidbody2D body2D;
    private SpriteRenderer sprite;
    private Animator animator;

    private float moveInput;
    private Interactable currentInteractable;

    void Start()
    {
        body2D = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();

        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // ----- Saat dialog terbuka: karakter diam, E untuk lanjut -----
        if (DialogueManager.IsOpen)
        {
            moveInput = 0;
            animator.SetBool("isWalking", false);

            if (Input.GetKeyDown(interactKey))
            {
                DialogueManager.Instance.Advance();
            }

            return;
        }

        // ----- Gerakan -----
        moveInput = Input.GetAxisRaw("Horizontal");

        if (moveInput != 0)
        {
            if (moveInput > 0)
            {
                sprite.flipX = false;
            }
            else if (moveInput < 0)
            {
                sprite.flipX = true;
            }

            animator.SetBool("isWalking", true);
        }
        else
        {
            animator.SetBool("isWalking", false);
        }

        // ----- Interaksi -----
        if (currentInteractable != null && Input.GetKeyDown(interactKey))
        {
            currentInteractable.Interact();
        }
    }

    void FixedUpdate()
    {
        body2D.velocity = new Vector2(moveInput * moveSpeed, body2D.velocity.y);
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