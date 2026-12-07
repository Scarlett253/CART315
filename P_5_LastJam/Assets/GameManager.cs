using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
using Cart315.FirstPerson;

public class GameManager : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject _startPanel;
    [SerializeField] private GameObject _pausePanel;
    [SerializeField] private GameObject _gameOverPanel;
    [SerializeField] private GameObject _hudGroup;

    [Header("Game Over UI")]
    [SerializeField] private TextMeshProUGUI _finalLapsText;
    [SerializeField] private TextMeshProUGUI _rankPhraseText;
    [SerializeField] private int _goodJobMinLaps = 2;
    [SerializeField] private int _letsGoMinLaps = 4;

    [Header("Player Control")]
    [SerializeField] private FPInputManager _playerInput;

    private bool _isGameStarted = false;
    private bool _isPaused = false;
    private bool _isGameOver = false;

    private void Start()
    {
        Time.timeScale = 0f;
        SetCursorState(true);
        if (_playerInput != null) _playerInput.enabled = false;

        if (_startPanel != null) _startPanel.SetActive(true);
        if (_pausePanel != null) _pausePanel.SetActive(false);
        if (_gameOverPanel != null) _gameOverPanel.SetActive(false);
        if (_hudGroup != null) _hudGroup.SetActive(false);
    }

    private void Update()
    {
        if (!_isGameStarted || _isGameOver) return;

        // Uses Unity 6's New Input System instead of old Input.GetKeyDown
        if (Keyboard.current != null &&
           (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.pKey.wasPressedThisFrame))
        {
            if (_isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void StartGame()
    {
        _isGameStarted = true;
        _isPaused = false;
        Time.timeScale = 1f;

        if (_startPanel != null) _startPanel.SetActive(false);
        if (_hudGroup != null) _hudGroup.SetActive(true);
        if (_playerInput != null) _playerInput.enabled = true;

        SetCursorState(false);
    }

    public void PauseGame()
    {
        _isPaused = true;
        Time.timeScale = 0f;

        if (_pausePanel != null) _pausePanel.SetActive(true);
        if (_playerInput != null) _playerInput.enabled = false;

        SetCursorState(true);
    }

    public void ResumeGame()
    {
        _isPaused = false;
        Time.timeScale = 1f;

        if (_pausePanel != null) _pausePanel.SetActive(false);
        if (_playerInput != null) _playerInput.enabled = true;

        SetCursorState(false);
    }

    public void TriggerGameOver(int finalLaps)
    {
        _isGameOver = true;
        Time.timeScale = 0f;

        if (_hudGroup != null) _hudGroup.SetActive(false);
        if (_gameOverPanel != null) _gameOverPanel.SetActive(true);
        if (_playerInput != null) _playerInput.enabled = false;

        if (_finalLapsText != null)
            _finalLapsText.text = "Laps Completed: " + finalLaps;

        if (_rankPhraseText != null)
        {
            if (finalLaps >= _letsGoMinLaps)
                _rankPhraseText.text = "Lets go!";
            else if (finalLaps >= _goodJobMinLaps)
                _rankPhraseText.text = "Good job!";
            else
                _rankPhraseText.text = "Loser!";
        }

        SetCursorState(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void SetCursorState(bool visible)
    {
        Cursor.visible = visible;
        Cursor.lockState = visible ? CursorLockMode.None : CursorLockMode.Locked;
    }
}
