using UnityEngine;

namespace ShatteredLight.Data
{
    [CreateAssetMenu(fileName = "NewLevel", menuName = "Shattered Light/Level Data")]
    public class LevelData : ScriptableObject
    {
        public string levelName;
        public string subtitle;
        public int levelIndex;
        public string sceneName;
        public AudioClip musicTrack;
        public AudioClip ambientTrack;
        public string bossName;
        public int memoryFragmentCount;
        public Color environmentColor = Color.white;

        [TextArea(2, 4)]
        public string description;
    }
}
