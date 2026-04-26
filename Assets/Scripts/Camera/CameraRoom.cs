using UnityEngine;

namespace ShatteredLight.CameraSystem
{
    public class CameraRoom : MonoBehaviour
    {
        [SerializeField] private Vector2 roomMin;
        [SerializeField] private Vector2 roomMax;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            var camFollow = FindAnyObjectByType<CameraFollow>();
            if (camFollow != null)
                camFollow.SetBounds(roomMin, roomMax);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            var camFollow = FindAnyObjectByType<CameraFollow>();
            if (camFollow != null)
                camFollow.ClearBounds();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0, 1, 1, 0.2f);
            Vector3 center = new Vector3((roomMin.x + roomMax.x) / 2, (roomMin.y + roomMax.y) / 2, 0);
            Vector3 size = new Vector3(roomMax.x - roomMin.x, roomMax.y - roomMin.y, 0);
            Gizmos.DrawCube(center, size);
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(center, size);
        }
    }
}
