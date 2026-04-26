using UnityEngine;
using UnityEngine.InputSystem;
using ShatteredLight.Dialogue;

namespace ShatteredLight.Timeline
{
    public class MuralInteraction : MonoBehaviour
    {
        [SerializeField] private DialogueData muralDialogue;
        [SerializeField] private SpriteRenderer muralRenderer;
        [SerializeField] private Sprite revealedSprite;
        [SerializeField] private ParticleSystem revealParticles;
        [SerializeField] private float interactRange = 2f;

        private bool _revealed;
        private Transform _player;

        private void Start()
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) _player = playerObj.transform;
        }

        private void Update()
        {
            if (_revealed || _player == null) return;

            float dist = Vector2.Distance(transform.position, _player.position);
            if (dist <= interactRange &&
                Keyboard.current != null &&
                Keyboard.current.eKey.wasPressedThisFrame)
                Reveal();
        }

        private void Reveal()
        {
            _revealed = true;

            if (muralRenderer != null && revealedSprite != null)
                muralRenderer.sprite = revealedSprite;

            if (revealParticles != null)
                revealParticles.Play();

            if (muralDialogue != null)
                DialogueSystem.Instance?.StartDialogue(muralDialogue);
        }
    }
}
