using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Pasang di object yang punya SpriteRenderer + Collider2D (Is Trigger),
// misalnya TV Console. Menukar sprite antara versi biasa dan versi outline.
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteSwapper : MonoBehaviour
{
    [Header("Sprite")]
    [Tooltip("Gambar biasa. Kosongkan untuk memakai sprite yang sedang terpasang.")]
    public Sprite normalSprite;

    [Tooltip("Gambar kedua (misalnya yang ada outline putih)")]
    public Sprite alternateSprite;

    [Header("Mode")]
    [Tooltip("Centang: gambar outline muncul saat pemain dekat, hilang saat menjauh.\n" +
             "Hilangkan centang: gambar hanya berganti saat Toggle() dipanggil (gaya pintu buka/tutup).")]
    public bool swapWhenPlayerNear = true;

    private SpriteRenderer spriteRenderer;
    private bool isAlternate;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (normalSprite == null)
        {
            normalSprite = spriteRenderer.sprite;
        }
    }

    // Dipanggil dari Interactable -> On Interact () untuk mode buka/tutup
    public void Toggle()
    {
        SetAlternate(!isAlternate);
    }

    public void SetAlternate(bool value)
    {
        isAlternate = value;

        if (alternateSprite == null)
        {
            return;
        }

        spriteRenderer.sprite = isAlternate ? alternateSprite : normalSprite;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (swapWhenPlayerNear && other.GetComponentInParent<PlayerController>() != null)
        {
            SetAlternate(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (swapWhenPlayerNear && other.GetComponentInParent<PlayerController>() != null)
        {
            SetAlternate(false);
        }
    }
}