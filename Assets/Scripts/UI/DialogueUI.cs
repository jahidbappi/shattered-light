using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ShatteredLight.Core;
using ShatteredLight.Utils;

namespace ShatteredLight.UI
{
    public class DialogueUI : MonoBehaviour
    {
        [Header("Dialogue Box")]
        [SerializeField] private GameObject dialoguePanel;
        [SerializeField] private Image dialogueBackground;
        [SerializeField] private Image borderGlow;
        [SerializeField] private CanvasGroup dialogueCanvasGroup;

        [Header("Text")]
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI dialogueText;
        [SerializeField] private float typewriterSpeed = 0.03f;
        [SerializeField] private float fastTypewriterSpeed = 0.01f;

        [Header("Portrait")]
        [SerializeField] private Image characterPortrait;
        [SerializeField] private Image portraitFrame;
        [SerializeField] private Animator portraitAnimator;

        [Header("Continue")]
        [SerializeField] private GameObject continueIndicator;
        [SerializeField] private float continueBlinkSpeed = 2f;

        [Header("Choices")]
        [SerializeField] private GameObject choicePanel;
        [SerializeField] private Transform choiceContainer;
        [SerializeField] private GameObject choiceButtonPrefab;

        [Header("Memory Whisper")]
        [SerializeField] private Image glitchOverlay;
        [SerializeField] private float glitchIntensity = 0.5f;

        [Header("Audio")]
        [SerializeField] private AudioClip typeSFX;
        [SerializeField] private AudioClip choiceSelectSFX;
        [SerializeField] private AudioSource uiAudioSource;
        [SerializeField] private int typeTickInterval = 3;

        public event Action OnDialogueComplete;
        public event Action<int> OnChoiceMade;

        private bool _isTyping;
        private bool _skipRequested;
        private string _fullText;
        private Coroutine _typewriterCoroutine;
        private bool _isMemoryWhisper;
        private int _charCount;

        private void Awake()
        {
            if (dialoguePanel != null) dialoguePanel.SetActive(false);
            if (choicePanel != null) choicePanel.SetActive(false);
        }

        public void ShowDialogue(string speaker, string text, Sprite portrait = null, bool isMemoryWhisper = false)
        {
            text ??= string.Empty;

            if (dialoguePanel != null) dialoguePanel.SetActive(true);
            if (choicePanel != null) choicePanel.SetActive(false);
            if (continueIndicator != null) continueIndicator.SetActive(false);

            _isMemoryWhisper = isMemoryWhisper;

            if (nameText != null)
            {
                nameText.text = speaker ?? "";
                nameText.color = isMemoryWhisper
                    ? new Color(0.42f, 0.18f, 0.48f)
                    : new Color(0.83f, 0.66f, 0.29f);
            }

            if (characterPortrait != null)
            {
                characterPortrait.gameObject.SetActive(portrait != null);
                if (portrait != null) characterPortrait.sprite = portrait;
            }

            if (glitchOverlay != null)
                glitchOverlay.gameObject.SetActive(isMemoryWhisper);

            if (borderGlow != null)
                borderGlow.color = isMemoryWhisper
                    ? new Color(0.42f, 0.18f, 0.48f, 0.5f)
                    : new Color(0.83f, 0.66f, 0.29f, 0.3f);

            _fullText = text;

            if (_typewriterCoroutine != null)
                StopCoroutine(_typewriterCoroutine);

            _typewriterCoroutine = StartCoroutine(TypewriterRoutine(text));

            StartCoroutine(FadeDialogueIn());
        }

        public void ShowChoices(List<string> choices)
        {
            if (choices == null || choices.Count == 0) return;
            if (choicePanel == null || choiceContainer == null) return;

            choicePanel.SetActive(true);
            choiceContainer.DestroyChildren();

            for (int i = 0; i < choices.Count; i++)
            {
                if (choiceButtonPrefab == null) continue;

                var choiceObj = Instantiate(choiceButtonPrefab, choiceContainer);
                var text = choiceObj.GetComponentInChildren<TextMeshProUGUI>();
                if (text != null) text.text = choices[i];

                int index = i;
                var button = choiceObj.GetComponent<Button>();
                if (button != null)
                    button.onClick.AddListener(() => SelectChoice(index));

                var anim = choiceObj.GetComponent<UIAnimations>();
                if (anim != null)
                    StartCoroutine(anim.SlideIn(i * 0.1f));
            }
        }

