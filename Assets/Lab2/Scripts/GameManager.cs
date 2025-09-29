using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Win UI")]
    public GameObject winScreenRoot;     // assign the Win Canvas root GameObject

    public KeyCode restartKey = KeyCode.R;
    public KeyCode mainMenuKey = KeyCode.M;

    bool won;

    void Awake()
    {
        if (winScreenRoot) winScreenRoot.SetActive(false);
    }

    void OnEnable()
    {
        if (LampManager.Instance)
            LampManager.Instance.OnLampCountsChanged += OnLampCountsChanged;
    }

    void OnDisable()
    {
        if (LampManager.Instance)
            LampManager.Instance.OnLampCountsChanged -= OnLampCountsChanged;
    }

    void Start()
    {
        if (LampManager.Instance && LampManager.Instance.AllLit())
            Win();
    }

    void OnLampCountsChanged(int lit, int total)
    {
        if (!won && total > 0 && lit >= total)
            Win();
    }

    void Win()
    {
        won = true;

        // Stop any ongoing bursts and player control
        var bursts = FindObjectsByType<WispLightBurst>(FindObjectsSortMode.None);
        foreach (var b in bursts)
        {
            b.CancelBurst();
            b.enabled = false;
        }

        var look = FindFirstObjectByType<PlayerLook>();
        var move = FindFirstObjectByType<FPSMovement>();
        if (look) look.enabled = false;
        if (move) move.enabled = false;

        // Show win UI and pause
        if (winScreenRoot) winScreenRoot.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 0f;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    void Update()
    {
        if (!won) return;
        if (Input.GetKeyDown(restartKey)) RestartLevel();
        if (Input.GetKeyDown(mainMenuKey)) LoadMainMenu();
    }
}
