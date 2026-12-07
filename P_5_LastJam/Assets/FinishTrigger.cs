using System.Collections;
using UnityEngine;
using TMPro;

public class FinishTrigger : MonoBehaviour
{
    [Header("Finish Line Effects")]
    [SerializeField] private ParticleSystem[] _confettiEffects;
    [SerializeField] private AudioSource _finishAudio;

    [Header("Laps and Countdown Timer")]
    [SerializeField] private float _timeLimitSeconds = 120f;
    [SerializeField] private bool _startOnFirstCross = true;
    [SerializeField] private TextMeshProUGUI _lapsText;
    [SerializeField] private TextMeshProUGUI _timerText;

    [Header("Game Manager")]
    [SerializeField] private GameManager _gameManager;

    [Header("Anti-Cheat (Checkpoints & Direction)")]
    [SerializeField] private int _totalCheckpoints = 2;
    [SerializeField] private GameObject _wrongWayWarningObject;
    [SerializeField] private float _warningDuration = 2.5f;
    [SerializeField] private float _cooldown = 2f;

    private int _completedLaps = 0;
    private int _currentCheckpoint = 0;
    private float _remainingTime;
    private bool _raceStarted = false;
    private bool _raceEnded = false;
    private float _lastTriggerTime = -10f;
    private Coroutine _warningCoroutine;

    public int CompletedLaps => _completedLaps;
    public bool IsRaceEnded => _raceEnded;

    private void Start()
    {
        _remainingTime = _timeLimitSeconds;
        _raceStarted = !_startOnFirstCross;
        if (_wrongWayWarningObject != null) _wrongWayWarningObject.SetActive(false);
        UpdateUI();
    }

    private void Update()
    {
        if (!_raceStarted || _raceEnded) return;

        _remainingTime -= Time.deltaTime;

        if (_remainingTime <= 0f)
        {
            EndRace();
        }

        UpdateTimerDisplay();
    }

    private void EndRace()
    {
        _remainingTime = 0f;
        _raceEnded = true;
        UpdateTimerDisplay();

        if (_gameManager != null)
        {
            _gameManager.TriggerGameOver(_completedLaps);
        }
    }

    public void DeductTime(float seconds)
    {
        if (!_raceStarted || _raceEnded) return;

        _remainingTime -= seconds;
        if (_remainingTime <= 0f)
        {
            EndRace();
        }
        else
        {
            UpdateTimerDisplay();
        }
    }

    public void ReachCheckpoint(int index)
    {
        if (_raceEnded) return;

        if (!_raceStarted || index > _currentCheckpoint + 1)
        {
            ShowCheatWarning();
            return;
        }

        if (index == _currentCheckpoint + 1)
        {
            _currentCheckpoint = index;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (_raceEnded) return;
        if (Time.time - _lastTriggerTime < _cooldown) return;

        _lastTriggerTime = Time.time;

        // Check if player is moving in the SAME direction as Finish/Start's blue arrow (Z)
        float dot = Vector3.Dot(transform.forward, other.transform.forward);
        bool movingForwardWithArrow = dot > 0f;

        // 1. Moving AGAINST the blue arrow = Wrong way / Cheating!
        if (!movingForwardWithArrow)
        {
            ShowCheatWarning();
            return;
        }

        // 2. First cross in the right direction starts the race
        if (!_raceStarted)
        {
            _raceStarted = true;
            _currentCheckpoint = 0;
            UpdateUI();
            return;
        }

        // 3. Moving WITH the blue arrow, but didn't finish all checkpoints yet
        if (_currentCheckpoint < _totalCheckpoints)
        {
            return;
        }

        // 4. Moving WITH the blue arrow AND all checkpoints completed = Valid lap!
        _completedLaps++;
        _currentCheckpoint = 0;
        TriggerCelebration();
        UpdateUI();
    }

    public void ShowCheatWarning()
    {
        if (_wrongWayWarningObject == null) return;

        _wrongWayWarningObject.SetActive(true);
        if (_warningCoroutine != null) StopCoroutine(_warningCoroutine);
        _warningCoroutine = StartCoroutine(HideWarningAfterDelay());
    }

    private IEnumerator HideWarningAfterDelay()
    {
        yield return new WaitForSeconds(_warningDuration);
        if (_wrongWayWarningObject != null) _wrongWayWarningObject.SetActive(false);
    }

    private void TriggerCelebration()
    {
        foreach (ParticleSystem confetti in _confettiEffects)
        {
            if (confetti != null)
            {
                confetti.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                confetti.Play();
            }
        }

        if (_finishAudio != null) _finishAudio.Play();
    }

    private void UpdateUI()
    {
        if (_lapsText != null) _lapsText.text = "Laps: " + _completedLaps;
        UpdateTimerDisplay();
    }

    private void UpdateTimerDisplay()
    {
        if (_timerText == null) return;

        int minutes = Mathf.FloorToInt(_remainingTime / 60f);
        int seconds = Mathf.FloorToInt(_remainingTime % 60f);
        int milliseconds = Mathf.FloorToInt((_remainingTime * 100f) % 100f);

        _timerText.text = string.Format("{0:00}:{1:00}.{2:00}", minutes, seconds, milliseconds);
    }
}
