// Location: Assets/Scripts/UI/UpgradeUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

namespace SpaceConquest
{
    /// <summary>
    /// Upgrade menu for ship speed, starting ships, and production
    /// </summary>
    public class UpgradeUI : UIScreen
    {
        [Header("═══ CURRENCY DISPLAY ═══")]
        [SerializeField] private TextMeshProUGUI coinsText;
        
        [Header("═══ UPGRADE ITEMS ═══")]
        [SerializeField] private UpgradeItemUI shipSpeedUpgrade;
        [SerializeField] private UpgradeItemUI startingShipsUpgrade;
        [SerializeField] private UpgradeItemUI productionSpeedUpgrade;
        
        [Header("═══ BUTTONS ═══")]
        [SerializeField] private Button closeButton;
        
        protected override void Awake()
        {
            base.Awake();
            
            closeButton?.onClick.AddListener(OnCloseClicked);
        }
        
        protected override void OnShown()
        {
            base.OnShown();
            
            // Subscribe to events
            if (CurrencyManager.Instance != null)
            {
                CurrencyManager.Instance.OnCoinsChanged += UpdateCoins;
            }
            
            if (UpgradeManager.Instance != null)
            {
                UpgradeManager.Instance.OnUpgradePurchased += HandleUpgradePurchased;
            }
            
            // Update displays
            UpdateCoins(CurrencyManager.Instance?.Coins ?? 0);
            UpdateAllUpgrades();
        }
        
        protected override void OnHidden()
        {
            base.OnHidden();
            
            if (CurrencyManager.Instance != null)
            {
                CurrencyManager.Instance.OnCoinsChanged -= UpdateCoins;
            }
            
            if (UpgradeManager.Instance != null)
            {
                UpgradeManager.Instance.OnUpgradePurchased -= HandleUpgradePurchased;
            }
        }
        
        private void UpdateCoins(int amount)
        {
            if (coinsText != null)
            {
                coinsText.text = Utilities.FormatNumber(amount);
            }
            
            // Update button states
            UpdateAllUpgrades();
        }
        
        private void UpdateAllUpgrades()
        {
            shipSpeedUpgrade?.UpdateDisplay(UpgradeType.ShipSpeed);
            startingShipsUpgrade?.UpdateDisplay(UpgradeType.StartingShips);
            productionSpeedUpgrade?.UpdateDisplay(UpgradeType.ProductionSpeed);
        }
        
        private void HandleUpgradePurchased(UpgradeType type, int newLevel)
        {
            AudioManager.Instance?.PlayUpgrade();
            UpdateAllUpgrades();
        }
        
        private void OnCloseClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.GoBack();
        }
    }
    
    /// <summary>
    /// Individual upgrade item display
    /// </summary>
    [System.Serializable]
    public class UpgradeItemUI
    {
        [Header("═══ UI ELEMENTS ═══")]
        public TextMeshProUGUI nameText;
        public TextMeshProUGUI descriptionText;
        public TextMeshProUGUI levelText;
        public TextMeshProUGUI currentValueText;
        public TextMeshProUGUI nextValueText;
        public TextMeshProUGUI costText;
        public Slider progressSlider;
        public Button upgradeButton;
        public Image iconImage;
        
        private UpgradeType upgradeType;
        
        public void Initialize(UpgradeType type)
        {
            upgradeType = type;
            
            if (upgradeButton != null)
            {
                upgradeButton.onClick.AddListener(OnUpgradeClicked);
            }
        }
        
        public void UpdateDisplay(UpgradeType type)
        {
            upgradeType = type;
            
            if (UpgradeManager.Instance == null) return;
            
            UpgradeData data = UpgradeManager.Instance.GetUpgradeData(type);
            if (data == null) return;
            
            int currentLevel = UpgradeManager.Instance.GetUpgradeLevel(type);
            int maxLevel = data.maxLevel;
            bool isMaxed = currentLevel >= maxLevel;
            int cost = UpgradeManager.Instance.GetUpgradeCost(type);
            
            // Update name
            if (nameText != null)
            {
                nameText.text = data.upgradeName;
            }
            
            // Update description
            if (descriptionText != null)
            {
                descriptionText.text = data.description;
            }
            
            // Update level
            if (levelText != null)
            {
                levelText.text = $"Level {currentLevel}/{maxLevel}";
            }
            
            // Update current value
            if (currentValueText != null)
            {
                currentValueText.text = UpgradeManager.Instance.GetCurrentValueString(type);
            }
            
            // Update next value
            if (nextValueText != null)
            {
                nextValueText.text = UpgradeManager.Instance.GetNextValueString(type);
            }
            
            // Update cost
            if (costText != null)
            {
                if (isMaxed)
                {
                    costText.text = "MAX";
                }
                else
                {
                    costText.text = Utilities.FormatNumber(cost);
                }
            }
            
            // Update progress slider
            if (progressSlider != null)
            {
                progressSlider.value = (float)currentLevel / maxLevel;
            }
            
            // Update button
            if (upgradeButton != null)
            {
                bool canAfford = UpgradeManager.Instance.CanAffordUpgrade(type);
                upgradeButton.interactable = !isMaxed && canAfford;
            }
        }
        
        private void OnUpgradeClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            UpgradeManager.Instance?.PurchaseUpgrade(upgradeType);
        }
    }
}