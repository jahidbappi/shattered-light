using UnityEngine;
using ShatteredLight.Dialogue;

namespace ShatteredLight.Progression
{
    public class FinalChoiceTrigger : MonoBehaviour
    {
        [SerializeField] private DialogueData finalChoiceDialogue;

        private bool _triggered;

        private void Start()
        {
            Core.EventBus.Subscribe<Core.ChoiceMadeEvent>(OnChoiceMade);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player") || _triggered) return;
            _triggered = true;

            if (finalChoiceDialogue != null)
                DialogueSystem.Instance?.StartDialogue(finalChoiceDialogue);
        }

        private void OnChoiceMade(Core.ChoiceMadeEvent evt)
        {
            if (!string.IsNullOrEmpty(evt.ChoiceID) && evt.ChoiceID.Contains("final_choice"))
            {
                EndingManager.Instance?.FinalChoice(evt.OptionIndex);
            }
        }

        private void OnDestroy()
        {
            Core.EventBus.Unsubscribe<Core.ChoiceMadeEvent>(OnChoiceMade);
        }
    }
}
