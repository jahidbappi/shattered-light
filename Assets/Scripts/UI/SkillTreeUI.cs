using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ShatteredLight.Core;

namespace ShatteredLight.UI
{
    public class SkillTreeUI : MonoBehaviour
    {
        [Header("Layout")]
        [SerializeField] private Transform combatBranch;
        [SerializeField] private Transform agilityBranch;
        [SerializeField] private Transform lightBranch;
        [SerializeField] private Transform timeBranch;

        [Header("Node Prefab")]
        [SerializeField] private GameObject skillNodePrefab;

        [Header("Connection Lines")]
        [SerializeField] private GameObject lineRendererPrefab;
        [SerializeField] private Color unlockedLineColor = new Color(0.83f, 0.66f, 0.29f, 0.8f);
        [SerializeField] private Color lockedLineColor = new Color(0.3f, 0.3f, 0.4f, 0.5f);

        [Header("Info Panel")]
        [SerializeField] private GameObject infoPanel;
        [SerializeField] private TextMeshProUGUI skillNameText;
        [SerializeField] private TextMeshProUGUI skillDescText;
        [SerializeField] private TextMeshProUGUI skillCostText;
        [SerializeField] private Button unlockButton;
        [SerializeField] private Image skillPreviewImage;

        [Header("Skill Points")]
        [SerializeField] private TextMeshProUGUI skillPointsText;

        [Header("Branch Colors")]
        [SerializeField] private Color combatColor = new Color(0.8f, 0.2f, 0.2f);
        [SerializeField] private Color agilityColor = new Color(0.2f, 0.5f, 0.9f);
        [SerializeField] private Color lightColor = new Color(0.83f, 0.66f, 0.29f);
        [SerializeField] private Color timeColor = new Color(0.42f, 0.18f, 0.48f);

        private Dictionary<string, SkillNodeUI> _nodes = new();
        private string _selectedSkillID;

        public void Initialize(List<SkillNodeData> skills, int availablePoints)
        {
            foreach (var kvp in _nodes)
            {
                if (kvp.Value != null)
                {
                    kvp.Value.OnNodeClicked -= OnSkillNodeClicked;
                    Destroy(kvp.Value.gameObject);
                }
            }
            _nodes.Clear();

            UpdateSkillPoints(availablePoints);

            foreach (var skill in skills)
                CreateNode(skill);
        }

        public void UpdateSkillPoints(int points)
        {
            if (skillPointsText != null)
                skillPointsText.text = $"Skill Points: {points}";
        }

        private void CreateNode(SkillNodeData data)
        {
            Transform parent = data.branch switch
            {
                SkillBranch.Combat => combatBranch,
                SkillBranch.Agility => agilityBranch,
                SkillBranch.Light => lightBranch,
                SkillBranch.Time => timeBranch,
                _ => combatBranch
            };

            if (parent == null || skillNodePrefab == null) return;

            var nodeObj = Instantiate(skillNodePrefab, parent);
            var nodeUI = nodeObj.GetComponent<SkillNodeUI>();
            if (nodeUI == null) nodeUI = nodeObj.AddComponent<SkillNodeUI>();

            Color branchColor = data.branch switch
            {
                SkillBranch.Combat => combatColor,
                SkillBranch.Agility => agilityColor,
                SkillBranch.Light => lightColor,
                SkillBranch.Time => timeColor,
                _ => Color.white
            };

            nodeUI.Setup(data, branchColor);
            nodeUI.OnNodeClicked += OnSkillNodeClicked;
            _nodes[data.skillID] = nodeUI;
        }

        private void OnSkillNodeClicked(string skillID)
        {
            _selectedSkillID = skillID;
            if (!_nodes.TryGetValue(skillID, out var node)) return;

            if (infoPanel != null) infoPanel.SetActive(true);
            if (skillNameText != null) skillNameText.text = node.Data.skillName;
            if (skillDescText != null) skillDescText.text = node.Data.description;
            if (skillCostText != null) skillCostText.text = $"Cost: {node.Data.cost}";
            if (skillPreviewImage != null && node.Data.icon != null) skillPreviewImage.sprite = node.Data.icon;

            if (unlockButton != null)
            {
                unlockButton.interactable = !node.Data.isUnlocked;
                unlockButton.onClick.RemoveAllListeners();
                unlockButton.onClick.AddListener(() => TryUnlockSkill(skillID));
            }
        }

        private void TryUnlockSkill(string skillID)
        {
            EventBus.Publish(new SkillUnlockedEvent { SkillID = skillID });
        }

        public void RefreshNode(string skillID, bool unlocked)
        {
            if (_nodes.TryGetValue(skillID, out var node))
                node.SetUnlocked(unlocked);
        }
    }

    public enum SkillBranch { Combat, Agility, Light, Time }

    [System.Serializable]
    public class SkillNodeData
    {
        public string skillID;
        public string skillName;
        public string description;
        public Sprite icon;
        public int cost;
        public SkillBranch branch;
        public bool isUnlocked;
        public string[] prerequisites;
    }

    public class SkillNodeUI : MonoBehaviour
    {
        [SerializeField] private Image nodeBackground;
        [SerializeField] private Image nodeIcon;
        [SerializeField] private Image glowRing;
        [SerializeField] private Button nodeButton;

        public SkillNodeData Data { get; private set; }
        public event System.Action<string> OnNodeClicked;

        private Color _branchColor;
        private bool _isUnlocked;

        public void Setup(SkillNodeData data, Color branchColor)
        {
            Data = data;
            _branchColor = branchColor;
            _isUnlocked = data.isUnlocked;

            if (nodeIcon != null && data.icon != null)
                nodeIcon.sprite = data.icon;

            if (nodeButton != null)
                nodeButton.onClick.AddListener(() => OnNodeClicked?.Invoke(data.skillID));

            UpdateVisuals();
        }

        public void SetUnlocked(bool unlocked)
        {
            _isUnlocked = unlocked;
            Data.isUnlocked = unlocked;
            UpdateVisuals();
        }

        private void UpdateVisuals()
        {
            if (_isUnlocked)
            {
                if (nodeBackground != null)
                    nodeBackground.color = _branchColor;
                if (glowRing != null)
                    glowRing.color = new Color(_branchColor.r, _branchColor.g, _branchColor.b, 0.6f);
                if (nodeIcon != null)
                    nodeIcon.color = Color.white;
            }
            else
            {
                if (nodeBackground != null)
                    nodeBackground.color = new Color(0.15f, 0.15f, 0.2f);
                if (glowRing != null)
                    glowRing.color = new Color(0.3f, 0.3f, 0.4f, 0.2f);
                if (nodeIcon != null)
                    nodeIcon.color = new Color(0.4f, 0.4f, 0.5f);
            }
        }

        private void Update()
        {
            if (_isUnlocked && glowRing != null)
            {
                float pulse = 0.4f + Mathf.PingPong(Time.unscaledTime * 1.5f, 0.3f);
                glowRing.color = new Color(_branchColor.r, _branchColor.g, _branchColor.b, pulse);
            }
        }
    }
}
