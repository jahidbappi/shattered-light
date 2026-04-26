using System.Collections.Generic;
using UnityEngine;

namespace ShatteredLight.Dialogue
{
    [CreateAssetMenu(fileName = "NewDialogue", menuName = "Shattered Light/Dialogue")]
    public class DialogueData : ScriptableObject
    {
        public string dialogueID;
        public List<DialogueNode> nodes = new();
        public string startNodeID;
    }

    [System.Serializable]
    public class DialogueNode
    {
        public string nodeID;
        public string speakerName;
        public Sprite portrait;

        [TextArea(3, 8)]
        public string text;

        public bool isMemoryWhisper;
        public bool isChoice;
        public List<DialogueOption> options = new();
        public string nextNodeID;

        // Conditional branching
        public DialogueCondition condition;
        public string conditionTrueNodeID;
        public string conditionFalseNodeID;

        // Events triggered by this node
        public List<DialogueEvent> events = new();
    }

    [System.Serializable]
    public class DialogueOption
    {
        public string optionText;
        public string nextNodeID;
        public string choiceFlag;
        public int endingWeight;
    }

    [System.Serializable]
    public class DialogueCondition
    {
        public ConditionType type;
        public string parameterID;
        public int requiredValue;
    }

    public enum ConditionType
    {
        None,
        HasMemoryFragment,
        HasDefeatedBoss,
        HasSkill,
        ChoiceMade,
        FragmentCountAbove,
        LevelCompleted
    }

    [System.Serializable]
    public class DialogueEvent
    {
        public DialogueEventType type;
        public string parameterID;
        public int intValue;
        public float floatValue;
        public string stringValue;
    }

    public enum DialogueEventType
    {
        None,
        SetEndingFlag,
        GiveItem,
        UnlockSkill,
        TriggerCutscene,
        PlaySound,
        ShakeCamera,
        StartBossFight,
        HealPlayer,
        GiveSkillPoints
    }
}
