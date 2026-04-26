using System.Collections;
using UnityEngine;
using ShatteredLight.Core;

namespace ShatteredLight.Progression
{
    public class MemoryFragment : MonoBehaviour
    {
        [Header("Fragment Info")]
        [SerializeField] private string fragmentID;
        [SerializeField] private string title = "Memory Fragment";
        [SerializeField] private int levelIndex;

        [TextArea(3, 6)]
        [SerializeField] private string loreText;

        [Header("Visual")]
        [SerializeField] private SpriteRenderer glowRenderer;
        [SerializeField] private ParticleSystem glowParticles;
        [SerializeField] private float bobAmplitude = 0.3f;
        [SerializeField] private float bobSpeed = 2f;
        [SerializeField] private float rotateSpeed = 30f;
        [SerializeField] private Color glowColor = new Color(0.83f, 0.66f, 0.29f, 0.6f);

        [Header("Pickup")]
        [SerializeField] private float pickupRadius = 1.5f;
        [SerializeField] private AudioClip pickupSFX;

        private Vector3 _startPos;
        private bool _collected;

        private void Start()
        {
            _startPos = transform.position;

            if (SaveSystem.Instance != null && SaveSystem.Instance.HasCollectedFragment(fragmentID))
            {
                _collected = true;
                gameObject.SetActive(false);
                return;
            }

            if (glowParticles != null)
                glowParticles.Play();
        }

        private void Update()
        {
            if (_collected) return;

            float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
            transform.position = _startPos + Vector3.up * bob;
            transform.Rotate(0, 0, rotateSpeed * Time.deltaTime);

            if (glowRenderer != null)
            {
                float pulse = 0.4f + Mathf.PingPong(Time.time * 1.5f, 0.4f);
                glowRenderer.color = new Color(glowColor.r, glowColor.g, glowColor.b, pulse);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_collected || !other.CompareTag("Player")) return;
            StartCoroutine(CollectRoutine());
        }

        private IEnumerator CollectRoutine()
        {
            _collected = true;

            SaveSystem.Instance?.CollectMemoryFragment(fragmentID);

            int totalCollected = SaveSystem.Instance?.CurrentSave?.collectedMemoryFragments.Count ?? 0;
            int totalInLevel = FindObjectsByType<MemoryFragment>(FindObjectsSortMode.None).Length;

            EventBus.Publish(new MemoryFragmentCollectedEvent
            {
                FragmentID = fragmentID,
                TotalCollected = totalCollected,
                TotalInLevel = totalInLevel
            });

            if (pickupSFX != null)
            {
                var audioSource = GetComponent<AudioSource>();
                if (audioSource != null) audioSource.PlayOneShot(pickupSFX);
            }

            if (glowParticles != null)
            {
                var emission = glowParticles.emission;
                emission.rateOverTime = 50f;
            }

            float elapsed = 0;
            Vector3 startScale = transform.localScale;
            while (elapsed < 0.5f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / 0.5f;
                transform.localScale = Vector3.Lerp(startScale, startScale * 1.5f, t);

                if (glowRenderer != null)
                    glowRenderer.color = new Color(1, 1, 1, 1 - t);

                yield return null;
            }

            gameObject.SetActive(false);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.83f, 0.66f, 0.29f, 0.5f);
            Gizmos.DrawWireSphere(transform.position, pickupRadius);
        }
    }
}
