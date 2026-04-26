using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using ShatteredLight.Utils;

namespace ShatteredLight.Core
{
    [Serializable]
    public class SaveData
    {
        public string saveName = "New Game";
        public string timestamp;
        public int currentLevelIndex;
        public string currentSceneName;
        public float playTimeSeconds;

        // Player Stats
        public float playerHP;
        public float playerMaxHP;
        public float playerMana;
        public float playerMaxMana;
        public float playerAttack;
        public float playerDefense;

        // Checkpoint
        public float checkpointX;
        public float checkpointY;
        public string checkpointScene;

        // Progression
        public List<string> collectedMemoryFragments = new();
        public List<string> unlockedSkills = new();
        public int skillPoints;
        public List<string> defeatedBosses = new();
        public int currentEndingFlags;

        // Dialogue Choices
        public List<DialogueChoice> dialogueChoices = new();

        // Level states
        public List<string> completedLevels = new();

        /// <summary>Exploration / collectibles score (Lumen) — ties to the open-world exploration loop.</summary>
        public int totalPoints;
    }

    [Serializable]
    public class DialogueChoice
    {
        public string choiceID;
        public int optionIndex;
        public string optionText;
    }

    public class SaveSystem : Singleton<SaveSystem>
    {
        private const int MAX_SAVE_SLOTS = 3;
        private const string SAVE_PREFIX = "ShatteredLight_Save_";
        private const string SETTINGS_KEY = "ShatteredLight_Settings";

        public SaveData CurrentSave { get; private set; }
        public int CurrentSlot { get; private set; } = -1;

        private float _sessionStartTime;

        protected override void OnInitialized()
        {
            CurrentSave = new SaveData();
            _sessionStartTime = Time.realtimeSinceStartup;
        }

        private string GetSavePath(int slot)
        {
            return Path.Combine(Application.persistentDataPath, $"{SAVE_PREFIX}{slot}.json");
        }

        public void CreateNewSave(int slot = 0)
        {
            CurrentSlot = slot;
            CurrentSave = new SaveData
            {
                saveName = $"Save {slot + 1}",
                timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                currentLevelIndex = 0,
                currentSceneName = "Level1_LumaVillage",
                playerHP = 100,
                playerMaxHP = 100,
                playerMana = 50,
                playerMaxMana = 50,
                playerAttack = 10,
                playerDefense = 5,
                totalPoints = 0
            };
            WriteSave();
        }

        public bool SaveExists(int slot)
        {
            return File.Exists(GetSavePath(slot));
        }

        public SaveData PeekSave(int slot)
        {
            string path = GetSavePath(slot);
            if (!File.Exists(path)) return null;

            try
            {
                string json = File.ReadAllText(path);
                return JsonUtility.FromJson<SaveData>(json);
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to peek save slot {slot}: {e.Message}");
                return null;
            }
        }

        public bool LoadSave(int slot)
        {
            string path = GetSavePath(slot);
            if (!File.Exists(path)) return false;

            try
            {
                string json = File.ReadAllText(path);
                CurrentSave = JsonUtility.FromJson<SaveData>(json);
                CurrentSlot = slot;
                _sessionStartTime = Time.realtimeSinceStartup;
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to load save slot {slot}: {e.Message}");
                return false;
            }
        }

        public void WriteSave()
        {
            if (CurrentSlot < 0) return;

            CurrentSave.timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            CurrentSave.playTimeSeconds += Time.realtimeSinceStartup - _sessionStartTime;
            _sessionStartTime = Time.realtimeSinceStartup;

            try
            {
                string json = JsonUtility.ToJson(CurrentSave, true);
                string path = GetSavePath(CurrentSlot);
                File.WriteAllText(path, json);
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to write save: {e.Message}");
            }
        }

        public void DeleteSave(int slot)
        {
            string path = GetSavePath(slot);
            if (File.Exists(path))
                File.Delete(path);
        }

        public void SaveCheckpoint(Vector3 position, string sceneName)
        {
            CurrentSave.checkpointX = position.x;
            CurrentSave.checkpointY = position.y;
            CurrentSave.checkpointScene = sceneName;
            WriteSave();
        }

        public void RecordDialogueChoice(string choiceID, int optionIndex, string optionText = "")
        {
            CurrentSave.dialogueChoices.Add(new DialogueChoice
            {
                choiceID = choiceID,
                optionIndex = optionIndex,
                optionText = optionText
            });
        }

        public void CollectMemoryFragment(string fragmentID)
        {
            if (string.IsNullOrEmpty(fragmentID)) return;
            if (!CurrentSave.collectedMemoryFragments.Contains(fragmentID))
                CurrentSave.collectedMemoryFragments.Add(fragmentID);
        }

        public void UnlockSkill(string skillID)
        {
            if (!CurrentSave.unlockedSkills.Contains(skillID))
                CurrentSave.unlockedSkills.Add(skillID);
        }

        public void DefeatBoss(string bossName)
        {
            if (!CurrentSave.defeatedBosses.Contains(bossName))
                CurrentSave.defeatedBosses.Add(bossName);
        }

        public void CompleteLevel(string levelName)
        {
            if (!CurrentSave.completedLevels.Contains(levelName))
                CurrentSave.completedLevels.Add(levelName);
        }

        public bool HasCollectedFragment(string fragmentID)
        {
            return CurrentSave.collectedMemoryFragments.Contains(fragmentID);
        }

        public bool HasDefeatedBoss(string bossName)
        {
            return CurrentSave.defeatedBosses.Contains(bossName);
        }

        public bool HasUnlockedSkill(string skillID)
        {
            return CurrentSave.unlockedSkills.Contains(skillID);
        }

        /// <summary>Ensures a writable save slot exists so exploration score and fragments can persist.</summary>
        public void EnsureSessionSaveForActiveScene()
        {
            if (CurrentSlot >= 0) return;

            if (SaveExists(0))
                LoadSave(0);
            else
                CreateNewSave(0);

            CurrentSave.currentSceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            WriteSave();
        }

        public void AddPoints(int amount)
        {
            if (amount == 0) return;
            CurrentSave.totalPoints = Mathf.Max(0, CurrentSave.totalPoints + amount);
            EventBus.Publish(new ScoreChangedEvent { Total = CurrentSave.totalPoints, Delta = amount });
            WriteSave();
        }

        public int GetDialogueChoice(string choiceID)
        {
            var choice = CurrentSave.dialogueChoices.Find(c => c.choiceID == choiceID);
            return choice?.optionIndex ?? -1;
        }

        public List<SaveData> GetAllSaves()
        {
            var saves = new List<SaveData>();
            for (int i = 0; i < MAX_SAVE_SLOTS; i++)
                saves.Add(PeekSave(i));
            return saves;
        }
    }
}
