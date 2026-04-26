using UnityEngine;
using ShatteredLight.UI;

namespace ShatteredLight.NPC
{
    public class NPCController : MonoBehaviour
    {
        [Header("NPC Info")]
        [SerializeField] private string npcName;
        [SerializeField] private Sprite portrait;
        [SerializeField] private float interactRange = 2f;

        [Header("Visual")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private bool facePlayer = true;
        [SerializeField] private GameObject interactIndicator;

        private Transform _player;
        private bool _playerInRange;
        private HUDController _hud;

        private void Start()
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) _player = playerObj.transform;
            _hud = FindAnyObjectByType<HUDController>();

            if (interactIndicator != null)
                interactIndicator.SetActive(false);
        }

        private void Update()
        {
            if (_player == null) return;

            float dist = Vector2.Distance(transform.position, _player.position);
            bool wasInRange = _playerInRange;
            _playerInRange = dist <= interactRange;

            if (_playerInRange && !wasInRange)
                OnPlayerEnterRange();
            else if (!_playerInRange && wasInRange)
                OnPlayerExitRange();

            if (facePlayer && _playerInRange)
            {
                bool shouldFaceRight = _player.position.x > transform.position.x;
                Vector3 scale = transform.localScale;
                scale.x = Mathf.Abs(scale.x) * (shouldFaceRight ? 1 : -1);
                transform.localScale = scale;
            }
        }

        private void OnPlayerEnterRange()
        {
            if (interactIndicator != null)
                interactIndicator.SetActive(true);
            _hud?.ShowInteractPrompt("E");
        }

        private void OnPlayerExitRange()
        {
            if (interactIndicator != null)
                interactIndicator.SetActive(false);
            _hud?.HideInteractPrompt();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, interactRange);
        }
    }
}
