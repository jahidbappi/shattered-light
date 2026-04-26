using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using ShatteredLight.Core;
using ShatteredLight.UI;

namespace ShatteredLight.Dialogue
{
    public class DialogueSystem : MonoBehaviour
    {
        [SerializeField] private DialogueUI dialogueUI;

        private DialogueData _currentDialogue;
        private DialogueNode _currentNode;
        private Dictionary<string, DialogueNode> _nodeMap = new();
        private bool _isActive;

        public bool IsActive => _isActive;

        public static DialogueSystem Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            if (dialogueUI == null)
                dialogueUI = FindAnyObjectByType<DialogueUI>();

            if (dialogueUI != null)
            {
                dialogueUI.OnDialogueComplete += AdvanceDialogue;
                dialogueUI.OnChoiceMade += OnChoiceMade;
            }
        }

        public void StartDialogue(DialogueData dialogue)
        {
            if (dialogue == null || dialogue.nodes.Count == 0) return;

            _currentDialogue = dialogue;
            _isActive = true;
            _nodeMap.Clear();

            foreach (var node in dialogue.nodes)
                _nodeMap[node.nodeID] = node;

            GameManager.Instance?.ChangeState(GameState.Dialogue);
            EventBus.Publish(new DialogueStartedEvent { DialogueID = dialogue.dialogueID });

            string startID = string.IsNullOrEmpty(dialogue.startNodeID) ? dialogue.nodes[0].nodeID : dialogue.startNodeID;
            ShowNode(startID);
        }

        private void ShowNode(string nodeID)
        {
            if (!_nodeMap.TryGetValue(nodeID, out var node))
            {
                EndDialogue();
                return;
            }

            _currentNode = node;

            if (node.condition != null && node.condition.type != ConditionType.None)
            {
                bool condMet = EvaluateCondition(node.condition);
                string nextID = condMet ? node.conditionTrueNodeID : node.conditionFalseNodeID;
                if (!string.IsNullOrEmpty(nextID))
                {
                    ShowNode(nextID);
                    return;
                }
            }

            ProcessEvents(node.events);

            dialogueUI?.ShowDialogue(node.speakerName, node.text, node.portrait, node.isMemoryWhisper);

            if (node.isChoice && node.options.Count > 0)
            {
                var choiceTexts = new List<string>();
                foreach (var opt in node.options)
                    choiceTexts.Add(opt.optionText);
                dialogueUI?.ShowChoices(choiceTexts);
            }
        }

        private void AdvanceDialogue()
        {
            if (_currentNode == null)
            {
                EndDialogue();
                return;
            }

            if (_currentNode.isChoice) return;

            if (string.IsNullOrEmpty(_currentNode.nextNodeID))
            {
                EndDialogue();
                return;
            }

            ShowNode(_currentNode.nextNodeID);
        }

        private void OnChoiceMade(int index)
        {
            if (_currentNode == null || !_currentNode.isChoice) return;
            if (index < 0 || index >= _currentNode.options.Count) return;

            var option = _currentNode.options[index];

            SaveSystem.Instance?.RecordDialogueChoice(
                _currentDialogue.dialogueID + "_" + _currentNode.nodeID,
                index,
                option.optionText
            );

            EventBus.Publish(new ChoiceMadeEvent
            {
                ChoiceID = _currentDialogue.dialogueID + "_" + _currentNode.nodeID,
                OptionIndex = index
            });

            if (!string.IsNullOrEmpty(option.nextNodeID))
                ShowNode(option.nextNodeID);
            else
                EndDialogue();
        }

        public void EndDialogue()
        {
            _isActive = false;
            _currentDialogue = null;
            _currentNode = null;
            _nodeMap.Clear();

            dialogueUI?.HideDialogue();
            GameManager.Instance?.ResumeFromDialogue();

            EventBus.Publish(new DialogueEndedEvent { DialogueID = "" });
        }

        private bool EvaluateCondition(DialogueCondition condition)
        {
            var save = SaveSystem.Instance?.CurrentSave;
            if (save == null) return false;

            return condition.type switch
            {
                ConditionType.HasMemoryFragment => save.collectedMemoryFragments.Contains(condition.parameterID),
                ConditionType.HasDefeatedBoss => save.defeatedBosses.Contains(condition.parameterID),
                ConditionType.HasSkill => save.unlockedSkills.Contains(condition.parameterID),
                ConditionType.FragmentCountAbove => save.collectedMemoryFragments.Count >= condition.requiredValue,
                ConditionType.LevelCompleted => save.completedLevels.Contains(condition.parameterID),
                ConditionType.ChoiceMade => SaveSystem.Instance?.GetDialogueChoice(condition.parameterID) == condition.requiredValue,
                _ => false
            };
        }

        private void ProcessEvents(List<DialogueEvent> events)
        {
            if (events == null) return;

            foreach (var evt in events)
            {
                switch (evt.type)
                {
                    case DialogueEventType.SetEndingFlag:
                        if (SaveSystem.Instance != null)
                            SaveSystem.Instance.CurrentSave.currentEndingFlags |= evt.intValue;
                        break;
                    case DialogueEventType.GiveSkillPoints:
                        if (SaveSystem.Instance != null)
                            SaveSystem.Instance.CurrentSave.skillPoints += evt.intValue;
                        break;
                    case DialogueEventType.ShakeCamera:
                        CameraSystem.CameraShake.Instance?.Shake(evt.floatValue);
                        break;
                    case DialogueEventType.UnlockSkill:
                        SaveSystem.Instance?.UnlockSkill(evt.stringValue);
                        EventBus.Publish(new SkillUnlockedEvent { SkillID = evt.stringValue });
                        break;
                    case DialogueEventType.HealPlayer:
                        var playerStats = FindAnyObjectByType<Player.PlayerStats>();
                        playerStats?.Heal(evt.floatValue);
                        break;
                    case DialogueEventType.TriggerCutscene:
                        var cutsceneMgr = FindAnyObjectByType<CutsceneManager>();
                        cutsceneMgr?.PlayCutscene(evt.stringValue);
                        break;
                }
            }
        }

        private void Update()
        {
            if (!_isActive) return;

            bool keyboardAdvance = Keyboard.current != null &&
                                   (Keyboard.current.spaceKey.wasPressedThisFrame ||
                                    Keyboard.current.enterKey.wasPressedThisFrame ||
                                    Keyboard.current.numpadEnterKey.wasPressedThisFrame);
            bool mouseAdvance = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
            bool gamepadAdvance = Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame;

            if (keyboardAdvance || mouseAdvance || gamepadAdvance)
                dialogueUI?.AdvanceDialogue();

            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                EndDialogue();
        }

        private void OnDestroy()
        {
            if (dialogueUI != null)
            {
                dialogueUI.OnDialogueComplete -= AdvanceDialogue;
                dialogueUI.OnChoiceMade -= OnChoiceMade;
            }
        }
    }
}
