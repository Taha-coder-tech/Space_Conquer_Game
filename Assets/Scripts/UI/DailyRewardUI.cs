// Location: Assets/Scripts/UI/DailyRewardUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

namespace SpaceConquest
{
    /// <summary>
    /// Daily reward popup with 7-day calendar
    /// </summary>
    public class DailyRewardUI : UIScreen
    {
        [Header("═══ REWARD DAYS ═══")]
        [SerializeField] private List<DailyRewardDayUI> dayItems;
        
        [Header("═══ CURRENT REWARD ═══")]
        [SerializeField] private Image currentRewardIcon;
        [SerializeField] private TextMeshProUGUI currentRewardText;
        [SerializeField] private TextMeshProUGUI streakText;
        
        [Header("═══ BUTTONS ═══")]
        [SerializeField] private Button claimButton;
        [SerializeField] private Button closeButton;
        
        [Header("═══ TIMER ═══")]
        [SerializeField] private GameObject timerPanel;
        [SerializeField] private TextMeshProUGUI timerText;
        
        protected override void Awake()
        {
            base.Awake();
            
            claimButton?.onClick.AddListener(OnClaimClicked);
            closeButton?.onClick.AddListener(OnCloseClicked);
        }
        
        protected override void OnShown()
        {
            base.OnShown();
            
            UpdateDisplay();
        }
        
        private void Update()
        {
            if (!isVisible) return;
            
            UpdateTimer();
        }
        
        private void UpdateDisplay()
        {
            if (DailyRewardManager.Instance == null) return;
            
            int currentDay = DailyRewardManager.Instance.CurrentDay;
            int streak = DailyRewardManager.Instance.Streak;
            bool canClaim = DailyRewardManager.Instance.CanClaim;
            
            // Update day items
            List<DailyReward> rewards = DailyRewardManager.Instance.GetAllRewards();
            
            for (int i = 0; i < dayItems.Count && i < rewards.Count; i++)
            {
                DayState state;
                
                if (i < currentDay)
                {
                    state = DayState.Claimed;
                }
                else if (i == currentDay && canClaim)
                {
                    state = DayState.Available;
                }
                else
                {
                    state = DayState.Locked;
                }
                
                dayItems[i].Setup(rewards[i], state);
            }
            
            // Update current reward display
            DailyReward todayReward = DailyRewardManager.Instance.TodayReward;
            
            if (currentRewardText != null)
            {
                currentRewardText.text = todayReward?.GetDescription() ?? "";
            }
            
            if (currentRewardIcon != null && todayReward?.icon != null)
            {
                currentRewardIcon.sprite = todayReward.icon;
            }
            
            // Update streak
            if (streakText != null)
            {
                streakText.text = $"Streak: {streak} days";
            }
            
            // Update claim button
            if (claimButton != null)
            {
                claimButton.gameObject.SetActive(canClaim);
            }
            
            // Update timer
            if (timerPanel != null)
            {
                timerPanel.SetActive(!canClaim);
            }
        }
        
        private void UpdateTimer()
        {
            if (DailyRewardManager.Instance == null) return;
            if (DailyRewardManager.Instance.CanClaim) return;
            
            if (timerText != null)
            {
                System.TimeSpan timeRemaining = DailyRewardManager.Instance.GetTimeUntilNextReward();
                timerText.text = $"Next reward in: {Utilities.FormatTimeSpan(timeRemaining)}";
            }
        }
        
        private void OnClaimClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            
            if (DailyRewardManager.Instance != null && DailyRewardManager.Instance.ClaimReward())
            {
                AudioManager.Instance?.PlayReward();
                UpdateDisplay();
            }
        }
        
        private void OnCloseClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            Hide();
        }
    }
    
    /// <summary>
    /// State of a daily reward day
    /// </summary>
    public enum DayState
    {
        Locked,
        Available,
        Claimed
    }
    
    /// <summary>
    /// Individual day UI in daily rewards
    /// </summary>
    [System.Serializable]
    public class DailyRewardDayUI
    {
        public GameObject dayObject;
        public TextMeshProUGUI dayNumberText;
        public TextMeshProUGUI rewardText;
        public Image rewardIcon;
        public Image backgroundImage;
        public GameObject claimedOverlay;
        public GameObject availableHighlight;
        
        [Header("═══ STATE COLORS ═══")]
        public Color lockedColor = new Color(0.5f, 0.5f, 0.5f, 1f);
        public Color availableColor = new Color(0.2f, 0.8f, 0.2f, 1f);
        public Color claimedColor = new Color(0.3f, 0.3f, 0.3f, 1f);
        
        public void Setup(DailyReward reward, DayState state)
        {
            // Day number
            if (dayNumberText != null)
            {
                dayNumberText.text = $"Day {reward.day}";
            }
            
            // Reward text
            if (rewardText != null)
            {
                rewardText.text = reward.GetDescription();
            }
            
            // Reward icon
            if (rewardIcon != null && reward.icon != null)
            {
                rewardIcon.sprite = reward.icon;
            }
            
            // State visuals
            switch (state)
            {
                case DayState.Locked:
                    if (backgroundImage != null) backgroundImage.color = lockedColor;
                    if (claimedOverlay != null) claimedOverlay.SetActive(false);
                    if (availableHighlight != null) availableHighlight.SetActive(false);
                    break;
                    
                case DayState.Available:
                    if (backgroundImage != null) backgroundImage.color = availableColor;
                    if (claimedOverlay != null) claimedOverlay.SetActive(false);
                    if (availableHighlight != null) availableHighlight.SetActive(true);
                    break;
                    
                case DayState.Claimed:
                    if (backgroundImage != null) backgroundImage.color = claimedColor;
                    if (claimedOverlay != null) claimedOverlay.SetActive(true);
                    if (availableHighlight != null) availableHighlight.SetActive(false);
                    break;
            }
        }
    }
}