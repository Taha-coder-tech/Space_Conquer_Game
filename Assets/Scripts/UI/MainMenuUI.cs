// Location: Assets/Scripts/UI/MainMenuUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SpaceConquest
{
/// <summary>
/// Main menu user interface
/// </summary>
public class MainMenuUI : UIScreen
    {
        [Header("═══ BUTTONS ═══")]
        [SerializeField] private Button playButton;
        [SerializeField] private Button shipsButton;
        [SerializeField] private Button upgradesButton;
        [SerializeField] private Button planetsButton;
        [SerializeField] private Button abilitiesButton;
        [SerializeField] private Button shopButton;
        [SerializeField] private Button cardsButton;
        [SerializeField] private Button chestsButton;
        [SerializeField] private Button dailyRewardButton;
        [SerializeField] private Button spinWheelButton;
        [SerializeField] private Button settingsButton;
        [Header("═══ CURRENCY DISPLAY ═══")]
        [SerializeField] private TextMeshProUGUI coinsText;
        [SerializeField] private TextMeshProUGUI diamondsText;
        
        [Header("═══ NOTIFICATIONS ═══")]
        [SerializeField] private GameObject dailyRewardNotification;
        [SerializeField] private GameObject spinWheelNotification;
        [SerializeField] private GameObject cardsNotification;
        
        protected override void Awake()
        {
            base.Awake();
            
            // Setup button listeners
            playButton?.onClick.AddListener(OnPlayClicked);
            shipsButton?.onClick.AddListener(OnShipsClicked);
            upgradesButton?.onClick.AddListener(OnUpgradesClicked);
            planetsButton?.onClick.AddListener(OnPlanetsClicked);
            abilitiesButton?.onClick.AddListener(OnAbilitiesClicked);
            shopButton?.onClick.AddListener(OnShopClicked);
            cardsButton?.onClick.AddListener(OnCardsClicked);
            chestsButton?.onClick.AddListener(OnChestsClicked);
            dailyRewardButton?.onClick.AddListener(OnDailyRewardClicked);
            spinWheelButton?.onClick.AddListener(OnSpinWheelClicked);
            settingsButton?.onClick.AddListener(OnSettingsClicked);
        }
        
        protected override void OnShown()
        {
            base.OnShown();
            
            // Subscribe to currency changes
            if (CurrencyManager.Instance != null)
            {
                CurrencyManager.Instance.OnCoinsChanged += UpdateCoins;
                CurrencyManager.Instance.OnDiamondsChanged += UpdateDiamonds;
            }
            
            // Update displays
            UpdateCurrency();
            UpdateNotifications();
            
            // Check for daily reward
            CheckDailyReward();
        }
        
        protected override void OnHidden()
        {
            base.OnHidden();
            
            // Unsubscribe
            if (CurrencyManager.Instance != null)
            {
                CurrencyManager.Instance.OnCoinsChanged -= UpdateCoins;
                CurrencyManager.Instance.OnDiamondsChanged -= UpdateDiamonds;
            }
        }
        
        // ═══════════════════════════════════════════
        // BUTTON HANDLERS
        // ═══════════════════════════════════════════
        
        private void OnPlayClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            
            // Start from current level
            int currentLevel = SaveManager.Instance?.CurrentSaveData?.highestLevel ?? 1;
            GameManager.Instance?.StartLevel(currentLevel);
            SceneController.Instance?.LoadGameplay();
        }
        
        private void OnShipsClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            // Show ship skins screen (would be implemented)
            UIManager.Instance?.ShowPopup("Ship Skins - Coming Soon!");
        }
        
        private void OnUpgradesClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.ShowUpgrades();
        }
        
        private void OnPlanetsClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            // Show planet themes screen (would be implemented)
            UIManager.Instance?.ShowPopup("Planet Themes - Coming Soon!");
        }
        
        private void OnAbilitiesClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            // Show abilities screen (would be implemented)
            UIManager.Instance?.ShowPopup("Abilities - Coming Soon!");
        }
        
        private void OnShopClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.ShowShop();
        }
        
        private void OnCardsClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            
            if (CardManager.Instance != null && CardManager.Instance.AreCardsReady)
            {
                UIManager.Instance?.ShowCards();
            }
            else
            {
                UIManager.Instance?.ShowPopup("Complete levels to fill card progress!");
            }
        }
        
        private void OnChestsClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.ShowShop(); // Chests are in shop
        }
        
        private void OnDailyRewardClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.ShowDailyReward();
        }
        
        private void OnSpinWheelClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.ShowSpinWheel();
        }
        
        private void OnSettingsClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.ShowSettings();
        }
        
        // ═══════════════════════════════════════════
        // CURRENCY UPDATES
        // ═══════════════════════════════════════════
        
        private void UpdateCurrency()
        {
            UpdateCoins(CurrencyManager.Instance?.Coins ?? 0);
            UpdateDiamonds(CurrencyManager.Instance?.Diamonds ?? 0);
        }
        
        private void UpdateCoins(int amount)
        {
            if (coinsText != null)
            {
                coinsText.text = Utilities.FormatNumber(amount);
            }
        }
        
        private void UpdateDiamonds(int amount)
        {
            if (diamondsText != null)
            {
                diamondsText.text = Utilities.FormatNumber(amount);
            }
        }
        
        // ═══════════════════════════════════════════
        // NOTIFICATIONS
        // ═══════════════════════════════════════════
        
        private void UpdateNotifications()
        {
            // Daily reward notification
            if (dailyRewardNotification != null)
            {
                bool canClaim = DailyRewardManager.Instance?.CanClaim ?? false;
                dailyRewardNotification.SetActive(canClaim);
            }
            
            // Spin wheel notification
            if (spinWheelNotification != null)
            {
                bool canSpin = SpinWheelManager.Instance?.CanFreeSpin ?? false;
                spinWheelNotification.SetActive(canSpin);
            }
            
            // Cards notification
            if (cardsNotification != null)
            {
                bool cardsReady = CardManager.Instance?.AreCardsReady ?? false;
                cardsNotification.SetActive(cardsReady);
            }
        }
        
        private void CheckDailyReward()
        {
            if (DailyRewardManager.Instance != null)
            {
                DailyRewardManager.Instance.CheckNewDay();
                
                if (DailyRewardManager.Instance.CanClaim)
                {
                    // Auto-show daily reward popup
                    UIManager.Instance?.ShowDailyReward();
                }
            }
        }
    }
}    