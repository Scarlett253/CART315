using UnityEngine;
using TMPro;

public class FinishTrigger : MonoBehaviour
{
    [Header("Finish effects")]
    [SerializeField] private ParticleSystem[] _confettiEffects;
    [SerializeField] private AudioSource _finishAudio;

    [Header("Laps and timer (chronometer)")]
    [SerializeField] private float _timeLimitSeconds = 120f; // 120s = 2 min (60 a 180s)
    [SerializeField] private bool _startOnFirstCross = true;  
    [SerializeField] private TextMeshProUGUI _lapsText;
    [SerializeField] private TextMeshProUGUI _timerText;

    [Header("Anti-Double Counting")]
    [SerializeField] private float _cooldown = 5f;

    private int _completedLaps = 0;
    private float _remainingTime;
    private bool _raceStarted = false;
    private bool _raceEnded = false;
    private float _lastTriggerTime = -10f;

 
    public int CompletedLaps => _completedLaps;
    public bool IsRaceEnded => _raceEnded;

    private void Start()
    {
        _remainingTime = _timeLimitSeconds;
        _raceStarted = !_startOnFirstCross;
        UpdateUI();
    }

    private void Update()
    {
        if (!_raceStarted || _raceEnded) return;

        _remainingTime -= Time.deltaTime;

        if (_remainingTime <= 0f)
        {
            _remainingTime = 0f;
            _raceEnded = true;
            // connects with Game Over
        }

        UpdateTimerDisplay();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (_raceEnded) return;
        if (Time.time - _lastTriggerTime < _cooldown) return;

        _lastTriggerTime = Time.time;

        // crossing the line starts the timer
        if (!_raceStarted)
        {
            _raceStarted = true;
            UpdateUI();
            return;
        }

        // ¡Finished lap!
        _completedLaps++;
        TriggerCelebration();
        UpdateUI();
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

        if (_finishAudio != null)
        {
            _finishAudio.Play();
        }
    }

    private void UpdateUI()
    {
        if (_lapsText != null)
        {
            _lapsText.text = "Laps: " + _completedLaps;
        }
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
