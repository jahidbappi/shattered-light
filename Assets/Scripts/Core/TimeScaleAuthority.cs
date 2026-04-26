using System.Collections.Generic;
using UnityEngine;

namespace ShatteredLight.Core
{
    /// <summary>
    /// Stack-based time scale so hit-stop, slow-motion, and distortion zones nest correctly.
    /// </summary>
    public static class TimeScaleAuthority
    {
        private static readonly Stack<float> _previousScales = new();

        public static void PushScaledTime(float newScale)
        {
            _previousScales.Push(Time.timeScale);
            Time.timeScale = Mathf.Clamp(newScale, 0f, 100f);
            SyncFixedDelta();
        }

        public static void PopScaledTime()
        {
            if (_previousScales.Count == 0)
            {
                Time.timeScale = 1f;
                SyncFixedDelta();
                return;
            }

            Time.timeScale = _previousScales.Pop();
            SyncFixedDelta();
        }

        public static void Clear()
        {
            _previousScales.Clear();
            Time.timeScale = 1f;
            Time.fixedDeltaTime = 0.02f;
        }

        private static void SyncFixedDelta()
        {
            float t = Mathf.Max(Time.timeScale, 0.0001f);
            Time.fixedDeltaTime = 0.02f * t;
        }
    }
}
