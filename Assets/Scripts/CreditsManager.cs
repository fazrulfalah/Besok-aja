using System.Collections;
using System.Collections.Generic;
using System;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public struct EndingCreditSprite
{
    public EndingType endingType;
    public Sprite creditSprite;
}

public class CreditsManager : MonoBehaviour
{
    [Header("Tampilan Gambar Kredit")]
    [SerializeField] private Image creditImageViewer;
    [SerializeField] private Sprite defaultCreditSprite;
    [SerializeField] private EndingCreditSprite[] endingCreditSprites;

    [Header("Scene Tujuan")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private bool isReturning = false;

    private void Start()
    {
        ApplyCreditSprite();
    }

    private void ApplyCreditSprite()
    {
        if (creditImageViewer == null) return;

        Sprite chosenSprite = defaultCreditSprite;

        if (DayManager.Instance != null && endingCreditSprites != null)
        {
            EndingType achieved = DayManager.Instance.lastAchievedEnding;
            for (int i = 0; i < endingCreditSprites.Length; i++)
            {
                if (endingCreditSprites[i].endingType == achieved && endingCreditSprites[i].creditSprite != null)
                {
                    chosenSprite = endingCreditSprites[i].creditSprite;
                    break;
                }
            }
        }

        if (chosenSprite != null)
        {
            creditImageViewer.sprite = chosenSprite;
            creditImageViewer.preserveAspect = true;
        }
    }

    public void BackToMainMenu()
    {
        if (isReturning) return;
        isReturning = true;

        if (DayManager.Instance != null)
        {
            Destroy(DayManager.Instance.gameObject);
        }

        SceneManager.LoadScene(mainMenuSceneName);
    }public void ExitGame()
{
    if (DayManager.Instance != null)
    {
        Destroy(DayManager.Instance.gameObject);
    }

    SceneManager.LoadScene("MainMenu");
}
}