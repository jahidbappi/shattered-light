using UnityEngine;
using UnityEngine.InputSystem;

namespace ShatteredLight.Dialogue
{
    public class DialogueTrigger : MonoBehaviour
    {
        [SerializeField] private DialogueData dialogue;
        [SerializeField] private bool triggerOnce = true;
        [SerializeField] private bool autoTrigger;
        [SerializeField] private float autoTriggerDelay;
        [SerializeField] private bool requireInteract = true;

        private bool _hasTriggered;
        private bool _playerInRange;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            _playerInRange = true;

            if (autoTrigger && !_hasTriggered)
            {
                if (autoTriggerDelay > 0)
                    Invoke(nameof(TriggerDialogue), autoTriggerDelay);
                else
                    TriggerDialogue();
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _playerInRange = false;
            CancelInvoke(nameof(TriggerDialogue));
        }

        private void Update()
        {
            if (!_playerInRange || !requireInteract) return;
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                TriggerDialogue();
        }

        public void TriggerDialogue()
        {
            if (_hasTriggered && triggerOnce) return;
            if (dialogue == null || DialogueSystem.Instance == null) return;

            _hasTriggered = true;
            DialogueSystem.Instance.StartDialogue(dialogue);
        }
    }
}
