using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    public GameObject controlsPanel; // assign the ControlsPanel object

    void Start()
    {
        if (controlsPanel) controlsPanel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
    }

    // BUTTON HOOKS
    public void StartGame() => SceneManager.LoadScene("Game");
    public void OpenControls() { if (controlsPanel) controlsPanel.SetActive(true); }
    public void CloseControls() { if (controlsPanel) controlsPanel.SetActive(false); }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
