using UnityEngine;
using TMPro;
using UnityEngine.Video;
using UnityEngine.UI;
using System.Collections;

public class GameProgress : MonoBehaviour
{
    public static GameProgress Instance;

    [Header("Points")]
    public int currentPoints = 0;
    public int maxPoints = 8;

    [Header("UI")]
    public TMP_Text pointsText;
    public GameObject congratulationsVideo;
    public GameObject congratulationsPopup;
    public GameObject logoIUD;

    [Header("White Fade")]
    public Image whiteImage;
    public float fadeInDuration = 0.7f;
    public float fadeOutDuration = 0.4f;

    [Header("Video 1")]
    public GameObject videoContainer;
    public VideoPlayer finalVideo;

    [Header("Video 2")]
    public GameObject secondVideoContainer;
    public VideoPlayer secondVideo;

    private bool popupShown = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (congratulationsPopup != null)
        {
            congratulationsPopup.SetActive(false);
            congratulationsVideo.SetActive(false);
            logoIUD.SetActive(false);
        }

        if (videoContainer != null)
            videoContainer.SetActive(false);

        if (secondVideoContainer != null)
            secondVideoContainer.SetActive(false);

        if (whiteImage != null)
        {
            whiteImage.gameObject.SetActive(false);

            Color c = whiteImage.color;
            c.a = 0f;
            whiteImage.color = c;
        }

        if (finalVideo != null)
            finalVideo.loopPointReached += OnFinalVideoEnded;

        if (secondVideo != null)
            secondVideo.loopPointReached += OnSecondVideoEnded;

        UpdateUI();
    }

    public void AddPoint()
    {
        currentPoints++;
        UpdateUI();
    }

    public void CheckFinalMessage()
    {
        if (currentPoints >= maxPoints && !popupShown)
        {
            popupShown = true;
            ShowFinalSequence();
        }
    }

    void ShowFinalSequence()
    {
        ShowWhiteFade(() =>
        {
            if (congratulationsPopup != null)
            {  
                congratulationsPopup.SetActive(true);
                congratulationsVideo.SetActive(true);
                logoIUD.SetActive(true);
            }

            if (videoContainer != null)
                videoContainer.SetActive(true);

            StartCoroutine(PlayFinalVideo());
        });
    }

    // FADE IN (0 to 1)
    void ShowWhiteFade(System.Action onComplete)
    {
        if (whiteImage == null) return;

        whiteImage.gameObject.SetActive(true);
        SetWhiteAlpha(0f);

        LeanTween.value(gameObject, 0f, 1f, fadeInDuration)
            .setOnUpdate(SetWhiteAlpha)
            .setOnComplete(() =>
            {
                onComplete?.Invoke();
            });
    }

    // FADE OUT (0 to 1)
    void HideWhiteFade()
    {
        if (whiteImage == null) return;

        LeanTween.value(gameObject, 1f, 0f, fadeOutDuration)
            .setOnUpdate(SetWhiteAlpha)
            .setOnComplete(() =>
            {
                whiteImage.gameObject.SetActive(false);
            });
    }

    void SetWhiteAlpha(float val)
    {
        Color c = whiteImage.color;
        c.a = val;
        whiteImage.color = c;
    }

    // VIDEO 1
    IEnumerator PlayFinalVideo()
    {
        finalVideo.Stop();
        finalVideo.time = 0;
        finalVideo.Prepare();

        while (!finalVideo.isPrepared)
            yield return null;

        finalVideo.Play();

        HideWhiteFade();
    }

    // VIDEO 2
    void OnFinalVideoEnded(VideoPlayer vp)
    {
        if (videoContainer != null)
            videoContainer.SetActive(false);

        if (secondVideoContainer != null)
            secondVideoContainer.SetActive(true);

        StartCoroutine(PlaySecondVideo());
    }

    IEnumerator PlaySecondVideo()
    {
        secondVideo.Stop();
        secondVideo.time = 0;
        secondVideo.Prepare();

        while (!secondVideo.isPrepared)
            yield return null;

        secondVideo.Play();
    }

    void OnSecondVideoEnded(VideoPlayer vp)
    {
        Debug.Log("Segundo video terminado");
    }

    void UpdateUI()
    {
        if (pointsText != null)
            pointsText.text = currentPoints.ToString();
    }
}