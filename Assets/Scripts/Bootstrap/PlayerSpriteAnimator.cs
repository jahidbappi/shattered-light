using UnityEngine;
using ShatteredLight.Player;

namespace ShatteredLight.Bootstrap
{
    /// <summary>
    /// Lightweight sprite-swap animator that drives the player's visuals from the
    /// platformer character pack, so we do not require authored Animator assets.
    /// </summary>
    public class PlayerSpriteAnimator : MonoBehaviour
    {
        [SerializeField] private Sprite stand;
        [SerializeField] private Sprite walk1;
        [SerializeField] private Sprite walk2;
        [SerializeField] private Sprite jump;
        [SerializeField] private Sprite duck;
        [SerializeField] private Sprite hit;
        [SerializeField] private float walkFrameTime = 0.12f;
        [SerializeField] private float sprintFrameTime = 0.08f;

        private SpriteRenderer _renderer;
        private PlayerController _controller;
        private float _frameTimer;
        private int _frameIndex;
        private float _attackHoldTimer;

        public void Configure(Sprite standSprite, Sprite walk1Sprite, Sprite walk2Sprite,
            Sprite jumpSprite, Sprite duckSprite, Sprite hitSprite)
        {
            stand = standSprite;
            walk1 = walk1Sprite;
            walk2 = walk2Sprite;
            jump = jumpSprite;
            duck = duckSprite;
            hit = hitSprite;
        }

        public void FlashAttack(float holdSeconds = 0.12f)
        {
            _attackHoldTimer = Mathf.Max(_attackHoldTimer, holdSeconds);
        }

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _controller = GetComponent<PlayerController>();
        }

        private void Update()
        {
            if (_renderer == null || _controller == null) return;

            if (_attackHoldTimer > 0f)
            {
                _attackHoldTimer -= Time.deltaTime;
                if (hit != null) _renderer.sprite = hit;
                return;
            }

            if (!_controller.IsGrounded)
            {
                if (jump != null) _renderer.sprite = jump;
                else if (stand != null) _renderer.sprite = stand;
                return;
            }

            float absMoveX = Mathf.Abs(_controller.MoveInput.x);
            if (absMoveX < 0.05f)
            {
                if (stand != null) _renderer.sprite = stand;
                _frameTimer = 0f;
                _frameIndex = 0;
                return;
            }

            float frameTime = _controller.IsSprinting ? sprintFrameTime : walkFrameTime;
            _frameTimer -= Time.deltaTime;
            if (_frameTimer <= 0f)
            {
                _frameTimer = frameTime;
                _frameIndex = 1 - _frameIndex;
            }
            _renderer.sprite = _frameIndex == 0 ? (walk1 != null ? walk1 : stand) : (walk2 != null ? walk2 : stand);
        }
    }
}
