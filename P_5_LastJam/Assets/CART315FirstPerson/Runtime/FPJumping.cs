using UnityEngine;

namespace Cart315.FirstPerson
{
    [RequireComponent(typeof(FPController))]
    public class FPJumping : MonoBehaviour
    {
        [Header("Jumping")]

        [Tooltip("Normal single-tap jump height")]
        [SerializeField, Min(0)] private float _jumpHeight = 1.2f;

        [Tooltip("Higher jump height when double-tapping jump")]
        [SerializeField, Min(0)] private float _highJumpHeight = 3.0f;

        [Tooltip("Max seconds between two taps to count as a double-tap")]
        [SerializeField, Range(0.1f, 0.5f)] private float _doubleTapWindow = 0.25f;

        [Tooltip("Jump buffer time to forgive bad timing jump attempts. A jump pressed this many seconds before landing still happens")]
        [SerializeField][Range(0, 0.2f)] private float _jumpBufferTime = 0.15f;

        [Tooltip("Jump grace time to allow jumping even after not being grounded")]
        [SerializeField] private float _jumpGroundGraceTime = 0.2f;

        private FPController _player;
        private FPInputManager _input;
        private bool _tryingToJump;
        private float _lastJumpPressTime = float.NegativeInfinity;     // Not 0, otherwise the buffer would trigger a jump right at the start
        private float _lastGroundedTime = float.NegativeInfinity;

        private float _lastTapTime = float.NegativeInfinity;
        private bool _usedDoubleJump = false;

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

        /// <summary>
        /// Resets _lastGroundedTime
        /// This method is invoked at OnGroundStateChange in UpdateGround() of the FPController.cs
        /// </summary>
        /// <param name="isGrounded"></param>
        private void OnGroundStateChange(bool isGrounded)
        {
            if (!isGrounded)
            {
                _lastGroundedTime = Time.time;
            }
            else
            {
                _usedDoubleJump = false;
            }
        }

        /// <summary>
        /// This method is invoked at FPInputManager in OnJump() of the FPInputManager.cs
        /// </summary>
        private void OnJump()
        {
            // Check if this press happened quickly after the previous tap
            bool isDoubleTap = (Time.time - _lastTapTime) <= _doubleTapWindow;
            _lastJumpPressTime = Time.time;

            // If already in the air from the first tap and double tapped quickly = boos to high jump
            if (isDoubleTap && _player.IsJumping && !_usedDoubleJump && !_player.IsOnSlope)
            {
                _player.Velocity.y = Mathf.Sqrt(-2f * Physics.gravity.y * _player.GravityMultiplier * _highJumpHeight);
                _usedDoubleJump = true;
                _tryingToJump = false;
                return;
            }

            _tryingToJump = true;
            _lastJumpPressTime = Time.time;
        }

        /// <summary>
        /// Handles jump logic
        /// This method is invoked at OnBeforeMove in UpdateMovement() of the FPController.cs
        /// </summary>
        private void PrepareForJump()
        {
            if (!_input.HasControl)
            {
                _lastJumpPressTime = float.NegativeInfinity;
                _tryingToJump = false;
                return;
            }
            // If player is sliding then don't proceed with jump preparation calculations
            // (doesn't require jump to be held, so a jump tapped just before landing can still happen through the jump buffer)
            if (_player.IsSliding)
            {
                _tryingToJump = false;
                return;
            }

            // Resets IsJumping if player is grounded
            if (_player.IsGrounded)
            {
                _player.IsJumping = false;
                _usedDoubleJump = false;
            }

            // Checks if player was trying to jump during the jump buffer time
            bool wasTryingToJump = Time.time - _lastJumpPressTime < _jumpBufferTime;
            // Checks if player was grounded the last _jumpGroundGraceTime 
            // (allows the player to jump even for a short time after not being grounded)
            bool wasGrounded = Time.time - _lastGroundedTime < _jumpGroundGraceTime;

            bool isOrWasTryingToJump = _tryingToJump || (wasTryingToJump && _player.IsGrounded);
            bool isOrWasGrounded = _player.IsGrounded || wasGrounded;

            // If player isn't on a slope and not already jumping and is or was grounded and trying to jump
            // Sets his vertical velocity to perform the jump (set, not add, so a coyote time jump while already falling is not weaker)
            if (!_player.IsOnSlope && !_player.IsJumping && isOrWasTryingToJump && isOrWasGrounded)
            {
                _player.Velocity.y = Mathf.Sqrt(-2f * Physics.gravity.y * _player.GravityMultiplier * _jumpHeight);
                _player.IsJumping = true;
                _lastJumpPressTime = float.NegativeInfinity;      // Consume the buffered press so it can't trigger a second jump
            }
            _tryingToJump = false;
        }
    }
}

