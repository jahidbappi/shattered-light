using UnityEngine;
using ShatteredLight.Core;
using ShatteredLight.Player;

namespace ShatteredLight.Progression
{
    public class Checkpoint : MonoBehaviour
    {
        [SerializeField] private bool healOnActivate = true;
        [SerializeField] private float healPercent = 0.5f;
        [SerializeField] private ParticleSystem activationParticles;
        [SerializeField] private SpriteRenderer pillarRenderer;
        [SerializeField] private Color activeColor = new Color(0.83f, 0.66f, 0.29f);
        [SerializeField] private Color inactiveColor = new Color(0.3f, 0.3f, 0.4f);

        private bool _isActivated;
        public static Vector3 LastCheckpointPosition { get; private set; }
        public static string LastCheckpointScene { get; private set; }

        private void Start()
        {
            if (pillarRenderer != null)
                pillarRenderer.color = inactiveColor;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player") || _isActivated) return;

            Activate(other.gameObject);
        }

        private void Activate(GameObject player)
        {
            _isActivated = true;
            LastCheckpointPosition = transform.position;
            LastCheckpointScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

            if (pillarRenderer != null)
                pillarRenderer.color = activeColor;

            if (activationParticles != null)
                activationParticles.Play();

            if (healOnActivate)
            {
                var stats = player.GetComponent<PlayerStats>();
                if (stats != null)
                    stats.Heal(stats.MaxHP * healPercent);
            }

            SaveSystem.Instance?.SaveCheckpoint(transform.position, LastCheckpointScene);
            EventBus.Publish(new CheckpointReachedEvent { Position = transform.position, SceneName = LastCheckpointScene });
        }
    }
}
