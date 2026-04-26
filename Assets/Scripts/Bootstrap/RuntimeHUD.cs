using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ShatteredLight.Core;
using ShatteredLight.Player;

namespace ShatteredLight.Bootstrap
{
    /// <summary>
    /// Runtime HUD: HP, Mana, Lumen (points), memory fragments, title matching the GDD prologue.
    /// </summary>
    public class RuntimeHUD : MonoBehaviour
    {
        private PlayerStats _stats;
        private Image _hpFill;
        private Image _manaFill;
        private TMP_Text _controlsLabel;
        private TMP_Text _titleLabel;
        private TMP_Text _subtitleLabel;
        private TMP_Text _lumenLabel;
        private TMP_Text _memoryLabel;

        public static RuntimeHUD Create(PlayerStats stats)
        {
            var canvasGo = new GameObject("RuntimeHUD");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();

            var hud = canvasGo.AddComponent<RuntimeHUD>();
            hud._stats = stats;
            hud.BuildUI(canvasGo.transform);
            return hud;
        }

        private void OnEnable()
        {
            EventBus.Subscribe<ScoreChangedEvent>(OnScoreChanged);
            EventBus.Subscribe<MemoryFragmentCollectedEvent>(OnMemoryFragment);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<ScoreChangedEvent>(OnScoreChanged);
            EventBus.Unsubscribe<MemoryFragmentCollectedEvent>(OnMemoryFragment);
        }

        private void BuildUI(Transform parent)
        {
            _titleLabel = CreateLabel(parent, "Title", "SHATTERED LIGHT",
                new Vector2(40f, -28f), new Vector2(700f, 50f),
                40, TextAlignmentOptions.TopLeft, new Color(1f, 0.95f, 0.8f));
            _titleLabel.fontStyle = FontStyles.Bold;

            _subtitleLabel = CreateLabel(parent, "Subtitle",
                "Prologue — Broken Beginning · Open Ridge (Luma border)",
                new Vector2(40f, -70f), new Vector2(900f, 32f),
                18, TextAlignmentOptions.TopLeft, new Color(0.9f, 0.88f, 0.75f, 0.9f));

            int start = SaveSystem.Instance != null ? SaveSystem.Instance.CurrentSave.totalPoints : 0;
            int mem = SaveSystem.Instance != null ? SaveSystem.Instance.CurrentSave.collectedMemoryFragments.Count : 0;
            int memPlaced = CountWorldMemoryPickupsInScene();
            if (memPlaced < 1) memPlaced = 5;

            _lumenLabel = CreateLabel(parent, "Lumen", $"LUMEN {start}",
                new Vector2(40f, -100f), new Vector2(400f, 32f),
                22, TextAlignmentOptions.TopLeft, new Color(1f, 0.92f, 0.5f, 1f));
            _lumenLabel.fontStyle = FontStyles.Bold;

            _memoryLabel = CreateLabel(parent, "Memory", $"Memory fragments: {mem} / {memPlaced}",
                new Vector2(40f, -128f), new Vector2(500f, 28f),
                18, TextAlignmentOptions.TopLeft, new Color(0.85f, 0.75f, 0.55f, 1f));

            CreateBarBackground(parent, "HP_Background", new Vector2(40f, -180f), new Vector2(340f, 22f),
                new Color(0.05f, 0f, 0.04f, 0.55f), out _hpFill,
                new Color(1f, 0.32f, 0.38f, 0.95f));
            CreateLabel(parent, "HP_Label", "HP", new Vector2(40f, -160f), new Vector2(60f, 24f),
                16, TextAlignmentOptions.TopLeft, new Color(1f, 0.85f, 0.85f));

            CreateBarBackground(parent, "Mana_Background", new Vector2(40f, -220f), new Vector2(340f, 18f),
                new Color(0f, 0.03f, 0.06f, 0.55f), out _manaFill,
                new Color(0.35f, 0.75f, 1f, 0.95f));
            CreateLabel(parent, "Mana_Label", "MANA", new Vector2(40f, -200f), new Vector2(80f, 24f),
                16, TextAlignmentOptions.TopLeft, new Color(0.75f, 0.9f, 1f));

            _controlsLabel = CreateLabel(parent, "Controls",
                "Open exploration · Move: WASD / Arrows · Jump: Space · Attack: J / Click · Interact: E (dialogue) · Esc: pause",
                new Vector2(40f, 40f), new Vector2(1500f, 36f),
                16, TextAlignmentOptions.BottomLeft, new Color(1f, 1f, 1f, 0.78f));
            _controlsLabel.enableWordWrapping = true;
            _controlsLabel.rectTransform.anchorMin = new Vector2(0f, 0f);
            _controlsLabel.rectTransform.anchorMax = new Vector2(0f, 0f);
            _controlsLabel.rectTransform.pivot = new Vector2(0f, 0f);
            _controlsLabel.rectTransform.anchoredPosition = new Vector2(40f, 24f);
        }

