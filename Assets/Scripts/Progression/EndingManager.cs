using UnityEngine;
using ShatteredLight.Core;

namespace ShatteredLight.Progression
{
    public enum EndingType
    {
        Tragic,
        True,
        Secret
    }

    public class EndingManager : MonoBehaviour
    {
        [Header("Thresholds")]
        [SerializeField] private int secretEndingFragmentRequirement = 50;
        [SerializeField] private int trueEndingMinFragments = 25;

        [Header("Ending Scenes")]
        [SerializeField] private string tragicEndingScene = "TragicEnding";
        [SerializeField] private string trueEndingScene = "TrueEnding";
        [SerializeField] private string secretEndingScene = "SecretEnding";

        public static EndingManager Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        public EndingType DetermineEnding(bool choseToAdvance)
        {
            var save = SaveSystem.Instance?.CurrentSave;
            if (save == null) return EndingType.Tragic;

            int fragmentCount = save.collectedMemoryFragments.Count;

            // Secret ending: all fragments + specific choices
            if (fragmentCount >= secretEndingFragmentRequirement && HasMadeRedemptionChoices(save))
                return EndingType.Secret;

            // True ending: turned back OR enough fragments to resist
            if (!choseToAdvance || (fragmentCount >= trueEndingMinFragments && HasMadeRedemptionChoices(save)))
                return EndingType.True;

            // Tragic ending: chose to continue + low fragments
            return EndingType.Tragic;
        }

        public void TriggerEnding(bool choseToAdvance)
        {
            var ending = DetermineEnding(choseToAdvance);
            GameManager.Instance?.ChangeState(GameState.Ending);

            string scene = ending switch
            {
                EndingType.Tragic => tragicEndingScene,
                EndingType.True => trueEndingScene,
                EndingType.Secret => secretEndingScene,
                _ => tragicEndingScene
            };

            SceneLoader.Instance?.LoadScene(scene);
        }

        private bool HasMadeRedemptionChoices(SaveData save)
        {
            // Key dialogue choices that indicate redemption path
            int redemptionScore = 0;

            foreach (var choice in save.dialogueChoices)
            {
                if (string.IsNullOrEmpty(choice.choiceID)) continue;
                if (choice.choiceID.Contains("redemption") || choice.choiceID.Contains("truth"))
                    redemptionScore++;
            }

            return redemptionScore >= 3;
        }

        public void FinalChoice(int optionIndex)
        {
            // 0 = Continue forward, 1 = Turn back
            bool choseToAdvance = optionIndex == 0;

            SaveSystem.Instance?.RecordDialogueChoice("final_choice", optionIndex,
                choseToAdvance ? "Continue forward" : "Turn back");
            SaveSystem.Instance?.WriteSave();

            TriggerEnding(choseToAdvance);
        }
    }
}
