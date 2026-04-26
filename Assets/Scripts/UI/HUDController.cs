using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ShatteredLight.Core;

namespace ShatteredLight.UI
{
    public class HUDController : MonoBehaviour
    {
        [Header("Health Bar")]
        [SerializeField] private Image healthBarFill;
        [SerializeField] private Image healthBarBackground;
        [SerializeField] private Image healthBarCrackOverlay;
        [SerializeField] private Image healthBarShatterEffect;

        [Header("Mana Bar")]
        [SerializeField] private Image manaBarFill;
        [SerializeField] private Image manaBarGlow;

        [Header("Memory Fragments")]
        [SerializeField] private TextMeshProUGUI fragmentCountText;
        [SerializeField] private Image fragmentIcon;

        [Header("Interaction")]
        [SerializeField] private GameObject interactPrompt;
        [SerializeField] private TextMeshProUGUI interactKeyText;

        [Header("Boss HP")]
        [SerializeField] private GameObject bossHPContainer;
        [SerializeField] private Image bossHPFill;
        [SerializeField] private TextMeshProUGUI bossNameText;
        [SerializeField] private CanvasGroup bossHPCanvasGroup;

        [Header("Animation")]
        [SerializeField] private float barLerpSpeed = 8f;
        [SerializeField] private float damageFlashDuration = 0.1f;

        private float _targetHP = 1f;
        private float _targetMana = 1f;
        private float _targetBossHP = 1f;
        private float _displayHP = 1f;
        private float _displayMana = 1f;
        private float _displayBossHP = 1f;
        private float _damageFlashTimer;

        private void OnEnable()
        {
            EventBus.Subscribe<PlayerHealthChangedEvent>(OnPlayerHealthChanged);
            EventBus.Subscribe<PlayerManaChangedEvent>(OnPlayerManaChanged);
            EventBus.Subscribe<MemoryFragmentCollectedEvent>(OnFragmentCollected);
            EventBus.Subscribe<BossPhaseChangedEvent>(OnBossPhaseChanged);
            EventBus.Subscribe<BossDefeatedEvent>(OnBossDefeated);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<PlayerHealthChangedEvent>(OnPlayerHealthChanged);
            EventBus.Unsubscribe<PlayerManaChangedEvent>(OnPlayerManaChanged);
            EventBus.Unsubscribe<MemoryFragmentCollectedEvent>(OnFragmentCollected);
            EventBus.Unsubscribe<BossPhaseChangedEvent>(OnBossPhaseChanged);
            EventBus.Unsubscribe<BossDefeatedEvent>(OnBossDefeated);
        }

        private void Update()
        {
            _displayHP = Mathf.Lerp(_displayHP, _targetHP, barLerpSpeed * Time.deltaTime);
            _displayMana = Mathf.Lerp(_displayMana, _targetMana, barLerpSpeed * Time.deltaTime);
            _displayBossHP = Mathf.Lerp(_displayBossHP, _targetBossHP, barLerpSpeed * Time.deltaTime);

            if (healthBarFill != null)
                healthBarFill.fillAmount = _displayHP;

            if (manaBarFill != null)
                manaBarFill.fillAmount = _displayMana;

            if (bossHPFill != null)
                bossHPFill.fillAmount = _displayBossHP;

            UpdateCrackOverlay();
            UpdateManaGlow();
            UpdateDamageFlash();
            AnimateInteractPrompt();
        }

        private void OnPlayerHealthChanged(PlayerHealthChangedEvent evt)
        {
            _targetHP = evt.MaxHP > 0 ? evt.CurrentHP / evt.MaxHP : 0;

            if (_targetHP < _displayHP)
                _damageFlashTimer = damageFlashDuration;
        }

        private void OnPlayerManaChanged(PlayerManaChangedEvent evt)
        {
            _targetMana = evt.MaxMana > 0 ? evt.CurrentMana / evt.MaxMana : 0;
        }

        private void OnFragmentCollected(MemoryFragmentCollectedEvent evt)
        {
            if (fragmentCountText != null)
                fragmentCountText.text = $"{evt.TotalCollected}/{evt.TotalInLevel}";

            if (fragmentIcon != null)
                StartCoroutine(PulseIcon(fragmentIcon));
        }

        private void OnBossPhaseChanged(BossPhaseChangedEvent evt)
        {
            if (bossHPContainer != null) bossHPContainer.SetActive(true);
            if (bossNameText != null) bossNameText.text = evt.BossName;
            _targetBossHP = evt.HPPercent;

            if (bossHPCanvasGroup != null)
                StartCoroutine(FadeIn(bossHPCanvasGroup));
        }

        private void OnBossDefeated(BossDefeatedEvent evt)
        {
            if (bossHPCanvasGroup != null)
                StartCoroutine(FadeOut(bossHPCanvasGroup));
        }

        private void UpdateCrackOverlay()
        {
            if (healthBarCrackOverlay == null) return;

            float crackAlpha = 1f - _displayHP;
            healthBarCrackOverlay.color = new Color(1, 1, 1, crackAlpha * 0.8f);
        }

        private void UpdateManaGlow()
        {
            if (manaBarGlow == null) return;

            float glow = 0.3f + Mathf.PingPong(Time.time * 0.5f, 0.4f);
            manaBarGlow.color = new Color(0.72f, 0.83f, 0.89f, glow * _displayMana);
        }

        private void UpdateDamageFlash()
        {
            if (_damageFlashTimer <= 0) return;
            _damageFlashTimer -= Time.deltaTime;

            if (healthBarBackground != null)
            {
                float flash = _damageFlashTimer / damageFlashDuration;
                healthBarBackground.color = Color.Lerp(new Color(0.04f, 0.05f, 0.15f), Color.red, flash);
            }
        }

        public void ShowInteractPrompt(string key = "E")
        {
            if (interactPrompt != null) interactPrompt.SetActive(true);
            if (interactKeyText != null) interactKeyText.text = key;
        }

        public void HideInteractPrompt()
        {
            if (interactPrompt != null) interactPrompt.SetActive(false);
        }

        private void AnimateInteractPrompt()
        {
            if (interactPrompt == null || !interactPrompt.activeSelf) return;

            float bob = Mathf.Sin(Time.time * 3f) * 3f;
            interactPrompt.transform.localPosition = new Vector3(
                interactPrompt.transform.localPosition.x,
                bob,
                0);
        }

        private System.Collections.IEnumerator PulseIcon(Image icon)
        {
            Vector3 originalScale = icon.transform.localScale;
            Vector3 targetScale = originalScale * 1.3f;
            float elapsed = 0;
            float duration = 0.3f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.PingPong(elapsed / duration * 2, 1);
                icon.transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
                yield return null;
            }
            icon.transform.localScale = originalScale;
        }

        private System.Collections.IEnumerator FadeIn(CanvasGroup cg)
        {
            float elapsed = 0;
            while (elapsed < 0.5f)
            {
                elapsed += Time.unscaledDeltaTime;
                cg.alpha = Mathf.Lerp(0, 1, elapsed / 0.5f);
                yield return null;
            }
            cg.alpha = 1;
        }

        private System.Collections.IEnumerator FadeOut(CanvasGroup cg)
        {
            yield return new WaitForSeconds(1f);
            float elapsed = 0;
            while (elapsed < 0.5f)
            {
                elapsed += Time.unscaledDeltaTime;
                cg.alpha = Mathf.Lerp(1, 0, elapsed / 0.5f);
                yield return null;
            }
            cg.alpha = 0;
            if (bossHPContainer != null) bossHPContainer.SetActive(false);
        }
    }
}
