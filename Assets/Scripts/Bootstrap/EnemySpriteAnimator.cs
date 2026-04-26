using UnityEngine;

namespace ShatteredLight.Bootstrap
{
    public class EnemySpriteAnimator : MonoBehaviour
    {
        [SerializeField] private Sprite idle;
        [SerializeField] private Sprite move;
        [SerializeField] private Sprite hit;
        [SerializeField] private float frameTime = 0.2f;

        private SpriteRenderer _renderer;
        private Rigidbody2D _rb;
        private float _timer;
        private bool _showMove;
        private float _hitTimer;

        public void Configure(Sprite idleSprite, Sprite moveSprite, Sprite hitSprite)
        {
            idle = idleSprite;
            move = moveSprite;
            hit = hitSprite;
        }

        public void FlashHit(float seconds = 0.1f)
        {
            _hitTimer = Mathf.Max(_hitTimer, seconds);
        }

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _rb = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            if (_renderer == null) return;

            if (_hitTimer > 0f)
            {
                _hitTimer -= Time.deltaTime;
                if (hit != null) { _renderer.sprite = hit; return; }
            }

            bool moving = _rb != null && Mathf.Abs(_rb.linearVelocity.x) > 0.05f;
            if (!moving)
            {
                _renderer.sprite = idle;
                return;
            }

            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                _timer = frameTime;
                _showMove = !_showMove;
            }
            _renderer.sprite = _showMove && move != null ? move : idle;
        }
    }
}
