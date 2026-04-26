using System;
using System.Collections.Generic;

namespace ShatteredLight.Core
{
    public static class EventBus
    {
        private static readonly Dictionary<Type, List<Delegate>> _handlers = new();

        public static void Subscribe<T>(Action<T> handler) where T : struct
        {
            var type = typeof(T);
            if (!_handlers.ContainsKey(type))
                _handlers[type] = new List<Delegate>();
            _handlers[type].Add(handler);
        }

        public static void Unsubscribe<T>(Action<T> handler) where T : struct
        {
            var type = typeof(T);
            if (_handlers.ContainsKey(type))
                _handlers[type].Remove(handler);
        }

        public static void Publish<T>(T evt) where T : struct
        {
            var type = typeof(T);
            if (!_handlers.ContainsKey(type)) return;

            foreach (var handler in _handlers[type].ToArray())
                ((Action<T>)handler)?.Invoke(evt);
        }

        public static void Clear()
        {
            _handlers.Clear();
        }
    }

    // ── Game Events ──
    public struct GameStateChangedEvent { public GameState OldState; public GameState NewState; }
    public struct PlayerHealthChangedEvent { public float CurrentHP; public float MaxHP; }
    public struct PlayerManaChangedEvent { public float CurrentMana; public float MaxMana; }
    public struct PlayerDiedEvent { }
    public struct PlayerRespawnedEvent { }
    public struct EnemyDiedEvent { public UnityEngine.GameObject Enemy; public int XP; }
    public struct BossPhaseChangedEvent { public string BossName; public int Phase; public float HPPercent; }
    public struct BossDefeatedEvent { public string BossName; public int LevelIndex; }
    public struct DialogueStartedEvent { public string DialogueID; }
    public struct DialogueEndedEvent { public string DialogueID; }
    public struct ChoiceMadeEvent { public string ChoiceID; public int OptionIndex; }
    public struct MemoryFragmentCollectedEvent { public string FragmentID; public int TotalCollected; public int TotalInLevel; }
    public struct ScoreChangedEvent { public int Total; public int Delta; }
    public struct SkillUnlockedEvent { public string SkillID; }
    public struct CheckpointReachedEvent { public UnityEngine.Vector3 Position; public string SceneName; }
    public struct SceneTransitionStartEvent { public string TargetScene; }
    public struct SceneTransitionEndEvent { public string LoadedScene; }
    public struct CutsceneStartedEvent { public string CutsceneID; }
    public struct CutsceneEndedEvent { public string CutsceneID; }
    public struct LevelCompleteEvent { public int LevelIndex; }
}
