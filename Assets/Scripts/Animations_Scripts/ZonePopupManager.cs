using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ZonePopupManager : MonoBehaviour
{
    public static ZonePopupManager Instance;

    [Header("Player")]
    public Transform player;

    [Header("UI")]
    public GameObject popupUI;
    public TMP_Text zoneText;
    public RectTransform popupRect;

    [Header("Positions")]
    public Vector2 hiddenPosition;
    public Vector2 visiblePosition;

    [Header("Animation Settings")]
    public float popupDuration = 3f;
    public float animationDuration = 0.5f;

    [Header("Exit Settings")]
    public float hideDelay = 1f;

    private List<ZoneTrigger> activeZones =
        new List<ZoneTrigger>();

    private ZoneTrigger currentZone;

    private Coroutine popupCoroutine;
    private Coroutine hideCoroutine;

    private bool isPopupVisible = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        popupUI.SetActive(false);

        popupRect.anchoredPosition = hiddenPosition;
    }

    // =====================================================
    // REGISTER / UNREGISTER
    // =====================================================

    public void RegisterZone(ZoneTrigger zone)
    {
        if (!activeZones.Contains(zone))
        {
            activeZones.Add(zone);
        }

        // Cancela ocultado pendiente
        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
            hideCoroutine = null;
        }

        UpdateDominantZone();
    }

    public void UnregisterZone(ZoneTrigger zone)
    {
        if (activeZones.Contains(zone))
        {
            activeZones.Remove(zone);
        }

        // Si aún hay zonas activas,
        // cambia a la dominante
        if (activeZones.Count > 0)
        {
            UpdateDominantZone();
            return;
        }

        // Si no quedan zonas,
        // empieza delay para ocultar
        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
        }

        hideCoroutine = StartCoroutine(HideAfterDelay());
    }

    // =====================================================
    // DOMINANT ZONE
    // =====================================================

    private void UpdateDominantZone()
    {
        if (activeZones.Count == 0)
            return;

        ZoneTrigger bestZone = null;

        float closestDistance = Mathf.Infinity;

        foreach (ZoneTrigger zone in activeZones)
        {
            Collider2D zoneCollider =
                zone.GetComponent<Collider2D>();

            Vector2 closestPoint =
                zoneCollider.ClosestPoint(player.position);

            float distance =
                Vector2.Distance(player.position, closestPoint);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                bestZone = zone;
            }
        }

        // Solo cambia si es otra zona
        // o si el popup ya no está visible
        if (bestZone != currentZone || !isPopupVisible)
        {
            currentZone = bestZone;

            ShowPopup(currentZone.zoneName);
        }
    }

    // =====================================================
    // SHOW POPUP
    // =====================================================

    private void ShowPopup(string zoneNameValue)
    {
        // Detiene rutina anterior
        if (popupCoroutine != null)
        {
            StopCoroutine(popupCoroutine);
        }

        // Cancela tweens anteriores
        LeanTween.cancel(popupRect.gameObject);

        popupCoroutine =
            StartCoroutine(PopupRoutine(zoneNameValue));
    }

    private IEnumerator PopupRoutine(string zoneNameValue)
    {
        popupUI.SetActive(true);

        isPopupVisible = true;

        zoneText.text = zoneNameValue;

        // Reinicia posición
        popupRect.anchoredPosition = hiddenPosition;

        // =========================
        // ENTRADA
        // =========================

        LeanTween.move(
            popupRect,
            visiblePosition,
            animationDuration
        ).setEaseOutCubic();

        yield return new WaitForSeconds(animationDuration);

        // =========================
        // TIEMPO VISIBLE
        // =========================

        yield return new WaitForSeconds(popupDuration);

        HidePopup();

        popupCoroutine = null;
    }

    // =====================================================
    // HIDE POPUP
    // =====================================================

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(hideDelay);

        // Si volvió a entrar a una zona,
        // cancela ocultar
        if (activeZones.Count > 0)
            yield break;

        HidePopup();
    }

    private void HidePopup()
    {
        if (!isPopupVisible)
            return;

        // Detiene rutina principal
        if (popupCoroutine != null)
        {
            StopCoroutine(popupCoroutine);
        }

        // Cancela tweens activos
        LeanTween.cancel(popupRect.gameObject);

        StartCoroutine(HideRoutine());
    }

    private IEnumerator HideRoutine()
    {
        // =========================
        // SALIDA
        // =========================

        LeanTween.move(
            popupRect,
            hiddenPosition,
            animationDuration
        ).setEaseInCubic();

        yield return new WaitForSeconds(animationDuration);

        popupRect.anchoredPosition = hiddenPosition;

        popupUI.SetActive(false);

        isPopupVisible = false;

        // IMPORTANTE:
        // Permite que la misma zona
        // vuelva a mostrarse
        currentZone = null;

        popupCoroutine = null;
    }
}