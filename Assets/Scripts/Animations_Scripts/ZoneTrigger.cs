using UnityEngine;

public class ZoneTrigger : MonoBehaviour
{
    public string zoneName;

    [HideInInspector]
    public bool playerInside = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = true;

        ZonePopupManager.Instance.RegisterZone(this);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = false;

        ZonePopupManager.Instance.UnregisterZone(this);
    }
}
