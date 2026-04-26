using UnityEngine;
using ShatteredLight.Core;

namespace ShatteredLight.Timeline
{
    [RequireComponent(typeof(UnityEngine.Camera))]
    public class ScreenGlitchController : MonoBehaviour
    {
        [SerializeField] private Material glitchMaterial;
        [SerializeField] private float defaultIntensity = 0f;
        [SerializeField] private float memoryVisionIntensity = 0.7f;
        [SerializeField] private float transitionSpeed = 3f;

        private float _targetIntensity;
        private float _currentIntensity;

        private void Start()
        {
            _targetIntensity = defaultIntensity;
            EventBus.Subscribe<CutsceneStartedEvent>(OnCutsceneStarted);
            EventBus.Subscribe<CutsceneEndedEvent>(OnCutsceneEnded);
        }

        private void OnCutsceneStarted(CutsceneStartedEvent evt)
        {
            SetIntensity(memoryVisionIntensity);
        }

        private void OnCutsceneEnded(CutsceneEndedEvent evt)
        {
            SetIntensity(defaultIntensity);
        }

        public void SetIntensity(float intensity)
        {
            _targetIntensity = intensity;
        }

        public void Flash(float intensity = 0.8f, float duration = 0.3f)
        {
            CancelInvoke(nameof(ResetIntensity));
            _currentIntensity = intensity;
            Invoke(nameof(ResetIntensity), duration);
        }

        private void ResetIntensity()
        {
            _currentIntensity = defaultIntensity;
        }

        private void Update()
        {
            _currentIntensity = Mathf.MoveTowards(_currentIntensity, _targetIntensity, transitionSpeed * Time.deltaTime);

            if (glitchMaterial != null)
            {
                glitchMaterial.SetFloat("_GlitchIntensity", _currentIntensity);
                glitchMaterial.SetFloat("_BlockIntensity", _currentIntensity * 0.5f);
            }
        }

        private void OnRenderImage(RenderTexture src, RenderTexture dest)
        {
            if (glitchMaterial != null && _currentIntensity > 0.01f)
                Graphics.Blit(src, dest, glitchMaterial);
            else
                Graphics.Blit(src, dest);
        }

        private void OnDestroy()
        {
            EventBus.Unsubscribe<CutsceneStartedEvent>(OnCutsceneStarted);
            EventBus.Unsubscribe<CutsceneEndedEvent>(OnCutsceneEnded);
            CancelInvoke();
        }
    }
}
