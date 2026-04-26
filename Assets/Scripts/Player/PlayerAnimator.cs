using UnityEngine;

namespace ShatteredLight.Player
{
    [RequireComponent(typeof(Animator))]
    public class PlayerAnimator : MonoBehaviour
    {
        private static readonly int AnimSpeed = Animator.StringToHash("Speed");
        private static readonly int AnimYVelocity = Animator.StringToHash("YVelocity");
        private static readonly int AnimIsGrounded = Animator.StringToHash("IsGrounded");
        private static readonly int AnimIsJumping = Animator.StringToHash("IsJumping");
        private static readonly int AnimIsFalling = Animator.StringToHash("IsFalling");
        private static readonly int AnimIsSprinting = Animator.StringToHash("IsSprinting");
        private static readonly int AnimIsWallSliding = Animator.StringToHash("IsWallSliding");
        private static readonly int AnimAttack = Animator.StringToHash("Attack");
        private static readonly int AnimAttackIndex = Animator.StringToHash("AttackIndex");
        private static readonly int AnimHurt = Animator.StringToHash("Hurt");
        private static readonly int AnimDie = Animator.StringToHash("Die");
        private static readonly int AnimDash = Animator.StringToHash("Dash");

        private Animator _animator;
        private PlayerController _controller;
        private SpriteRenderer _spriteRenderer;

        [Header("VFX")]
        [SerializeField] private GameObject jumpDustPrefab;
        [SerializeField] private GameObject landDustPrefab;
        [SerializeField] private GameObject runDustPrefab;
        [SerializeField] private Transform feetPosition;

        private bool _wasGrounded;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _controller = GetComponentInParent<PlayerController>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (_controller == null || _controller.Rb == null) return;

            _animator.SetFloat(AnimSpeed, Mathf.Abs(_controller.MoveInput.x));
            _animator.SetFloat(AnimYVelocity, _controller.Rb.linearVelocity.y);
            _animator.SetBool(AnimIsGrounded, _controller.IsGrounded);
            _animator.SetBool(AnimIsJumping, !_controller.IsGrounded && _controller.Rb.linearVelocity.y > 0.1f);
            _animator.SetBool(AnimIsFalling, !_controller.IsGrounded && _controller.Rb.linearVelocity.y < -0.1f);
            _animator.SetBool(AnimIsSprinting, _controller.IsSprinting);
            _animator.SetBool(AnimIsWallSliding, _controller.IsWallSliding);

            HandleLandingVFX();
        }

        private void HandleLandingVFX()
        {
            if (_controller.IsGrounded && !_wasGrounded)
                SpawnVFX(landDustPrefab);

            _wasGrounded = _controller.IsGrounded;
        }

        public void PlayAttack(int comboIndex)
        {
            _animator.SetInteger(AnimAttackIndex, comboIndex);
            _animator.SetTrigger(AnimAttack);
        }

        public void PlayHurt()
        {
            _animator.SetTrigger(AnimHurt);
        }

        public void PlayDeath()
        {
            _animator.SetTrigger(AnimDie);
        }

        public void PlayDash()
        {
            _animator.SetTrigger(AnimDash);
        }

        public void FlashWhite(float duration)
        {
            if (_spriteRenderer != null)
                StartCoroutine(FlashRoutine(duration));
        }

        private System.Collections.IEnumerator FlashRoutine(float duration)
        {
            _spriteRenderer.color = Color.white;
            float originalAlpha = _spriteRenderer.color.a;
            _spriteRenderer.material.SetFloat("_FlashAmount", 1f);
            yield return new WaitForSeconds(duration);
            _spriteRenderer.material.SetFloat("_FlashAmount", 0f);
        }

        private void SpawnVFX(GameObject prefab)
        {
            if (prefab == null) return;
            Vector3 pos = feetPosition != null ? feetPosition.position : transform.position;
            Instantiate(prefab, pos, Quaternion.identity);
        }

        // Called by animation events
        public void OnAttackHitFrame() { }
        public void OnAttackEnd() { }
        public void OnFootstep() { }
    }
}
