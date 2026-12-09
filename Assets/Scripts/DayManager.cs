using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public struct DayScreenData
{
    public int day;
    public Sprite screenSprite;
}

public enum EndingType
{
    None,
    BadEnding,
    GoodEnding,
    AlternativeEnding
}

public class DayManager : MonoBehaviour
{
    public static DayManager Instance { get; private set; }

    public int currentDay = 1;
    public bool isDayTransitioning { get; private set; } = false;
    public bool hasInteractedForDay { get; private set; } = false;
    public bool isEndingReached { get; private set; } = false;

    public int bedInteractCount { get; private set; } = 0;
    public int tvInteractCount { get; private set; } = 0;
    public int deskInteractCount { get; private set; } = 0;

    private string firstInteractedGroup = ""; // "desk" atau "bed_tv"
    private string lastInteractedGroup = "";

    [Header("Layar Transisi Day")]
    [SerializeField] private GameObject dayTransitionPanel;
    [SerializeField] private Image dayTransitionImage;
    [SerializeField] private string transitionPanelObjectName = "DayTransitionPanel";
    [SerializeField] private DayScreenData[] dayScreens;
    [SerializeField] private float screenDuration = 1.5f;

    [Header("Ending Sprites (Opsional / Cadangan)")]
    [SerializeField] private Sprite defaultBadEndingSprite;
    [SerializeField] private Sprite defaultGoodEndingSprite;
    [SerializeField] private Sprite defaultAlternativeEndingSprite;

    public Sprite DefaultBadEndingSprite => defaultBadEndingSprite;
    public Sprite DefaultGoodEndingSprite => defaultGoodEndingSprite;
    public Sprite DefaultAlternativeEndingSprite => defaultAlternativeEndingSprite;
    public EndingType lastAchievedEnding { get; private set; } = EndingType.None;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;

        FindTransitionPanelIfNeeded();
        if (dayTransitionPanel != null)
        {
            dayTransitionPanel.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isDayTransitioning = false;
        hasInteractedForDay = false;

        // Jangan reset isEndingReached jadi false di sini,
        // supaya saat pindah ke CreditScene status ending tetap terkunci
        FindTransitionPanelIfNeeded();

        if (dayTransitionPanel != null)
        {
            dayTransitionPanel.SetActive(false);
        }
    }

    private void FindTransitionPanelIfNeeded()
    {
        if (dayTransitionPanel == null && !string.IsNullOrEmpty(transitionPanelObjectName))
        {
            GameObject found = GameObject.Find(transitionPanelObjectName);
            if (found != null)
            {
                dayTransitionPanel = found;
            }
        }

        if (dayTransitionPanel != null && dayTransitionImage == null)
        {
            dayTransitionImage = dayTransitionPanel.GetComponent<Image>();
        }
    }

    public void RegisterDayInteraction()
    {
        if (isEndingReached) return;
        hasInteractedForDay = true;
    }

    public void RegisterObjectInteraction(string objectKey)
    {
        if (isEndingReached || string.IsNullOrEmpty(objectKey)) return;

        string key = objectKey.Trim().ToLower();
        string currentGroup = "";

        if (key == "kasur" || key == "bed")
        {
            bedInteractCount++;
            currentGroup = "bed_tv";
        }
        else if (key == "tv" || key == "tv console" || key == "tvconsole")
        {
            tvInteractCount++;
            currentGroup = "bed_tv";
        }
        else if (key == "meja" || key == "desk" || key == "table")
        {
            deskInteractCount++;
            currentGroup = "desk";
        }

        if (!string.IsNullOrEmpty(currentGroup))
        {
            if (string.IsNullOrEmpty(firstInteractedGroup))
            {
                firstInteractedGroup = currentGroup;
            }

            lastInteractedGroup = currentGroup;
        }
    }

    public EndingType EvaluateEndingOnInteract(string objectKey)
    {
        if (string.IsNullOrEmpty(objectKey)) return EndingType.None;

        string key = objectKey.Trim().ToLower();
        bool isBedOrTv = (key == "kasur" || key == "bed" || key == "tv" || key == "tv console" || key == "tvconsole");
        bool isDesk = (key == "meja" || key == "desk" || key == "table");

        if (firstInteractedGroup == "bed_tv" && isDesk && (bedInteractCount > 0 || tvInteractCount > 0))
        {
            return EndingType.AlternativeEnding;
        }

        if (firstInteractedGroup == "desk" && isBedOrTv && deskInteractCount > 0)
        {
            return EndingType.BadEnding;
        }

        if ((key == "kasur" || key == "bed") && bedInteractCount >= 2)
        {
            return EndingType.BadEnding;
        }

        if ((key == "tv" || key == "tv console" || key == "tvconsole") && tvInteractCount >= 2)
        {
            return EndingType.BadEnding;
        }

        if (isDesk && deskInteractCount >= 2)
        {
            return EndingType.GoodEnding;
        }

        return EndingType.None;
    }

    public void MarkEndingReached(EndingType ending = EndingType.None)
    {
        isEndingReached = true;
        isDayTransitioning = false;
        StopAllCoroutines();

        if (dayTransitionPanel != null)
        {
            dayTransitionPanel.SetActive(false);
        }

        if (ending != EndingType.None)
        {
            lastAchievedEnding = ending;
        }
    }

    public void CompleteDayInteractionAndAdvance()
    {
        if (!isEndingReached && hasInteractedForDay && !isDayTransitioning)
        {
            StartNextDay();
        }
    }

    public void StartNextDay()
    {
        if (isDayTransitioning || isEndingReached) return;
        StartCoroutine(NextDayRoutine());
    }

    private IEnumerator NextDayRoutine()
    {
        if (isEndingReached) yield break;

        isDayTransitioning = true;
        currentDay++;

        FindTransitionPanelIfNeeded();
        ApplySpriteForDay(currentDay);

        if (dayTransitionPanel != null && !isEndingReached)
        {
            dayTransitionPanel.SetActive(true);
        }

        yield return new WaitForSeconds(screenDuration);

        if (isEndingReached)
        {
            isDayTransitioning = false;
            yield break;
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void ApplySpriteForDay(int day)
    {
        if (dayTransitionImage == null || dayScreens == null) return;

        for (int i = 0; i < dayScreens.Length; i++)
        {
            if (dayScreens[i].day == day && dayScreens[i].screenSprite != null)
            {
                dayTransitionImage.sprite = dayScreens[i].screenSprite;
                dayTransitionImage.preserveAspect = true;
                return;
            }
        }
    }
}