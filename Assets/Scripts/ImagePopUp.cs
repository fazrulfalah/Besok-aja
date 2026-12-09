using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ImagePopup : MonoBehaviour
{
    private static ImagePopup current;

    public static bool IsOpen => current != null;
    public static bool IsEndingOpen => current != null && current.activeEnding != EndingType.None;

    [Tooltip("Gambar normal yang ditampilkan saat interaksi")]
    [SerializeField] private Sprite fullscreenSprite;

    [Tooltip("1 objek UI Image di Canvas")]
    [SerializeField] private Image viewer;

    [Tooltip("Nama scene kredit yang dibuka setelah ending")]
    [SerializeField] private string creditSceneName = "CreditScene";

    [Header("Day & Ending Progression")]
    [Tooltip("Centang di Meja, TV Console, dan Kasur")]
    [SerializeField] private bool countsTowardDay = false;

    [Tooltip("Isi 'kasur', 'tv', atau 'meja' untuk menghitung interaksi menuju ending")]
    [SerializeField] private string endingObjectKey = "";

    [SerializeField] private Sprite badEndingSprite;
    [SerializeField] private Sprite goodEndingSprite;
    [SerializeField] private Sprite alternativeEndingSprite;

    private bool isClosing = false;
    private bool isTransitioningToCredits = false;
    private EndingType activeEnding = EndingType.None;

    private void Awake()
    {
        current = null;
        isClosing = false;
        isTransitioningToCredits = false;
        activeEnding = EndingType.None;

        if (viewer != null)
        {
            viewer.gameObject.SetActive(false);
        }
    }

    public void Show()
    {
        if (isTransitioningToCredits) return;

        if (viewer == null)
        {
            Debug.LogWarning("ImagePopup: Viewer belum diisi di " + gameObject.name);
            return;
        }

        activeEnding = EndingType.None;
        Sprite spriteToShow = fullscreenSprite;

        if (DayManager.Instance != null)
        {
            if (!string.IsNullOrEmpty(endingObjectKey))
            {
                DayManager.Instance.RegisterObjectInteraction(endingObjectKey);
                EndingType evaluated = DayManager.Instance.EvaluateEndingOnInteract(endingObjectKey);

                if (evaluated == EndingType.BadEnding)
                {
                    Sprite chosenBad = badEndingSprite != null ? badEndingSprite : DayManager.Instance.DefaultBadEndingSprite;
                    if (chosenBad != null)
                    {
                        activeEnding = EndingType.BadEnding;
                        spriteToShow = chosenBad;
                    }
                }
                else if (evaluated == EndingType.GoodEnding)
                {
                    Sprite chosenGood = goodEndingSprite != null ? goodEndingSprite : DayManager.Instance.DefaultGoodEndingSprite;
                    if (chosenGood != null)
                    {
                        activeEnding = EndingType.GoodEnding;
                        spriteToShow = chosenGood;
                    }
                }
                else if (evaluated == EndingType.AlternativeEnding)
                {
                    Sprite chosenAlt = alternativeEndingSprite != null ? alternativeEndingSprite : DayManager.Instance.DefaultAlternativeEndingSprite;
                    if (chosenAlt != null)
                    {
                        activeEnding = EndingType.AlternativeEnding;
                        spriteToShow = chosenAlt;
                    }
                }
            }

            if (activeEnding != EndingType.None)
            {
                DayManager.Instance.MarkEndingReached(activeEnding);
            }
            else if (countsTowardDay)
            {
                DayManager.Instance.RegisterDayInteraction();
            }
        }

        if (spriteToShow == null)
        {
            Debug.LogWarning("ImagePopup: Sprite belum diisi di " + gameObject.name);
            return;
        }

        isClosing = false;
        viewer.sprite = spriteToShow;
        viewer.preserveAspect = true;
        viewer.gameObject.SetActive(true);

        current = this;
    }

    public void Close()
    {
        if (isClosing || isTransitioningToCredits) return;

        if (activeEnding != EndingType.None)
        {
            ContinueToCreditsFromEnding();
            return;
        }

        isClosing = true;

        if (viewer != null)
        {
            viewer.gameObject.SetActive(false);
        }

        if (current == this)
        {
            current = null;
        }

        if (DayManager.Instance != null && !DayManager.Instance.isEndingReached && countsTowardDay)
        {
            DayManager.Instance.CompleteDayInteractionAndAdvance();
        }
    }

    public void ContinueToCreditsFromEnding()
    {
        if (isTransitioningToCredits) return;
        isTransitioningToCredits = true;
        isClosing = true;

        EndingType achievedEnding = activeEnding != EndingType.None
            ? activeEnding
            : (DayManager.Instance != null ? DayManager.Instance.lastAchievedEnding : EndingType.None);

        activeEnding = EndingType.None;

        if (viewer != null)
        {
            viewer.gameObject.SetActive(false);
        }

        if (current == this)
        {
            current = null;
        }

        if (DayManager.Instance != null && achievedEnding != EndingType.None)
        {
            DayManager.Instance.MarkEndingReached(achievedEnding);
        }

        SceneManager.LoadScene(creditSceneName);
    }

    public static void ContinueCurrentEndingToCredits()
    {
        if (current != null)
        {
            current.ContinueToCreditsFromEnding();
        }
    }

    public static void CloseCurrent()
    {
        if (current != null)
        {
            if (current.activeEnding != EndingType.None)
            {
                current.ContinueToCreditsFromEnding();
            }
            else
            {
                current.Close();
            }
        }
    }

    private void OnDisable()
    {
        if (current == this)
        {
            current = null;
        }
    }
}