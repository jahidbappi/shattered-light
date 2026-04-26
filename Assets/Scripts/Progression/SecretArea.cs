using UnityEngine;

namespace ShatteredLight.Progression
{
    public class SecretArea : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer hiddenWall;
        [SerializeField] private float revealFadeDuration = 0.5f;
        [SerializeField] private ParticleSystem revealParticles;

        private bool _revealed;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player") || _revealed) return;
            _revealed = true;
            StartCoroutine(RevealRoutine());
        }

        private System.Collections.IEnumerator RevealRoutine()
        {
            if (revealParticles != null)
                revealParticles.Play();

            if (hiddenWall != null)
            {
                float elapsed = 0;
                Color startColor = hiddenWall.color;
                while (elapsed < revealFadeDuration)
                {
                    elapsed += Time.deltaTime;
                    float t = elapsed / revealFadeDuration;
                    hiddenWall.color = new Color(startColor.r, startColor.g, startColor.b, Mathf.Lerp(1, 0, t));
                    yield return null;
                }
                hiddenWall.gameObject.SetActive(false);
            }
        }
    }
}
