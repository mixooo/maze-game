using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Menu, Playing, Won, Lost }

/// <summary>
/// Owns the game flow: start menu -> playing (60 s countdown) -> win / lose.
/// One per scene. Other scripts talk to it through GameManager.Instance:
///   GameManager.Instance.Win();          // target reached
///   GameManager.Instance.Lose();         // e.g. a hazard
///   GameManager.Instance.AddScore(50);   // e.g. a pickup
///   GameManager.Instance.IsPlaying       // only move things while true
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Rules")]
    [SerializeField] float timeLimit = 60f;
    [Tooltip("Score for every whole second left on the clock when you win.")]
    [SerializeField] int pointsPerSecondLeft = 10;
    [Tooltip("Level number shown on the HUD. 0 = use the scene's build index + 1.")]
    [SerializeField] int levelNumber = 0;

    // Set before reloading a scene so Restart / Next Level skip the start menu.
    static bool skipMenuOnNextLoad;

    public GameState State { get; private set; } = GameState.Menu;
    public bool IsPlaying => State == GameState.Playing;
    public float TimeLimit => timeLimit;
    public float TimeLeft { get; private set; }
    /// <summary>Points collected during play (pickups etc.).</summary>
    public int BonusScore { get; private set; }
    /// <summary>Score shown on the win / lose screen.</summary>
    public int FinalScore { get; private set; }
    public int BestScore => PlayerPrefs.GetInt(BestScoreKey, 0);
    public bool IsNewBest { get; private set; }

    public int Level => levelNumber > 0 ? levelNumber : Mathf.Max(1, SceneManager.GetActiveScene().buildIndex + 1);
    public bool HasNextLevel
    {
        get
        {
            int i = SceneManager.GetActiveScene().buildIndex;
            return i >= 0 && i + 1 < SceneManager.sceneCountInBuildSettings;
        }
    }

    /// <summary>Fired whenever the state changes (the UI listens to this).</summary>
    public event Action<GameState> StateChanged;

    string BestScoreKey => "BestScore_" + SceneManager.GetActiveScene().name;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Two GameManagers in the scene; removing the extra one.", this);
            Destroy(gameObject);
            return;
        }
        Instance = this;
        TimeLeft = timeLimit;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        if (skipMenuOnNextLoad)
        {
            skipMenuOnNextLoad = false;
            StartGame();
        }
        else
        {
            SetState(GameState.Menu);
        }
    }

    void Update()
    {
        // R restarts at any time once the game has begun (e.g. when stuck).
        if (State != GameState.Menu && GameInput.RestartPressed())
        {
            Restart();
            return;
        }

        switch (State)
        {
            case GameState.Menu:
                if (GameInput.ConfirmPressed()) StartGame();
                break;

            case GameState.Playing:
                TimeLeft -= Time.deltaTime;
                if (TimeLeft <= 0f)
                {
                    TimeLeft = 0f;
                    Lose();
                }
                break;

            case GameState.Won:
                if (GameInput.ConfirmPressed())
                {
                    if (HasNextLevel) LoadNextLevel();
                    else Restart();
                }
                break;

            case GameState.Lost:
                if (GameInput.ConfirmPressed()) Restart();
                break;
        }
    }

    // ---------- Public API ----------

    public void StartGame()
    {
        if (State == GameState.Playing) return;
        TimeLeft = timeLimit;
        BonusScore = 0;
        FinalScore = 0;
        IsNewBest = false;
        SetState(GameState.Playing);
    }

    public void Win()
    {
        if (State != GameState.Playing) return;
        FinalScore = Mathf.CeilToInt(TimeLeft) * pointsPerSecondLeft + BonusScore;
        SaveBest();
        SetState(GameState.Won);
    }

    public void Lose()
    {
        if (State != GameState.Playing) return;
        FinalScore = BonusScore; // no time bonus when you lose
        SetState(GameState.Lost);
    }

    public void AddScore(int points)
    {
        if (State != GameState.Playing) return;
        BonusScore += points;
    }

    /// <summary>Optional: give the player extra seconds (e.g. a clock pickup).</summary>
    public void AddTime(float seconds)
    {
        if (State != GameState.Playing) return;
        TimeLeft += seconds;
    }

    public void Restart()
    {
        skipMenuOnNextLoad = true;
        ReloadCurrentScene();
    }

    public void LoadNextLevel()
    {
        if (!HasNextLevel) { Restart(); return; }
        skipMenuOnNextLoad = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void BackToMenu()
    {
        skipMenuOnNextLoad = false;
        ReloadCurrentScene();
    }

    // ---------- Internals ----------

    void ReloadCurrentScene()
    {
        Time.timeScale = 1f;
        int i = SceneManager.GetActiveScene().buildIndex;
        if (i < 0)
        {
            Debug.LogError("This scene is not in Build Settings, so it can't be reloaded. " +
                           "Use menu Maze Game > Add Current Scene To Build Settings.");
            return;
        }
        SceneManager.LoadScene(i);
    }

    void SetState(GameState newState)
    {
        State = newState;
        // Freeze the world outside of play so moving obstacles etc. wait for the player.
        Time.timeScale = newState == GameState.Playing ? 1f : 0f;
        StateChanged?.Invoke(newState);
    }

    void SaveBest()
    {
        if (FinalScore > BestScore)
        {
            PlayerPrefs.SetInt(BestScoreKey, FinalScore);
            PlayerPrefs.Save();
            IsNewBest = true;
        }
    }
}