        private static int CountWorldMemoryPickupsInScene()
        {
            int n = 0;
            foreach (var p in FindObjectsByType<RuntimeWorldPickup>(FindObjectsSortMode.None))
            {
                if (p != null && !string.IsNullOrEmpty(p.MemoryFragmentId))
                    n++;
            }
            return n;
        }

        private void OnScoreChanged(ScoreChangedEvent evt)
        {
            if (_lumenLabel != null)
                _lumenLabel.text = $"LUMEN {evt.Total}";
        }

        private void OnMemoryFragment(MemoryFragmentCollectedEvent evt)
        {
            if (_memoryLabel != null)
                _memoryLabel.text = $"Memory fragments: {evt.TotalCollected} / {Mathf.Max(evt.TotalInLevel, 1)}";
        }

        private static void CreateBarBackground(Transform parent, string name, Vector2 anchoredPos, Vector2 size,
            Color backgroundColor, out Image fill, Color fillColor)
        {
            var bg = new GameObject(name, typeof(RectTransform));
            bg.transform.SetParent(parent, false);
            var bgRect = bg.GetComponent<RectTransform>();
            bgRect.anchorMin = new Vector2(0f, 1f);
            bgRect.anchorMax = new Vector2(0f, 1f);
            bgRect.pivot = new Vector2(0f, 1f);
            bgRect.anchoredPosition = anchoredPos;
            bgRect.sizeDelta = size;
            var bgImage = bg.AddComponent<Image>();
            bgImage.color = backgroundColor;

            var fillGo = new GameObject("Fill", typeof(RectTransform));
            fillGo.transform.SetParent(bg.transform, false);
            var fillRect = fillGo.GetComponent<RectTransform>();
            fillRect.anchorMin = new Vector2(0f, 0f);
            fillRect.anchorMax = new Vector2(1f, 1f);
            fillRect.offsetMin = new Vector2(3f, 3f);
            fillRect.offsetMax = new Vector2(-3f, -3f);
            fill = fillGo.AddComponent<Image>();
            fill.color = fillColor;
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = (int)Image.OriginHorizontal.Left;
            fill.fillAmount = 1f;
        }

        private static TMP_Text CreateLabel(Transform parent, string name, string text,
            Vector2 anchoredPos, Vector2 size, float fontSize, TextAlignmentOptions align, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;

            var label = go.AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = fontSize;
            label.alignment = align;
            label.color = color;
            label.enableWordWrapping = false;
            return label;
        }

        private void Update()
        {
            if (_stats == null) return;
            if (_hpFill != null)
                _hpFill.fillAmount = Mathf.Lerp(_hpFill.fillAmount, _stats.HPPercent, Time.deltaTime * 8f);
            if (_manaFill != null)
                _manaFill.fillAmount = Mathf.Lerp(_manaFill.fillAmount, _stats.ManaPercent, Time.deltaTime * 8f);
        }
    }
}
