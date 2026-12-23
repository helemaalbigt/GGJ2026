using UnityEngine;
using UnityEngine.InputSystem;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance { get; private set; }

    [SerializeField] private GameObject menuPanel;

    private bool _isPaused;
    // Start non-pausable until GameController reports its real state.
    private GameController.GameState _currentGameState = GameController.GameState.Intro;

    public static bool IsPaused => Instance != null && Instance._isPaused;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        // GameController sets its initial state in Awake, possibly before our OnEnable subscribed.
        _currentGameState = GameController.CurrentGameState;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void OnEnable()
    {
        GameController.GameStateChanged += OnGameStateChanged;
    }

    private void OnDisable()
    {
        GameController.GameStateChanged -= OnGameStateChanged;
    }

    private void OnGameStateChanged(object sender, GameController.GameState state)
    {
        _currentGameState = state;
        // Auto-unpause if the game leaves a pausable state (e.g. player dies while paused)
        if (_isPaused && !CanPause(state))
            SetPaused(false);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            TryTogglePause();

        if (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame)
            TryTogglePause();
    }

    private void TryTogglePause()
    {
        if (!_isPaused && !CanPause(_currentGameState))
            return;
        SetPaused(!_isPaused);
    }

    // Movement/Building are normal gameplay; EndGame (level completed) should also
    // allow opening the menu so the player can quit without needing to restart first.
    private static bool CanPause(GameController.GameState state) =>
        state == GameController.GameState.Movement ||
        state == GameController.GameState.Building ||
        state == GameController.GameState.EndGame;

    private void SetPaused(bool paused)
    {
        _isPaused = paused;
        menuPanel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
        AudioListener.pause = paused;

        if (paused) CustomInputManager.DisableAllPlayerActions();
        else CustomInputManager.EnableAllPlayerActions();
    }

    public void Resume() => SetPaused(false);

    public void QuitGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