        public void HideDialogue()
        {
            StartCoroutine(FadeDialogueOut());
        }

        public void AdvanceDialogue()
        {
            if (_isTyping)
            {
                _skipRequested = true;
            }
            else
            {
                if (continueIndicator != null) continueIndicator.SetActive(false);
                OnDialogueComplete?.Invoke();
            }
        }

        private void SelectChoice(int index)
        {
            if (choiceSelectSFX != null && uiAudioSource != null)
                uiAudioSource.PlayOneShot(choiceSelectSFX);

            if (choicePanel != null) choicePanel.SetActive(false);
            OnChoiceMade?.Invoke(index);
        }

        private IEnumerator TypewriterRoutine(string text)
        {
            _isTyping = true;
            _skipRequested = false;
            _charCount = 0;

            if (dialogueText != null)
                dialogueText.text = "";

            string displayText = text;
            if (_isMemoryWhisper)
                displayText = ApplyGlitchToText(text);

            for (int i = 0; i < displayText.Length; i++)
            {
                if (_skipRequested)
                {
                    if (dialogueText != null)
                        dialogueText.text = _isMemoryWhisper ? ApplyGlitchToText(text) : text;
                    break;
                }

                if (dialogueText != null)
                    dialogueText.text += displayText[i];

                _charCount++;

                if (typeSFX != null && uiAudioSource != null && _charCount % typeTickInterval == 0)
                    uiAudioSource.PlayOneShot(typeSFX, 0.3f);

                float speed = _skipRequested ? fastTypewriterSpeed : typewriterSpeed;
                if (displayText[i] == '.' || displayText[i] == '!' || displayText[i] == '?')
                    speed *= 3;
                else if (displayText[i] == ',')
                    speed *= 2;

                yield return new WaitForSecondsRealtime(speed);
            }

            _isTyping = false;

            if (continueIndicator != null)
            {
                continueIndicator.SetActive(true);
                StartCoroutine(BlinkContinue());
            }
        }

        private string ApplyGlitchToText(string text)
        {
            char[] glitchChars = { '#', '@', '!', '%', '&', '*', '~' };
            char[] result = text.ToCharArray();

            for (int i = 0; i < result.Length; i++)
            {
                if (UnityEngine.Random.value < glitchIntensity * 0.1f && !char.IsWhiteSpace(result[i]))
                    result[i] = glitchChars[UnityEngine.Random.Range(0, glitchChars.Length)];
            }

            return new string(result);
        }

        private IEnumerator BlinkContinue()
        {
            while (continueIndicator != null && continueIndicator.activeSelf)
            {
                float alpha = (Mathf.Sin(Time.unscaledTime * continueBlinkSpeed * Mathf.PI) + 1) * 0.5f;
                var image = continueIndicator.GetComponent<Image>();
                if (image != null) image.color = new Color(1, 1, 1, alpha);
                var text = continueIndicator.GetComponent<TextMeshProUGUI>();
                if (text != null) text.alpha = alpha;
                yield return null;
            }
        }

        private IEnumerator FadeDialogueIn()
        {
            if (dialogueCanvasGroup == null) yield break;

            dialogueCanvasGroup.alpha = 0;
            float elapsed = 0;
            while (elapsed < 0.3f)
            {
                elapsed += Time.unscaledDeltaTime;
                dialogueCanvasGroup.alpha = Mathf.Lerp(0, 1, elapsed / 0.3f);
                yield return null;
            }
            dialogueCanvasGroup.alpha = 1;
        }

        private IEnumerator FadeDialogueOut()
        {
            if (dialogueCanvasGroup == null) yield break;

            float elapsed = 0;
            while (elapsed < 0.2f)
            {
                elapsed += Time.unscaledDeltaTime;
                dialogueCanvasGroup.alpha = Mathf.Lerp(1, 0, elapsed / 0.2f);
                yield return null;
            }

            dialogueCanvasGroup.alpha = 0;
            if (dialoguePanel != null) dialoguePanel.SetActive(false);
        }

        private void Update()
        {
            if (_isMemoryWhisper && glitchOverlay != null)
            {
                float alpha = Mathf.PerlinNoise(Time.time * 8f, 0) * glitchIntensity * 0.3f;
                glitchOverlay.color = new Color(1, 1, 1, alpha);
            }
        }
    }
}
