using UnityEngine;
using UnityEngine.InputSystem;
using ShatteredLight.Core;

namespace ShatteredLight.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CapsuleCollider2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 8f;
        [SerializeField] private float sprintMultiplier = 1.5f;
        [SerializeField] private float acceleration = 50f;
        [SerializeField] private float deceleration = 50f;
        [SerializeField] private float airAcceleration = 30f;

        [Header("Jump")]
        [SerializeField] private float jumpForce = 14f;
        [SerializeField] private float jumpCutMultiplier = 0.4f;
        [SerializeField] private float coyoteTime = 0.12f;
        [SerializeField] private float jumpBufferTime = 0.15f;
        [SerializeField] private float maxFallSpeed = 20f;
        [SerializeField] private float fallGravityMultiplier = 2.5f;

        [Header("Ground Check")]
        [SerializeField] private Transform groundCheckPoint;
        [SerializeField] private Vector2 groundCheckSize = new Vector2(0.6f, 0.1f);
        [SerializeField] private LayerMask groundLayer;

        [Header("Wall")]
        [SerializeField] private Transform wallCheckPoint;
        [SerializeField] private Vector2 wallCheckSize = new Vector2(0.1f, 0.6f);
        [SerializeField] private float wallSlideSpeed = 2f;
        [SerializeField] private Vector2 wallJumpForce = new Vector2(12f, 14f);
        [SerializeField] private float wallJumpLockTime = 0.15f;

        public Rigidbody2D Rb { get; private set; }
        public bool IsGrounded { get; private set; }
        public bool IsSprinting { get; private set; }
        public bool IsFacingRight { get; private set; } = true;
        public bool IsWallSliding { get; private set; }
        public bool CanMove { get; set; } = true;
        public Vector2 MoveInput { get; private set; }
        public float CurrentSpeed => Rb ? Rb.linearVelocity.magnitude : 0f;

        private float _coyoteTimer;
        private float _jumpBufferTimer;
        private float _wallJumpLockTimer;
        private float _defaultGravityScale;
        private bool _isJumping;
        private bool _isTouchingWall;
        private bool _sprintHeld;

        private InputAction _moveAction;
        private InputAction _jumpAction;
        private InputAction _sprintAction;
        private InputAction _crouchAction;
        private PlayerInput _playerInput;

        private void Awake()
        {
            Rb = GetComponent<Rigidbody2D>();
            _playerInput = GetComponent<PlayerInput>();

            if (_playerInput == null)
                _playerInput = gameObject.AddComponent<PlayerInput>();

            // If layer mask is left unassigned in scene/prefab, default to all layers.
            if (groundLayer.value == 0)
                groundLayer = Physics2D.DefaultRaycastLayers;

            _defaultGravityScale = Rb.gravityScale;

            var capsule = GetComponent<CapsuleCollider2D>();
            float colliderHalfHeight = capsule != null ? capsule.size.y * 0.5f : 0.9f;
            float colliderHalfWidth = capsule != null ? capsule.size.x * 0.5f : 0.3f;
            float colliderBottom = capsule != null ? capsule.offset.y - colliderHalfHeight : -0.9f;
            float colliderSide = capsule != null ? capsule.offset.x + colliderHalfWidth : 0.3f;

            if (groundCheckPoint == null)
            {
                var gc = new GameObject("GroundCheck");
                gc.transform.SetParent(transform);
                gc.transform.localPosition = new Vector3(0, colliderBottom - 0.02f, 0);
                groundCheckPoint = gc.transform;
            }

            if (groundCheckSize.x < 0.1f || groundCheckSize.y < 0.02f)
                groundCheckSize = new Vector2(Mathf.Max(0.4f, colliderHalfWidth * 1.8f), 0.18f);

            if (wallCheckPoint == null)
            {
                var wc = new GameObject("WallCheck");
                wc.transform.SetParent(transform);
                wc.transform.localPosition = new Vector3(colliderSide + 0.05f, 0, 0);
                wallCheckPoint = wc.transform;
            }
        }

        private void Start()
        {
            SetupInput();
        }

        private void SetupInput()
        {
            if (_playerInput != null && _playerInput.actions != null)
            {
                _moveAction = _playerInput.actions["Move"];
                _jumpAction = _playerInput.actions["Jump"];
                _sprintAction = _playerInput.actions["Sprint"];
                _crouchAction = _playerInput.actions["Crouch"];
            }
        }

        private void Update()
        {
            if (!CanMove || GameManager.Instance == null || !GameManager.Instance.IsPlaying)
            {
                MoveInput = Vector2.zero;
                return;
            }

            ReadInput();
            UpdateTimers();
            CheckGround();
            CheckWall();
            HandleJump();
        }

        private void FixedUpdate()
        {
            if (!CanMove) return;
            ApplyMovement();
            ApplyGravityModifiers();
            ClampFallSpeed();
        }

        private void ReadInput()
        {
            if (_moveAction != null)
                MoveInput = _moveAction.ReadValue<Vector2>();

            _sprintHeld = _sprintAction != null && _sprintAction.IsPressed();
            IsSprinting = _sprintHeld && IsGrounded && Mathf.Abs(MoveInput.x) > 0.1f;
        }

        private void UpdateTimers()
        {
            _coyoteTimer -= Time.deltaTime;
            _jumpBufferTimer -= Time.deltaTime;
            _wallJumpLockTimer -= Time.deltaTime;
        }

        private void CheckGround()
        {
            bool wasGrounded = IsGrounded;
            IsGrounded = Physics2D.OverlapBox(groundCheckPoint.position, groundCheckSize, 0f, groundLayer);

            if (IsGrounded)
            {
                _coyoteTimer = coyoteTime;
                if (!wasGrounded)
                    _isJumping = false;
            }
        }

        private void CheckWall()
        {
            _isTouchingWall = Physics2D.OverlapBox(wallCheckPoint.position, wallCheckSize, 0f, groundLayer);
            IsWallSliding = _isTouchingWall && !IsGrounded && Rb.linearVelocity.y < 0 && Mathf.Abs(MoveInput.x) > 0.1f;
        }

        private void HandleJump()
        {
            if (_jumpAction != null && _jumpAction.WasPressedThisFrame())
                _jumpBufferTimer = jumpBufferTime;

            if (_jumpBufferTimer > 0)
            {
                if (_coyoteTimer > 0 && !_isJumping)
                {
                    ExecuteJump();
                }
                else if (IsWallSliding)
                {
                    ExecuteWallJump();
                }
            }

            if (_jumpAction != null && _jumpAction.WasReleasedThisFrame() && _isJumping && Rb.linearVelocity.y > 0)
            {
                Rb.linearVelocity = new Vector2(Rb.linearVelocity.x, Rb.linearVelocity.y * jumpCutMultiplier);
            }
        }

        private void ExecuteJump()
        {
            _isJumping = true;
            _jumpBufferTimer = 0;
            _coyoteTimer = 0;
            Rb.linearVelocity = new Vector2(Rb.linearVelocity.x, jumpForce);
        }

        private void ExecuteWallJump()
        {
            _isJumping = true;
            _jumpBufferTimer = 0;
            _wallJumpLockTimer = wallJumpLockTime;

            float dir = IsFacingRight ? -1f : 1f;
            Rb.linearVelocity = new Vector2(dir * wallJumpForce.x, wallJumpForce.y);
            Flip();
        }

        private void ApplyMovement()
        {
            if (_wallJumpLockTimer > 0) return;

            float targetSpeed = MoveInput.x * moveSpeed;
            if (IsSprinting) targetSpeed *= sprintMultiplier;

            float accelRate = IsGrounded ? acceleration : airAcceleration;
            if (Mathf.Abs(targetSpeed) < 0.01f)
                accelRate = IsGrounded ? deceleration : airAcceleration;

            float speedDiff = targetSpeed - Rb.linearVelocity.x;
            float movement = speedDiff * accelRate * Time.fixedDeltaTime;

            Rb.AddForce(Vector2.right * movement, ForceMode2D.Impulse);

            if (MoveInput.x > 0 && !IsFacingRight) Flip();
            else if (MoveInput.x < 0 && IsFacingRight) Flip();
        }

        private void ApplyGravityModifiers()
        {
            if (IsWallSliding)
            {
                Rb.linearVelocity = new Vector2(Rb.linearVelocity.x, Mathf.Max(Rb.linearVelocity.y, -wallSlideSpeed));
                Rb.gravityScale = 0;
            }
            else if (Rb.linearVelocity.y < 0)
            {
                Rb.gravityScale = _defaultGravityScale * fallGravityMultiplier;
            }
            else
            {
                Rb.gravityScale = _defaultGravityScale;
            }
        }

        private void ClampFallSpeed()
        {
            if (Rb.linearVelocity.y < -maxFallSpeed)
                Rb.linearVelocity = new Vector2(Rb.linearVelocity.x, -maxFallSpeed);
        }

        private void Flip()
        {
            IsFacingRight = !IsFacingRight;
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;

            if (wallCheckPoint != null)
            {
                Vector3 wPos = wallCheckPoint.localPosition;
                wPos.x *= -1;
                wallCheckPoint.localPosition = wPos;
            }
        }

        public void SetMovementEnabled(bool enabled)
        {
            CanMove = enabled;
            if (!enabled)
            {
                MoveInput = Vector2.zero;
                Rb.linearVelocity = new Vector2(0, Rb.linearVelocity.y);
            }
        }

        public void ApplyKnockback(Vector2 force)
        {
            Rb.linearVelocity = Vector2.zero;
            Rb.AddForce(force, ForceMode2D.Impulse);
        }

        private void OnDrawGizmosSelected()
        {
            if (groundCheckPoint != null)
            {
                Gizmos.color = IsGrounded ? Color.green : Color.red;
                Gizmos.DrawWireCube(groundCheckPoint.position, groundCheckSize);
            }
            if (wallCheckPoint != null)
            {
                Gizmos.color = _isTouchingWall ? Color.blue : Color.yellow;
                Gizmos.DrawWireCube(wallCheckPoint.position, wallCheckSize);
            }
        }
    }
}
