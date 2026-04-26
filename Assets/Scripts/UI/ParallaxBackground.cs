using UnityEngine;

namespace ShatteredLight.UI
{
    public class ParallaxBackground : MonoBehaviour
    {
        [System.Serializable]
        public class ParallaxLayer
        {
            public Transform layerTransform;
            public float speedMultiplier = 1f;
            public bool autoScroll;
            public float autoScrollSpeed = 0.5f;
        }

        [SerializeField] private ParallaxLayer[] layers;
        [SerializeField] private bool followCamera = true;
        [SerializeField] private bool infiniteScrolling;

        private Vector3 _lastCameraPos;
        private Camera _cam;

        private void Start()
        {
            _cam = Camera.main;
            if (_cam != null)
                _lastCameraPos = _cam.transform.position;
        }

        private void LateUpdate()
        {
            if (layers == null) return;

            Vector3 cameraDelta = Vector3.zero;
            if (followCamera && _cam != null)
            {
                cameraDelta = _cam.transform.position - _lastCameraPos;
                _lastCameraPos = _cam.transform.position;
            }

            foreach (var layer in layers)
            {
                if (layer.layerTransform == null) continue;

                Vector3 movement = Vector3.zero;

                if (followCamera)
                    movement += cameraDelta * layer.speedMultiplier;

                if (layer.autoScroll)
                    movement += Vector3.left * layer.autoScrollSpeed * Time.deltaTime;

                layer.layerTransform.position += movement;
            }
        }
    }
}
