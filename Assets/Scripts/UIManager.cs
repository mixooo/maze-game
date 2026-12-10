using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows the right screen for the game state:
///   Menu    -> start panel
///   Playing -> HUD (timer, score, level)
///   Won/Lost-> end panel with the final score
/// Easiest setup: menu "Maze Game > Build Game UI" creates the whole canvas and wires this up.
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject startPanel;
    public GameObject hudPanel;
    public GameObject endPanel;

    [Header("HUD")]
    public TMP_Text timerText;
    public TMP_Text scoreText;
    public TMP_Text levelText;

    [Header("End screen")]
    public TMP_Text endTitleText;
    public TMP_Text endScoreText;
    public TMP_Text endHintText;
    public Button nextLevelButton;

    [Header("Style")]
    [SerializeField] float lowTimeWarning = 10f;
    [SerializeField] Color normalTimeColor = Color.white;
    [SerializeField] Color lowTimeColor = new Color(1f, 0.3f, 0.3f);
    [SerializeField] Color winColor = new Color(0.4f, 1f, 0.5f);
    [SerializeField] Color loseColor = new Color(1f, 0.4f, 0.4f);

    GameManager gm;

    void Start()
    {
        gm = GameManager.Instance;
        if (gm == null)
        {
            Debug.LogError("UIManager: no GameManager in the scene.", this);
            enabled = false;
            return;
        }
        gm.StateChanged += OnStateChanged;
        OnStateChanged(gm.State);
    }

    void OnDestroy()
    {
        if (gm != null) gm.StateChanged -= OnStateChanged;
    }

    void Update()
    {
        if (gm == null || gm.State != GameState.Playing) return;
        RefreshHud();
    }

    void OnStateChanged(GameState state)
    {
        if (startPanel) startPanel.SetActive(state == GameState.Menu);
        if (hudPanel) hudPanel.SetActive(state == GameState.Playing);
        if (endPanel) endPanel.SetActive(state == GameState.Won || state == GameState.Lost);

        if (state == GameState.Playing) RefreshHud();
        if (state == GameState.Won || state == GameState.Lost) FillEndScreen(state == GameState.Won);
    }

    void RefreshHud()
    {
        if (timerText)
        {
            int secs = Mathf.CeilToInt(gm.TimeLeft);
            timerText.text = $"{secs / 60}:{secs % 60:00}";
            timerText.color = gm.TimeLeft <= lowTimeWarning ? lowTimeColor : normalTimeColor;
        }
        if (scoreText) scoreText.text = $"Score: {gm.BonusScore}";
        if (levelText) levelText.text = $"Level {gm.Level}";
    }

    void FillEndScreen(bool won)
    {
        if (endTitleText)
        {
            endTitleText.text = won ? "YOU WIN!" : (gm.TimeLeft <= 0f ? "TIME'S UP!" : "GAME OVER");
            endTitleText.color = won ? winColor : loseColor;
        }

        if (endScoreText)
        {
            string text = $"Final score: {gm.FinalScore}";
            if (won) text += $"\nTime left: {Mathf.CeilToInt(gm.TimeLeft)} s";
            text += gm.IsNewBest ? "\nNEW BEST!" : $"\nBest: {gm.BestScore}";
            endScoreText.text = text;
        }

        bool showNext = won && gm.HasNextLevel;
        if (nextLevelButton) nextLevelButton.gameObject.SetActive(showNext);

        if (endHintText)
            endHintText.text = showNext ? "Enter: next level    R: play again"
                                        : "Enter or R: play again";
    }

    // ---------- Button hooks ----------

    public void OnStartClicked() { if (gm != null) gm.StartGame(); }
    public void OnRestartClicked() { if (gm != null) gm.Restart(); }
    public void OnNextLevelClicked() { if (gm != null) gm.LoadNextLevel(); }
    public void OnMenuClicked() { if (gm != null) gm.BackToMenu(); }

    public void OnQuitClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
