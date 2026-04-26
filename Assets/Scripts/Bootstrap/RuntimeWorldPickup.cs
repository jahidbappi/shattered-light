using UnityEngine;
using ShatteredLight.Core;
using ShatteredLight.Player;

namespace ShatteredLight.Bootstrap
{
    /// <summary>
    /// Runtime pickup for SampleScene bootstrap: Lumen (score), optional memory fragment, optional skill essence.
    /// </summary>
    public class RuntimeWorldPickup : MonoBehaviour
    {
        [SerializeField] private int lumenValue = 10;
        [SerializeField] private string memoryFragmentId;
        [SerializeField] private int skillPointBonus;

        public string MemoryFragmentId => memoryFragmentId;

        public void Configure(int lumen, string memoryId = null, int skillPoints = 0)
        {
            lumenValue = lumen;
            memoryFragmentId = memoryId;
            skillPointBonus = skillPoints;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponentInParent<PlayerController>() == null)
                return;

            var save = SaveSystem.Instance;
            if (save == null) return;

            if (lumenValue > 0)
                save.AddPoints(lumenValue);

            if (skillPointBonus > 0)
            {
                save.CurrentSave.skillPoints += skillPointBonus;
                save.WriteSave();
            }

            if (!string.IsNullOrEmpty(memoryFragmentId))
            {
                bool wasNew = !save.HasCollectedFragment(memoryFragmentId);
                if (wasNew)
                {
                    save.CollectMemoryFragment(memoryFragmentId);
                    save.WriteSave();

                    int total = save.CurrentSave.collectedMemoryFragments.Count;
                    int inLevel = 0;
                    foreach (var p in FindObjectsByType<RuntimeWorldPickup>(FindObjectsSortMode.None))
                    {
                        if (p != null && !string.IsNullOrEmpty(p.MemoryFragmentId))
                            inLevel++;
                    }

                    EventBus.Publish(new MemoryFragmentCollectedEvent
                    {
                        FragmentID = memoryFragmentId,
                        TotalCollected = total,
                        TotalInLevel = inLevel
                    });
                }
            }

            Destroy(gameObject);
        }
    }
}
