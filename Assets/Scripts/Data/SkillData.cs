using UnityEngine;

namespace ShatteredLight.Data
{
    [CreateAssetMenu(fileName = "NewSkill", menuName = "Shattered Light/Skill Data")]
    public class SkillData : ScriptableObject
    {
        public string skillID;
        public string skillName;

        [TextArea(2, 4)]
        public string description;

        public Sprite icon;
        public int cost = 1;
        public UI.SkillBranch branch;
        public string[] prerequisites;

        [Header("Stat Modifiers")]
        public float bonusHP;
        public float bonusMana;
        public float bonusAttack;
        public float bonusDefense;
        public float bonusMoveSpeed;

        [Header("Ability Unlock")]
        public bool unlocksLightDash;
        public bool unlocksTimeEchoStrike;
        public bool unlocksShatterBurst;
    }
}
