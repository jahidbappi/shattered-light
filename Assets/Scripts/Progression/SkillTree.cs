using System.Collections.Generic;
using UnityEngine;
using ShatteredLight.Core;
using ShatteredLight.Data;
using ShatteredLight.Player;
using ShatteredLight.UI;

namespace ShatteredLight.Progression
{
    public class SkillTree : MonoBehaviour
    {
        [SerializeField] private List<SkillData> allSkills = new();
        [SerializeField] private SkillTreeUI skillTreeUI;

        private Dictionary<string, SkillData> _skillMap = new();

        public int AvailablePoints => SaveSystem.Instance?.CurrentSave?.skillPoints ?? 0;

        private void Awake()
        {
            foreach (var skill in allSkills)
                _skillMap[skill.skillID] = skill;

            EventBus.Subscribe<SkillUnlockedEvent>(OnSkillUnlockRequested);
        }

        private void Start()
        {
            if (skillTreeUI != null)
                RefreshUI();
        }

        public bool TryUnlockSkill(string skillID)
        {
            if (!_skillMap.TryGetValue(skillID, out var skill)) return false;
            if (SaveSystem.Instance == null) return false;

            var save = SaveSystem.Instance.CurrentSave;

            if (save.unlockedSkills.Contains(skillID)) return false;
            if (save.skillPoints < skill.cost) return false;

            if (skill.prerequisites != null)
            {
                foreach (var prereq in skill.prerequisites)
                {
                    if (!save.unlockedSkills.Contains(prereq))
                        return false;
                }
            }

            save.skillPoints -= skill.cost;
            SaveSystem.Instance.UnlockSkill(skillID);
            ApplySkillEffects(skill);

            if (skillTreeUI != null)
            {
                skillTreeUI.RefreshNode(skillID, true);
                skillTreeUI.UpdateSkillPoints(save.skillPoints);
            }

            return true;
        }

        private void ApplySkillEffects(SkillData skill)
        {
            var playerStats = FindAnyObjectByType<PlayerStats>();
            if (playerStats != null)
            {
                playerStats.AddBonusStats(
                    skill.bonusHP,
                    skill.bonusMana,
                    skill.bonusAttack,
                    skill.bonusDefense
                );
            }

            var abilities = FindAnyObjectByType<PlayerAbilities>();
            if (abilities != null)
            {
                if (skill.unlocksLightDash) abilities.HasLightDash = true;
                if (skill.unlocksTimeEchoStrike) abilities.HasTimeEchoStrike = true;
                if (skill.unlocksShatterBurst) abilities.HasShatterBurst = true;
            }
        }

        private void OnSkillUnlockRequested(SkillUnlockedEvent evt)
        {
            if (!TryUnlockSkill(evt.SkillID))
            {
                if (_skillMap.TryGetValue(evt.SkillID, out var skill))
                {
                    var save = SaveSystem.Instance?.CurrentSave;
                    if (save != null && save.unlockedSkills.Contains(evt.SkillID))
                        ApplySkillEffects(skill);
                }
            }
        }

        public void RefreshUI()
        {
            if (skillTreeUI == null) return;

            var nodeData = new List<SkillNodeData>();
            var save = SaveSystem.Instance?.CurrentSave;

            foreach (var skill in allSkills)
            {
                nodeData.Add(new SkillNodeData
                {
                    skillID = skill.skillID,
                    skillName = skill.skillName,
                    description = skill.description,
                    icon = skill.icon,
                    cost = skill.cost,
                    branch = skill.branch,
                    isUnlocked = save?.unlockedSkills.Contains(skill.skillID) ?? false,
                    prerequisites = skill.prerequisites
                });
            }

            skillTreeUI.Initialize(nodeData, save?.skillPoints ?? 0);
        }

        private void OnDestroy()
        {
            EventBus.Unsubscribe<SkillUnlockedEvent>(OnSkillUnlockRequested);
        }
    }
}
