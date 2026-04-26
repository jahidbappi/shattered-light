using UnityEngine;

namespace ShatteredLight.CameraSystem
{
    [DefaultExecutionOrder(-200)]
    public class CameraFollow : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;
        [SerializeField] private float smoothSpeed = 8f;
        [SerializeField] private Vector3 offset = new Vector3(0, 1, -10);

        [Header("Look Ahead")]
        [SerializeField] private float lookAheadDistance = 2f;
        [SerializeField] private float lookAheadSmooth = 5f;

        [Header("Dead Zone")]
        [SerializeField] private Vector2 deadZone = new Vector2(0.5f, 0.3f);

        [Header("Bounds")]
        [SerializeField] private bool useBounds;
        [SerializeField] private Vector2 boundsMin;
        [SerializeField] private Vector2 boundsMax;

        private Vector3 _currentLookAhead;
        private Vector3 _targetLookAhead;
        private float _lastTargetX;
        private bool _cinematicMode;
        private Vector3 _cinematicTarget;
        private Camera _mainCam;

        private void Awake()
        {
            _mainCam = GetComponent<Camera>();
            if (_mainCam == null) _mainCam = Camera.main;
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            if (target != null)
            {
                transform.position = target.position + offset;
                _lastTargetX = target.position.x;
            }
        }

        public void EnableCinematicMode(Vector3 position)
        {
            _cinematicMode = true;
            _cinematicTarget = position;
            _cinematicTarget.z = offset.z;
        }

        public void DisableCinematicMode()
        {
            _cinematicMode = false;
        }

        public void SetBounds(Vector2 min, Vector2 max)
        {
            useBounds = true;
            boundsMin = min;
            boundsMax = max;
        }

        public void ClearBounds()
        {
            useBounds = false;
        }

        private void LateUpdate()
        {
            if (_cinematicMode)
            {
                Vector3 p = Vector3.Lerp(transform.position, _cinematicTarget, smoothSpeed * Time.deltaTime);
                p += CameraShake.Instance != null ? CameraShake.Instance.GetOffset() : Vector3.zero;
                transform.position = p;
                return;
            }

            if (target == null) return;

            float moveDir = Mathf.Sign(target.position.x - _lastTargetX);
            if (Mathf.Abs(target.position.x - _lastTargetX) > 0.01f)
                _targetLookAhead = Vector3.right * moveDir * lookAheadDistance;

            _currentLookAhead = Vector3.Lerp(_currentLookAhead, _targetLookAhead, lookAheadSmooth * Time.deltaTime);

            Vector3 desiredPos = target.position + offset + _currentLookAhead;

            float smoothT = 1f - Mathf.Exp(-smoothSpeed * Time.deltaTime);
            Vector3 smoothed = Vector3.Lerp(transform.position, desiredPos, smoothT);

            if (useBounds && _mainCam != null)
            {
                float camHalfH = _mainCam.orthographicSize;
                float camHalfW = camHalfH * _mainCam.aspect;
                smoothed.x = Mathf.Clamp(smoothed.x, boundsMin.x + camHalfW, boundsMax.x - camHalfW);
                smoothed.y = Mathf.Clamp(smoothed.y, boundsMin.y + camHalfH, boundsMax.y - camHalfH);
            }

            smoothed += CameraShake.Instance != null ? CameraShake.Instance.GetOffset() : Vector3.zero;
            transform.position = smoothed;
            _lastTargetX = target.position.x;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Vector3 center = Application.isPlaying ? transform.position : (target != null ? target.position + offset : transform.position);
            Gizmos.DrawWireCube(center, new Vector3(deadZone.x * 2, deadZone.y * 2, 0));

            if (useBounds)
            {
                Gizmos.color = Color.yellow;
                Vector3 bCenter = new Vector3((boundsMin.x + boundsMax.x) / 2, (boundsMin.y + boundsMax.y) / 2, 0);
                Vector3 bSize = new Vector3(boundsMax.x - boundsMin.x, boundsMax.y - boundsMin.y, 0);
                Gizmos.DrawWireCube(bCenter, bSize);
            }
        }
    }
}
