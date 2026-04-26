using UnityEngine;

namespace ShatteredLight.Timeline
{
    public class StealthZone : MonoBehaviour
    {
        [SerializeField] private float detectionRadius = 6f;
        [SerializeField] private float patrolSpeed = 2f;
        [SerializeField] private Transform[] patrolPoints;
        [SerializeField] private LayerMask playerLayer;
        [SerializeField] private float alertDuration = 3f;
        [SerializeField] private float chaseDamage = 30f;

        [Header("Visual")]
        [SerializeField] private SpriteRenderer detectionCone;
        [SerializeField] private Color normalColor = new Color(0.5f, 0.5f, 0, 0.2f);
        [SerializeField] private Color alertColor = new Color(1, 0, 0, 0.3f);

        private int _patrolIndex;
        private bool _isAlert;
        private float _alertTimer;
        private Transform _player;

        private void Start()
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) _player = playerObj.transform;
        }

        private void Update()
        {
            if (_isAlert)
            {
                _alertTimer -= Time.deltaTime;
                if (_alertTimer <= 0) _isAlert = false;
                ChasePlayer();
            }
            else
            {
                Patrol();
                CheckForPlayer();
            }

            UpdateVisual();
        }

        private void Patrol()
        {
            if (patrolPoints == null || patrolPoints.Length == 0) return;

            var target = patrolPoints[_patrolIndex];
            float dist = Vector2.Distance(transform.position, target.position);

            if (dist < 0.3f)
                _patrolIndex = (_patrolIndex + 1) % patrolPoints.Length;

            Vector2 dir = (target.position - transform.position).normalized;
            transform.Translate(dir * patrolSpeed * Time.deltaTime);
        }

        private void CheckForPlayer()
        {
            if (_player == null) return;

            float dist = Vector2.Distance(transform.position, _player.position);
            if (dist <= detectionRadius)
            {
                RaycastHit2D hit = Physics2D.Raycast(transform.position, (_player.position - transform.position).normalized, detectionRadius, playerLayer);
                if (hit.collider != null && hit.collider.CompareTag("Player"))
                {
                    _isAlert = true;
                    _alertTimer = alertDuration;
                }
            }
        }

        private void ChasePlayer()
        {
            if (_player == null) return;

            Vector2 dir = (_player.position - transform.position).normalized;
            transform.Translate(dir * patrolSpeed * 2.5f * Time.deltaTime);
        }

        private void UpdateVisual()
        {
            if (detectionCone != null)
                detectionCone.color = _isAlert ? alertColor : normalColor;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRadius);
        }
    }
}
