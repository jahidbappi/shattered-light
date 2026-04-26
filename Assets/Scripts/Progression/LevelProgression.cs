using UnityEngine;
using ShatteredLight.Core;
using ShatteredLight.UI;

namespace ShatteredLight.Progression
{
    public class LevelProgression : MonoBehaviour
    {
        [SerializeField] private Data.LevelData levelData;
        [SerializeField] private Transform playerSpawnPoint;
        [SerializeField] private SceneTransitionUI transitionUI;

        private void Start()
        {
            if (levelData == null) return;

            if (GameManager.Instance != null)
                GameManager.Instance.CurrentLevelIndex = levelData.levelIndex;

            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null && playerSpawnPoint != null)
            {
                var save = SaveSystem.Instance?.CurrentSave;
                if (save != null && save.checkpointScene == levelData.sceneName)
                    playerObj.transform.position = new Vector3(save.checkpointX, save.checkpointY, 0);
                else
                    playerObj.transform.position = playerSpawnPoint.position;
            }

            if (transitionUI != null)
                StartCoroutine(transitionUI.ShowLevelTitle(levelData.levelName, levelData.subtitle));

            if (SaveSystem.Instance?.CurrentSave != null)
            {
                SaveSystem.Instance.CurrentSave.currentSceneName = levelData.sceneName;
                SaveSystem.Instance.CurrentSave.currentLevelIndex = levelData.levelIndex;
            }
        }

        public void CompleteLevel()
        {
            SaveSystem.Instance?.CompleteLevel(levelData.sceneName);
            EventBus.Publish(new LevelCompleteEvent { LevelIndex = levelData.levelIndex });

            int nextLevel = levelData.levelIndex + 1;
            string nextScene = nextLevel switch
            {
                1 => "Level2_WhisperingForest",
                2 => "Level3_CrystalCaverns",
                3 => "Level4_SunkenKingdom",
                4 => "Level5_DesertOfForgottenTime",
                5 => "Level6_FrozenMountains",
                6 => "Level7_ShadowKingdom",
                7 => "Level8_DarkCitadel",
                _ => "TrueEnding"
            };

            SaveSystem.Instance?.WriteSave();
            SceneLoader.Instance?.LoadScene(nextScene);
        }
    }
}
