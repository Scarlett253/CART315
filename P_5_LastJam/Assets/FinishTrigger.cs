using UnityEngine;

public class FinishTrigger : MonoBehaviour
{
    [Header("Effects")]
    [SerializeField] private ParticleSystem[] _confettiEffects;
    [SerializeField] private AudioSource _finishAudio;

    [Header("Settings")]
    [SerializeField] private float _cooldown = 3f; //avoids to activate twice
    private float _lastTriggerTime = -10f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (Time.time - _lastTriggerTime < _cooldown) return;

        _lastTriggerTime = Time.time;

        //Shoot confetti
        foreach (ParticleSystem confetti in _confettiEffects)
        {
            if (confetti != null)
            {
                confetti.Play();
            }
        }

        //Sound effect
        if (_finishAudio != null)
        {
            _finishAudio.Play();
        }
    }
}
