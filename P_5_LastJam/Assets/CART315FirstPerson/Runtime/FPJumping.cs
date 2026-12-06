using UnityEngine;

namespace Cart315.FirstPerson
{
    [RequireComponent(typeof(FPController))]
    public class FPJumping : MonoBehaviour
    {
        [Header("Jumping")]
        [Tooltip("Altura del primer salto (en el suelo)")]
        [SerializeField, Min(0)] private float _jumpHeight = 1.2f;

        [Tooltip("Altura del segundo salto (en el aire)")]
        [SerializeField, Min(0)] private float _highJumpHeight = 3.0f;

        [Tooltip("Jump buffer time to forgive bad timing jump attempts.")]
        [SerializeField, Range(0, 0.2f)] private float _jumpBufferTime = 0.15f;

        [Tooltip("Jump grace time to allow jumping even after not being grounded")]
        [SerializeField] private float _jumpGroundGraceTime = 0.2f;

        private FPController _player;
        private FPInputManager _input;
        private bool _tryingToJump;
        private float _lastJumpPressTime = float.NegativeInfinity;
        private float _lastGroundedTime = float.NegativeInfinity;

        private bool _usedDoubleJump = false;
        private bool _hasLeftGround = false;

        private void Awake()
        {
            _player = GetComponent<FPController>();
            _input = GetComponent<FPInputManager>();
        }

        private void OnEnable()
        {
            _player.OnBeforeMove += PrepareForJump;
            _input.OnJumpPressed += OnJump;
            _player.OnGroundStateChange += OnGroundStateChange;
        }

        private void OnDisable()
        {
            _player.OnBeforeMove -= PrepareForJump;
            _input.OnJumpPressed -= OnJump;
            _player.OnGroundStateChange -= OnGroundStateChange;
            _lastGroundedTime = float.NegativeInfinity;
            _lastJumpPressTime = float.NegativeInfinity;
            _tryingToJump = false;
        }

        private void OnGroundStateChange(bool isGrounded)
        {
            if (!isGrounded)
            {
                _lastGroundedTime = Time.time;
                _hasLeftGround = true;
            }
            else
            {
                _usedDoubleJump = false;
                _hasLeftGround = false;
            }
        }

        private void OnJump()
        {
            if (!_input.HasControl) return;

            _tryingToJump = true;
            _lastJumpPressTime = Time.time;
        }

        private void PrepareForJump()
        {
            if (!_input.HasControl)
            {
                _lastJumpPressTime = float.NegativeInfinity;
                _tryingToJump = false;
                return;
            }

            if (_player.IsSliding)
            {
                _tryingToJump = false;
                return;
            }

            // Solo reinicia cuando realmente toca el suelo y ya no va subiendo
            if (_player.IsGrounded && _player.Velocity.y <= 0.1f)
            {
                _player.IsJumping = false;
                _usedDoubleJump = false;
                _hasLeftGround = false;
            }

            bool wasTryingToJump = Time.time - _lastJumpPressTime < _jumpBufferTime;
            bool wasGrounded = Time.time - _lastGroundedTime < _jumpGroundGraceTime;

            bool isOrWasTryingToJump = _tryingToJump || (wasTryingToJump && _player.IsGrounded);
            bool isOrWasGrounded = _player.IsGrounded || wasGrounded;

            // 1. PRIMER SALTO (en el suelo)
            if (!_player.IsOnSlope && !_player.IsJumping && isOrWasTryingToJump && isOrWasGrounded)
            {
                _player.Velocity.y = Mathf.Sqrt(-2f * Physics.gravity.y * _player.GravityMultiplier * _jumpHeight);
                _player.IsJumping = true;
                _lastJumpPressTime = float.NegativeInfinity;
                _tryingToJump = false;
                return;
            }

            // 2. SEGUNDO SALTO EN EL AIRE (tap en el aire = salto más alto)
            if (_tryingToJump && !_player.IsGrounded && (_player.IsJumping || _hasLeftGround) && !_usedDoubleJump && !_player.IsOnSlope)
            {
                _player.Velocity.y = Mathf.Sqrt(-2f * Physics.gravity.y * _player.GravityMultiplier * _highJumpHeight);
                _player.IsJumping = true;
                _usedDoubleJump = true;
                _lastJumpPressTime = float.NegativeInfinity;
            }

            _tryingToJump = false;
        }
    }
}


