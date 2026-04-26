using UnityEngine;

namespace ShatteredLight.Timeline
{
    public class MemoryIllusionPlatform : MonoBehaviour
    {
        [SerializeField] private float visibleRange = 5f;
        [SerializeField] private float fadeSpeed = 3f;
        [SerializeField] private bool invertLogic;

        private SpriteRenderer _renderer;
        private Collider2D _collider;
        private Transform _player;
        private float _currentAlpha;

        private void Start()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _collider = GetComponent<Collider2D>();
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) _player = playerObj.transform;
        }

        private void Update()
        {
            if (_player == null) return;

            float dist = Vector2.Distance(transform.position, _player.position);
            bool shouldBeVisible = invertLogic ? dist > visibleRange : dist <= visibleRange;

            float targetAlpha = shouldBeVisible ? 1f : 0f;
            _currentAlpha = Mathf.MoveTowards(_currentAlpha, targetAlpha, fadeSpeed * Time.deltaTime);

            if (_renderer != null)
                _renderer.color = new Color(_renderer.color.r, _renderer.color.g, _renderer.color.b, _currentAlpha);

            if (_collider != null)
                _collider.enabled = _currentAlpha > 0.5f;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = invertLogic ? Color.red : Color.green;
            Gizmos.DrawWireSphere(transform.position, visibleRange);
        }
    }
}
