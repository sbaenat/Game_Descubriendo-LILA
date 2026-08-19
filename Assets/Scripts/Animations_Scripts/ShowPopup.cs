using UnityEngine;

public class ShowPopup : MonoBehaviour
{
    private Vector3 originalScale;

    private void Awake()
    {
        originalScale = Vector3.one;
    }

    private void OnEnable()
    {
        transform.localScale = Vector3.zero;

        LeanTween.scale(gameObject, originalScale, 0.25f)
            .setEaseOutBack();
    }

    public void Close()
    {
        LeanTween.scale(gameObject, Vector3.zero, 0.2f)
            .setEaseInBack()
            .setOnComplete(() =>
            {
                gameObject.SetActive(false);

                if (GameProgress.Instance != null)
                {
                    GameProgress.Instance.CheckFinalMessage();
                }
            });
    }
}
