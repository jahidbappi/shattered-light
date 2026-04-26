using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace ShatteredLight.UI
{
    public class UIAnimations : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        public enum AnimationType { Scale, Glow, SlideIn, FadeIn }

        [SerializeField] private AnimationType animationType = AnimationType.Scale;
        [SerializeField] private float hoverScale = 1.08f;
        [SerializeField] private float clickScale = 0.95f;
        [SerializeField] private float animSpeed = 12f;

        [Header("Glow")]
        [SerializeField] private Image glowImage;
        [SerializeField] private Color glowColor = new Color(0.83f, 0.66f, 0.29f, 0.6f);
        [SerializeField] private float glowPulseSpeed = 2f;

        [Header("Slide")]
        [SerializeField] private Vector2 slideOffset = new Vector2(-100, 0);

        private Vector3 _originalScale;
        private Vector3 _targetScale;
        private bool _isHovered;
        private bool _isPressed;
        private float _glowAlpha;
        private RectTransform _rectTransform;

        private void Awake()
        {
            _originalScale = transform.localScale;
            _targetScale = _originalScale;
            _rectTransform = GetComponent<RectTransform>();
        }

        private void Update()
        {
            transform.localScale = Vector3.Lerp(transform.localScale, _targetScale, animSpeed * Time.unscaledDeltaTime);

            if (glowImage != null)
            {
                float targetGlow = _isHovered ? 1f : 0f;
                _glowAlpha = Mathf.Lerp(_glowAlpha, targetGlow, animSpeed * Time.unscaledDeltaTime);

                float pulse = _isHovered ? Mathf.PingPong(Time.unscaledTime * glowPulseSpeed, 0.3f) : 0;
                glowImage.color = new Color(glowColor.r, glowColor.g, glowColor.b, (_glowAlpha + pulse) * glowColor.a);
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _isHovered = true;
            _targetScale = _originalScale * hoverScale;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isHovered = false;
            _isPressed = false;
            _targetScale = _originalScale;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _isPressed = true;
            _targetScale = _originalScale * clickScale;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _isPressed = false;
            _targetScale = _isHovered ? _originalScale * hoverScale : _originalScale;
        }

        public IEnumerator SlideIn(float delay = 0)
        {
            yield return new WaitForSecondsRealtime(delay);

            if (_rectTransform == null) yield break;

            Vector2 startPos = _rectTransform.anchoredPosition + slideOffset;
            Vector2 endPos = _rectTransform.anchoredPosition;
            _rectTransform.anchoredPosition = startPos;

            var cg = GetComponent<CanvasGroup>();
            if (cg != null) cg.alpha = 0;

            float elapsed = 0;
            float duration = 0.4f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = 1 - Mathf.Pow(1 - elapsed / duration, 3);
                _rectTransform.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
                if (cg != null) cg.alpha = t;
                yield return null;
            }

            _rectTransform.anchoredPosition = endPos;
            if (cg != null) cg.alpha = 1;
        }
    }
}
