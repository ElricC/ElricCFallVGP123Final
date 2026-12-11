using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class CanvasManager : MonoBehaviour
{
    private enum MenuType
    {
        MainMenu,
        SettingsMenu,
        PauseMenu,
        None
    }

    [Header("UI Elements")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button mainMenuButton;

    [Header("In-Game UI")]
    [SerializeField] private TMP_Text livesText;

    [Header("Menu References")]
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject settingsMenu;
    [SerializeField] private GameObject pauseMenu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (startButton)
            startButton.onClick.AddListener(() => GameManager.Instance.StartNewGame());
        if (settingsButton)
            settingsButton.onClick.AddListener(() => SetMenu(MenuType.SettingsMenu));
        if (quitButton)
            quitButton.onClick.AddListener(QuitButtonClicked);
        if (backButton)
            backButton.onClick.AddListener(() => SetMenu(MenuType.MainMenu));
        if (resumeButton)
            resumeButton.onClick.AddListener(() => SetMenu(MenuType.None));

        if (mainMenuButton)
            mainMenuButton.onClick.AddListener(() =>
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene("Title");
            });

        if (livesText)
        {
            livesText.text = $"Lives: {GameManager.Instance.lives}";
            GameManager.Instance.OnLivesChanged.AddListener((lives) => livesText.text = $"Lives: {lives}"); // Subscribe to the OnLivesChanged event
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!pauseMenu) return; //early return if pauseMenu is not assigned - this prevents input from being checked if the pauseMenu is not assigned. HINT: Think about where you can use this pattern to prevent other inputs from happening...

        if (Input.GetKeyDown(KeyCode.P))
        {
            if (pauseMenu.activeSelf)
            {
                SetMenu(MenuType.None);
            }
            else
            {
                SetMenu(MenuType.PauseMenu);
            }
        }
    }

    void QuitButtonClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnDestroy()
    {
        if (startButton)
            startButton.onClick.RemoveAllListeners();
        if (settingsButton)
            settingsButton.onClick.RemoveAllListeners();
        if (quitButton)
            quitButton.onClick.RemoveAllListeners();
        if (backButton)
            backButton.onClick.RemoveAllListeners();
        if (resumeButton)
            resumeButton.onClick.RemoveAllListeners();
        if (mainMenuButton)
            mainMenuButton.onClick.RemoveAllListeners();
        if (livesText)
            GameManager.Instance.OnLivesChanged.RemoveAllListeners();
    }

    void SetMenu(MenuType type)
    {
        if (mainMenu) mainMenu.SetActive(type == MenuType.MainMenu);
        if (settingsMenu) settingsMenu.SetActive(type == MenuType.SettingsMenu);
        if (pauseMenu) pauseMenu.SetActive(type == MenuType.PauseMenu);

        Time.timeScale = type == MenuType.PauseMenu ? 0f : 1f;
    }

}
