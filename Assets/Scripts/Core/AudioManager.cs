using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ShatteredLight.Utils;

namespace ShatteredLight.Core
{
    public class AudioManager : Singleton<AudioManager>
    {
        [Header("Sources")]
        [SerializeField] private AudioSource musicSourceA;
        [SerializeField] private AudioSource musicSourceB;
        [SerializeField] private AudioSource ambientSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource uiSFXSource;

        [Header("Music")]
        [SerializeField] private float musicCrossfadeDuration = 2f;
        [SerializeField] private float defaultMusicVolume = 0.6f;

        [Header("Combat Music")]
        [SerializeField] private AudioSource combatLayerSource;
        [SerializeField] private float combatFadeSpeed = 2f;

        private AudioSource _activeMusicSource;
        private AudioSource _inactiveMusicSource;
        private float _musicVolume;
        private float _sfxVolume;
        private float _combatIntensity;
        private Dictionary<string, AudioClip> _clipCache = new();

        protected override void OnInitialized()
        {
            SetupSources();
            _musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.8f);
            _sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);

            EventBus.Subscribe<GameStateChangedEvent>(OnGameStateChanged);
            EventBus.Subscribe<BossPhaseChangedEvent>(OnBossPhaseChanged);
            EventBus.Subscribe<BossDefeatedEvent>(OnBossDefeated);
        }

        private void SetupSources()
        {
            if (musicSourceA == null)
            {
                musicSourceA = gameObject.AddComponent<AudioSource>();
                musicSourceA.loop = true;
                musicSourceA.playOnAwake = false;
            }
            if (musicSourceB == null)
            {
                musicSourceB = gameObject.AddComponent<AudioSource>();
                musicSourceB.loop = true;
                musicSourceB.playOnAwake = false;
            }
            if (ambientSource == null)
            {
                ambientSource = gameObject.AddComponent<AudioSource>();
                ambientSource.loop = true;
                ambientSource.playOnAwake = false;
            }
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.playOnAwake = false;
            }
            if (uiSFXSource == null)
            {
                uiSFXSource = gameObject.AddComponent<AudioSource>();
                uiSFXSource.playOnAwake = false;
                uiSFXSource.ignoreListenerPause = true;
            }
            if (combatLayerSource == null)
            {
                combatLayerSource = gameObject.AddComponent<AudioSource>();
                combatLayerSource.loop = true;
                combatLayerSource.playOnAwake = false;
                combatLayerSource.volume = 0;
            }

            _activeMusicSource = musicSourceA;
            _inactiveMusicSource = musicSourceB;
        }

        public void PlayMusic(AudioClip clip, bool crossfade = true)
        {
            if (clip == null) return;

            if (crossfade && _activeMusicSource.isPlaying)
                StartCoroutine(CrossfadeMusic(clip));
            else
            {
                _activeMusicSource.clip = clip;
                _activeMusicSource.volume = defaultMusicVolume * _musicVolume;
                _activeMusicSource.Play();
            }
        }

        private IEnumerator CrossfadeMusic(AudioClip newClip)
        {
            _inactiveMusicSource.clip = newClip;
            _inactiveMusicSource.volume = 0;
            _inactiveMusicSource.Play();

            float elapsed = 0;
            float startVolA = _activeMusicSource.volume;

            while (elapsed < musicCrossfadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / musicCrossfadeDuration;
                _activeMusicSource.volume = Mathf.Lerp(startVolA, 0, t);
                _inactiveMusicSource.volume = Mathf.Lerp(0, defaultMusicVolume * _musicVolume, t);
                yield return null;
            }

            _activeMusicSource.Stop();

            var temp = _activeMusicSource;
            _activeMusicSource = _inactiveMusicSource;
            _inactiveMusicSource = temp;
        }

        public void StopMusic(float fadeTime = 1f)
        {
            StartCoroutine(FadeOutSource(_activeMusicSource, fadeTime));
        }

        public void PlayAmbient(AudioClip clip, float volume = 0.3f)
        {
            if (ambientSource == null || clip == null) return;
            ambientSource.clip = clip;
            ambientSource.volume = volume * _sfxVolume;
            ambientSource.Play();
        }

        public void StopAmbient(float fadeTime = 1f)
        {
            if (ambientSource != null)
                StartCoroutine(FadeOutSource(ambientSource, fadeTime));
        }

        public void PlaySFX(AudioClip clip, float volume = 1f, float pitch = 1f)
        {
            if (sfxSource == null || clip == null) return;
            sfxSource.pitch = pitch;
            sfxSource.PlayOneShot(clip, volume * _sfxVolume);
        }

        public void PlaySFXAtPoint(AudioClip clip, Vector3 position, float volume = 1f)
        {
            if (clip == null) return;
            AudioSource.PlayClipAtPoint(clip, position, volume * _sfxVolume);
        }

        public void PlayUISFX(AudioClip clip, float volume = 0.5f)
        {
            if (uiSFXSource == null || clip == null) return;
            uiSFXSource.PlayOneShot(clip, volume);
        }

        public void SetCombatLayer(AudioClip clip)
        {
            if (combatLayerSource == null) return;
            combatLayerSource.clip = clip;
            combatLayerSource.Play();
        }

        public void SetCombatIntensity(float intensity)
        {
            _combatIntensity = Mathf.Clamp01(intensity);
        }

        private void Update()
        {
            if (combatLayerSource != null)
            {
                float targetVol = _combatIntensity * defaultMusicVolume * _musicVolume;
                combatLayerSource.volume = Mathf.MoveTowards(combatLayerSource.volume, targetVol, combatFadeSpeed * Time.unscaledDeltaTime);
            }
        }

        public void SetMusicVolume(float vol)
        {
            _musicVolume = vol;
            if (_activeMusicSource != null)
                _activeMusicSource.volume = defaultMusicVolume * _musicVolume;
            PlayerPrefs.SetFloat("MusicVolume", vol);
        }

        public void SetSFXVolume(float vol)
        {
            _sfxVolume = vol;
            PlayerPrefs.SetFloat("SFXVolume", vol);
        }

        private void OnGameStateChanged(GameStateChangedEvent evt)
        {
            switch (evt.NewState)
            {
                case GameState.Paused:
                    AudioListener.pause = true;
                    break;
                default:
                    AudioListener.pause = false;
                    break;
            }
        }

        private void OnBossPhaseChanged(BossPhaseChangedEvent evt)
        {
            SetCombatIntensity(1f);
        }

        private void OnBossDefeated(BossDefeatedEvent evt)
        {
            SetCombatIntensity(0f);
        }

        private IEnumerator FadeOutSource(AudioSource source, float duration)
        {
            float startVol = source.volume;
            float elapsed = 0;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                source.volume = Mathf.Lerp(startVol, 0, elapsed / duration);
                yield return null;
            }

            source.Stop();
            source.volume = startVol;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            EventBus.Unsubscribe<GameStateChangedEvent>(OnGameStateChanged);
            EventBus.Unsubscribe<BossPhaseChangedEvent>(OnBossPhaseChanged);
            EventBus.Unsubscribe<BossDefeatedEvent>(OnBossDefeated);
        }
    }
}
