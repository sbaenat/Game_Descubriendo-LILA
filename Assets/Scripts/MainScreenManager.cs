using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class MainScreenManager : MonoBehaviour
{
    [Header("Objeto que se mostrará")]
    public GameObject assetToShow;

    [Header("Sprite/Image para fade")]
    public Image fadeImage;

    [Header("Video Player")]
    public VideoPlayer videoPlayer;

    [Header("Tiempo de espera")]
    public float delay = 1f;

    [Header("Duración del fade")]
    public float fadeDuration = 1f;

    [Header("Escena a cargar")]
    public string nextSceneName;

    private bool isShowing = false;

    // Función del botón
    public void ShowAsset()
    {
        if (!isShowing)
        {
            StartCoroutine(ShowAfterDelay());
        }
    }

    private IEnumerator ShowAfterDelay()
    {
        isShowing = true;

        // Activa el fade inmediatamente
        fadeImage.gameObject.SetActive(true);

        // Reinicia alpha
        Color color = fadeImage.color;
        color.a = 0f;
        fadeImage.color = color;

        // Fade In
        LeanTween.alpha(fadeImage.rectTransform, 1f, fadeDuration);

        // Espera principal
        yield return new WaitForSeconds(delay);

        // Activa el objeto principal
        assetToShow.SetActive(true);

        // Reinicia video
        videoPlayer.Stop();
        videoPlayer.frame = 0;

        // Prepara el video
        videoPlayer.Prepare();

        // Espera a que cargue
        while (!videoPlayer.isPrepared)
        {
            yield return null;
        }

        // Reproduce el video
        videoPlayer.Play();

        // Detecta cuando termina
        videoPlayer.loopPointReached += OnVideoFinished;

        // Espera 1 segundo DESPUÉS de iniciar el video
        yield return new WaitForSeconds(0.1f);

        // Desactiva el fade inmediatamente
        fadeImage.gameObject.SetActive(false);

        isShowing = false;
    }

    // Cuando termina el video
    private void OnVideoFinished(VideoPlayer vp)
    {
        videoPlayer.loopPointReached -= OnVideoFinished;

        // Cambia de escena
        SceneManager.LoadScene(nextSceneName);
    }
}
