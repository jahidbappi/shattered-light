using System.Collections.Generic;
using UnityEngine;

namespace ShatteredLight.Timeline
{
    public class TimeEchoPlayer : MonoBehaviour
    {
        [SerializeField] private float recordInterval = 0.1f;
        [SerializeField] private float echoDelay = 1.5f;
        [SerializeField] private SpriteRenderer echoRenderer;
        [SerializeField] private Color echoColor = new Color(0.5f, 0.3f, 0.8f, 0.4f);

        private struct EchoFrame
        {
            public Vector3 Position;
            public Vector3 Scale;
            public float Time;
        }

        private const int MAX_FRAMES = 600;

        private List<EchoFrame> _frames = new();
        private Transform _player;
        private float _recordTimer;
        private int _playbackIndex;

        private void Start()
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) _player = playerObj.transform;

            if (echoRenderer != null)
                echoRenderer.color = echoColor;
        }

        private void Update()
        {
            if (_player == null) return;

            _recordTimer -= Time.deltaTime;
            if (_recordTimer <= 0)
            {
                _recordTimer = recordInterval;
                _frames.Add(new EchoFrame
                {
                    Position = _player.position,
                    Scale = _player.localScale,
                    Time = Time.time
                });

                if (_frames.Count > MAX_FRAMES)
                {
                    _frames.RemoveRange(0, _frames.Count - MAX_FRAMES);
                    _playbackIndex = Mathf.Max(0, _playbackIndex - (_frames.Count - MAX_FRAMES));
                }
            }

            PlaybackEcho();
        }

        private void PlaybackEcho()
        {
            if (_frames.Count == 0 || echoRenderer == null) return;

            float targetTime = Time.time - echoDelay;

            while (_playbackIndex < _frames.Count - 1 && _frames[_playbackIndex + 1].Time <= targetTime)
                _playbackIndex++;

            if (_playbackIndex < _frames.Count)
            {
                var frame = _frames[_playbackIndex];
                echoRenderer.transform.position = frame.Position;
                echoRenderer.transform.localScale = frame.Scale;
            }
        }
    }
}
