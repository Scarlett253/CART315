using UnityEngine;
using UnityEngine.UI;

namespace Cart315.FirstPerson
{
    [RequireComponent(typeof(FPController))]
    public class FPSprinting : MonoBehaviour
    {
        [Header("Sprinting")]
        [SerializeField, Range(1, 5)] private float _speedMultiplier = 2.2f;

        [Header("Stamina Settings")]
        [SerializeField] private float _sprintDuration = 8f; //seconds to empty
        [SerializeField] private float _rechargeDuration = 20f; //Seconds to refill
        [SerializeField] private Slider _energyBar; //Drag UI slider here

        [Header("Camera FOV Rush")]
        [SerializeField] private Camera _playerCamera;
        [SerializeField] private float _sprintFOV = 85f;
        [SerializeField] private float _defaultFOV = 70f;
        [SerializeField] private float _fovSmoothSpeed = 8f;

        private FPController _player;
        private FPInputManager _input;
        private float _currentStamina = 1f; // 1 = 100% full, 0 = empty
        private bool _isExhausted = false;

        private void Awake()
        {
            _player = GetComponent<FPController>();
            _input = GetComponent<FPInputManager>();

            // Automatically grab your camera's starting FOV if assigned
            if (_playerCamera != null)
            {
                _defaultFOV = _playerCamera.fieldOfView;
            }
        }

        private void OnEnable() => _player.OnBeforeMove += PrepareForSprint;

        private void OnDisable() => _player.OnBeforeMove -= PrepareForSprint;

        private void Update()
        {
            bool wantsToSprint = _input.SprintInput && _input.MovementInput.y > 0.1f && !_player.IsJumping;
            bool isActivelySprinting = wantsToSprint && !_isExhausted && _currentStamina > 0f;

            if (isActivelySprinting)
            {
                // Drain 8sec
                _currentStamina -= Time.deltaTime / _sprintDuration;
                if (_currentStamina <= 0f)
                {
                    _currentStamina = 0f;
                    _isExhausted = true; //Locks sprint until recharged
                }
            }
            else
            {
                //Recharge over 20 seconds
                _currentStamina += Time.deltaTime / _rechargeDuration;
                if (_currentStamina >= 1f)
                {
                    _currentStamina = 1f;
                    _isExhausted = false;
                }
            }

            if (_energyBar != null)
            {
                _energyBar.value = _currentStamina;
            }

            // Smoothly zoom camera FOV when sprinting
            if (_playerCamera != null)
            {
                float targetFOV = isActivelySprinting ? _sprintFOV : _defaultFOV;
                _playerCamera.fieldOfView = Mathf.Lerp(_playerCamera.fieldOfView, targetFOV, Time.deltaTime * _fovSmoothSpeed);
            }
        }

        private void PrepareForSprint()
        {
            if (!_input.SprintInput || _player.IsJumping || _isExhausted || _currentStamina <= 0f) return;
            // Compute how much the player wants to move in the forward direction (1 = forward, 0 = sideways, -1 = backward)
            // Uses the input instead of the velocity, which also contains the vertical velocity and is near zero when starting to move
            // Compute stamina and exhausted
            float forwardMovementFactor = Mathf.Clamp01(_input.MovementInput.normalized.y);
            float multiplier = Mathf.Lerp(1f, _speedMultiplier, forwardMovementFactor);
            _player.MovementSpeedMultiplier *= multiplier;
        }
    }
}

