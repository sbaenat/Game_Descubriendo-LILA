using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    [Header("Popup UI")]
    public GameObject popupPanel; // Arrastra aquí el panel del popup

    [Header("Scene Names")]
    public string mainMenuSceneName = "MainMenu"; // Nombre de tu escena de menú

    // BOTÓN 1: Salir del juego
    public void QuitGame()
    {
        Application.Quit();

        // Esto solo funciona en editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // BOTÓN 2: Reiniciar / volver al menú principal
    public void GoToMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // BOTÓN 3: Abrir popup
    public void OpenPopup()
    {
        if (popupPanel != null)
            popupPanel.SetActive(true);
    }

    // (Opcional) Cerrar popup
    public void ClosePopup()
    {
        if (popupPanel != null)
            popupPanel.SetActive(false);
    }
}
