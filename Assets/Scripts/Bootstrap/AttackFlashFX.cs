using UnityEngine;
using UnityEngine.InputSystem;
using ShatteredLight.Combat;
using ShatteredLight.Player;

namespace ShatteredLight.Bootstrap
{
    /// <summary>
    /// Draws a brief arc/slash sprite in front of the player whenever Attack is pressed,
    /// giving visible feedback without requiring authored Animator assets.
    /// </summary>
    public class AttackFlashFX : MonoBehaviour
    {
        [SerializeField] private Sprite slashSprite;
        [SerializeField] private float lifetime = 0.12f;
        [SerializeField] private float forwardOffset = 0.9f;
        [SerializeField] private float size = 1.2f;
        [SerializeField] private Color color = new Color(1f, 0.95f, 0.6f, 0.9f);

        private PlayerController _controller;
        private PlayerSpriteAnimator _animator;
        private InputAction _attackAction;
        private GameObject _slashObj;
        private SpriteRenderer _slashRenderer;
        private float _slashTimer;

        public void Configure(Sprite sprite)
        {
            slashSprite = sprite;
        }

        private void Awake()
        {
            _controller = GetComponent<PlayerController>();
            _animator = GetComponent<PlayerSpriteAnimator>();
        }

        private void Start()
        {
            var playerInput = GetComponent<PlayerInput>();
            if (playerInput != null && playerInput.actions != null)
                _attackAction = playerInput.actions["Attack"];

            _slashObj = new GameObject("AttackSlash");
            _slashObj.transform.SetParent(transform);
            _slashObj.transform.localPosition = new Vector3(forwardOffset, 0f, 0f);
            _slashRenderer = _slashObj.AddComponent<SpriteRenderer>();
            _slashRenderer.sprite = slashSprite;
            _slashRenderer.sortingOrder = 15;
            _slashRenderer.color = color;
            float scale = slashSprite != null ? size / Mathf.Max(0.01f, slashSprite.bounds.size.x) : size;
            _slashObj.transform.localScale = new Vector3(scale, scale, 1f);
            _slashObj.SetActive(false);
        }

        private void Update()
        {
            if (_attackAction != null && _attackAction.WasPressedThisFrame())
                Fire();

            if (_slashTimer > 0f)
            {
                _slashTimer -= Time.deltaTime;
                float alpha = Mathf.Clamp01(_slashTimer / lifetime);
                Color c = color;
                c.a *= alpha;
                _slashRenderer.color = c;
                if (_slashTimer <= 0f)
                    _slashObj.SetActive(false);
            }
        }

        private void Fire()
        {
            if (_slashObj == null || _slashRenderer == null) return;

            bool facingRight = _controller == null || _controller.IsFacingRight;
            float dir = facingRight ? 1f : -1f;
            Vector3 local = _slashObj.transform.localPosition;
            local.x = Mathf.Abs(forwardOffset) * dir;
            _slashObj.transform.localPosition = local;
            Vector3 scale = _slashObj.transform.localScale;
            scale.x = Mathf.Abs(scale.x) * dir;
            _slashObj.transform.localScale = scale;

            _slashObj.SetActive(true);
            _slashTimer = lifetime;
            _animator?.FlashAttack(0.1f);
        }
    }
}
