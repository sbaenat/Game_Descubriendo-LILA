using UnityEngine;
using UnityEngine.EventSystems;

public class HideMenuOnClick : MonoBehaviour
{
    public GameObject menuUI;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // If click is NOT on UI
            if (!EventSystem.current.IsPointerOverGameObject())
            {
                menuUI.SetActive(false);
            }
        }
    }
}
