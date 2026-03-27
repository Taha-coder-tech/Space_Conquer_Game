// Location: Assets/Scripts/UI/SpinWheelUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

namespace SpaceConquest
{
    /// <summary>
    /// Spin wheel interface with animation
    /// </summary>
    public class SpinWheelUI : UIScreen
    {
        [Header("═══ WHEEL ═══")]
        [SerializeField] private RectTransform wheelTransform;
        [SerializeField] private Image pointerImage;
        
        [Header("═══ BUTTONS ═══")]
        [SerializeField] private Button spinFreeButton;
        [SerializeField] private Button spinAdButton;
        [SerializeField] private Button closeButton;
        
        [Header("═══ INFO ═══")]
        [SerializeField] private TextMeshProUGUI freeSpinsText;
        [SerializeField] private TextMeshProUGUI resultText;
        [SerializeField] private GameObject resultPanel;
        
        [Header("═══ SPIN SETTINGS ═══")]
        [SerializeField] private float spinDuration = 4f;
        [SerializeField] private int minSpins = 3;
        [SerializeField] private int maxSpins = 5;
        [SerializeField] private AnimationCurve spinCurve;
        
        [Header("═══ AUDIO ═══")]
        [SerializeField] private AudioClip tickSound;
        
        private bool isSpinning = false;
        private int segmentCount = 8;
        
        protected override void Awake()
        {
            base.Awake();
            
            spinFreeButton?.onClick.AddListener(OnSpinFreeClicked);
            spinAdButton?.onClick.AddListener(OnSpinAdClicked);
            closeButton?.onClick.AddListener(OnCloseClicked);
            
            // Default spin curve if not set
            if (spinCurve == null || spinCurve.length == 0)
            {
                spinCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
            }
        }
        
        protected override void OnShown()
        {
            base.OnShown();
            
            UpdateDisplay();
            
            if (resultPanel != null)
            {
                resultPanel.SetActive(false);
            }
            
            // Get segment count from manager
            if (SpinWheelManager.Instance != null)
            {
                segmentCount = SpinWheelManager.Instance.Segments.Count;
            }
        }
        
        private void UpdateDisplay()
        {
            if (SpinWheelManager.Instance == null) return;
            
            int freeSpins = SpinWheelManager.Instance.FreeSpinsRemaining;
            
            // Update free spins text
            if (freeSpinsText != null)
            {
                freeSpinsText.text = $"Free Spins: {freeSpins}";
            }
            
            // Update button states
            if (spinFreeButton != null)
            {
                spinFreeButton.interactable = freeSpins > 0 && !isSpinning;
            }
            
            if (spinAdButton != null)
            {
                spinAdButton.interactable = !isSpinning;
                spinAdButton.gameObject.SetActive(freeSpins <= 0);
            }
        }
        
        private void OnSpinFreeClicked()
        {
            if (isSpinning) return;
            
            AudioManager.Instance?.PlayButtonClick();
            
            WheelSegment result = SpinWheelManager.Instance?.SpinFree();
            
            if (result != null)
            {
                StartCoroutine(SpinWheelAnimation(result));
            }
        }
        
        private void OnSpinAdClicked()
        {
            if (isSpinning) return;
            
            AudioManager.Instance?.PlayButtonClick();
            
            // In real implementation, show ad first
            // For now, directly spin
            #if UNITY_EDITOR
            WheelSegment result = SpinWheelManager.Instance?.SpinWithAd();
            if (result != null)
            {
                StartCoroutine(SpinWheelAnimation(result));
            }
            #endif
        }
        
        private void OnCloseClicked()
        {
            if (isSpinning) return;
            
            AudioManager.Instance?.PlayButtonClick();
            Hide();
        }
        
        private IEnumerator SpinWheelAnimation(WheelSegment result)
        {
            isSpinning = true;
            UpdateDisplay();
            
            // Calculate target angle
            int segmentIndex = SpinWheelManager.Instance.GetSegmentIndex(result);
            float segmentAngle = 360f / segmentCount;
            float targetAngle = segmentIndex * segmentAngle + segmentAngle / 2f;
            
            // Add random full rotations
            int fullSpins = Random.Range(minSpins, maxSpins + 1);
            float totalRotation = fullSpins * 360f + targetAngle;
            
            // Current angle
            float startAngle = wheelTransform.eulerAngles.z;
            float elapsed = 0f;
            float lastTickAngle = startAngle;
            
            AudioManager.Instance?.PlaySpinWheel();
            
            while (elapsed < spinDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / spinDuration;
                float curveValue = spinCurve.Evaluate(t);
                
                float currentAngle = Mathf.Lerp(startAngle, startAngle + totalRotation, curveValue);
                wheelTransform.eulerAngles = new Vector3(0f, 0f, -currentAngle);
                
                // Tick sound
                float angleDiff = Mathf.Abs(currentAngle - lastTickAngle);
                if (angleDiff >= segmentAngle)
                {
                    if (tickSound != null)
                    {
                        AudioManager.Instance?.PlaySFX(tickSound, 0.5f);
                    }
                    lastTickAngle = currentAngle;
                }
                
                yield return null;
            }
            
            // Ensure final position
            wheelTransform.eulerAngles = new Vector3(0f, 0f, -(startAngle + totalRotation));
            
            // Show result
            ShowResult(result);
            
            isSpinning = false;
            UpdateDisplay();
        }
        
        private void ShowResult(WheelSegment result)
        {
            AudioManager.Instance?.PlayReward();
            
            if (resultPanel != null)
            {
                resultPanel.SetActive(true);
            }
            
            if (resultText != null)
            {
                resultText.text = $"You won:\n{result.GetDescription()}";
            }
        }
    }
}