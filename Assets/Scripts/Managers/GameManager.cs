using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour
{
    #region Singleton Pattern
    private static GameManager instance;
    public static GameManager Instance => instance;
    #endregion

    public enum GameState
    {
        MainMenu,
        Playing,
        GameOver
    }

    public void StartNewGame()
    {
        Time.timeScale = 1f;

        // Reset player stats
        _lives = 3;
        _score = 0;

        OnLivesChanged?.Invoke(_lives);

        currentState = GameState.Playing;

        // Stop Title music and start Gameplay track
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic(AudioManager.Instance.gameplayMusic);
        }

        // Load the game scene
        SceneManager.LoadScene("Game");
    }

    public GameState currentState = GameState.MainMenu;

    #region Lives and Score

    public UnityEvent<int> OnLivesChanged = new UnityEvent<int>();
    public int maxLives = 9;
    private int _lives = 3;
    public int lives
    {
        get { return _lives; }
        set
        {
            if (value >= maxLives)
            {
                _lives = maxLives;
            }
            else if (value <= 0)
            {
                _lives = 0;
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlaySFX(AudioManager.Instance.playerDeathSFX);
                }
                GameOver();
            }
            else if (_lives > value)
            {
                _lives = value;
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlaySFX(AudioManager.Instance.playerDeathSFX);
                }
                Respawn();
            }
            else
            {
                _lives = value;
            }

            Debug.Log($"Lives have changed to {_lives}");
            OnLivesChanged?.Invoke(_lives);
        }
    }

    private int _score = 0;
    public int score
    {
        get { return _score; }
        set
        {
            value = Mathf.Max(0, value);
            _score = value;
        }
    }
    #endregion

    [SerializeField] private PlayerController playerPrefab;
    private PlayerController playerInstance;
    public PlayerController PlayerInstance => playerInstance;

    private Vector3 currentCheckpoint;

    public delegate void PlayerStateDelegate(PlayerController player);
    public event PlayerStateDelegate OnPlayerSpawned;
    public event PlayerStateDelegate OnPlayerRespawned;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this);
            return;
        }

        Destroy(gameObject);
    }

    void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Title" && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic(AudioManager.Instance.titleMusic);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (currentState == GameState.GameOver)
            {
                currentState = GameState.MainMenu;
                SceneManager.LoadScene("Title");
            }
        }

        if (Input.GetKeyDown(KeyCode.J))
        {
            lives++;
        }
    }

    public void SpawnPlayer(Vector3 pos)
    {
        playerInstance = Instantiate(playerPrefab, pos, Quaternion.identity);
        UpdateCheckpoint(pos);
        OnPlayerSpawned?.Invoke(playerInstance);
    }

    public void UpdateCheckpoint(Vector3 newPos)
    {
        currentCheckpoint = newPos;
    }

    private void GameOver()
    {
        Debug.Log("Game Over Triggered");

        currentState = GameState.GameOver;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopMusic();
            AudioManager.Instance.PlaySFX(AudioManager.Instance.gameOverSFX);
        }

        SceneManager.LoadScene("GameOver");
    }

    private void Respawn()
    {
        playerInstance.transform.position = currentCheckpoint;
        OnPlayerRespawned?.Invoke(playerInstance);
    }
}