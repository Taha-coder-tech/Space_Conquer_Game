// Location: Assets/Scripts/UI/ChestItemUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SpaceConquest
{
    /// <summary>
    /// Individual chest item display in shop
    /// </summary>
    public class ChestItemUI : MonoBehaviour
    {
        [Header("═══ UI ELEMENTS ═══")]
        [SerializeField] private Image chestIconImage;
        [SerializeField] private TextMeshProUGUI chestNameText;
        [SerializeField] private TextMeshProUGUI cardCountText;
        [SerializeField] private TextMeshProUGUI guaranteedRarityText;
        [SerializeField] private Button buyWithCoinsButton;
        [SerializeField] private Button buyWithDiamondsButton;
        [SerializeField] private TextMeshProUGUI coinPriceText;
        [SerializeField] private TextMeshProUGUI diamondPriceText;
        
        private ChestConfig config;
        
        private void Awake()
        {
            buyWithCoinsButton?.onClick.AddListener(OnBuyWithCoinsClicked);
            buyWithDiamondsButton?.onClick.AddListener(OnBuyWithDiamondsClicked);
        }
        
        public void Setup(ChestConfig chestConfig)
        {
            config = chestConfig;
            
            // Set icon
            if (chestIconImage != null && chestConfig.chestIcon != null)
            {
                chestIconImage.sprite = chestConfig.chestIcon;
            }
            
            // Set name
            if (chestNameText != null)
            {
                chestNameText.text = $"{chestConfig.chestType} Chest";
            }
            
            // Set card count
            if (cardCountText != null)
            {
                cardCountText.text = $"{chestConfig.cardCount} Cards";
            }
            
            // Set guaranteed rarity
            if (guaranteedRarityText != null)
            {
                guaranteedRarityText.text = $"Guaranteed {chestConfig.guaranteedRarity}";
                guaranteedRarityText.color = GetRarityColor(chestConfig.guaranteedRarity);
            }
            
            // Set prices
            if (coinPriceText != null)
            {
                coinPriceText.text = Utilities.FormatNumber(chestConfig.costCoins);
            }
            
            if (diamondPriceText != null)
            {
                diamondPriceText.text = Utilities.FormatNumber(chestConfig.costDiamonds);
            }
            
            // Update button states
            UpdateButtonStates();
        }
        
        private void UpdateButtonStates()
        {
            if (buyWithCoinsButton != null)
            {
                bool canUseCoins = config.costCoins > 0;
                buyWithCoinsButton.gameObject.SetActive(canUseCoins);
                
                if (canUseCoins)
                {
                    bool canAfford = CurrencyManager.Instance?.HasCoins(config.costCoins) ?? false;
                    buyWithCoinsButton.interactable = canAfford;
                }
            }
            
            if (buyWithDiamondsButton != null)
            {
                bool canUseDiamonds = config.costDiamonds > 0;
                buyWithDiamondsButton.gameObject.SetActive(canUseDiamonds);
                
                if (canUseDiamonds)
                {
                    bool canAfford = CurrencyManager.Instance?.HasDiamonds(config.costDiamonds) ?? false;
                    buyWithDiamondsButton.interactable = canAfford;
                }
            }
        }
        
        private void OnBuyWithCoinsClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            
            bool success = ChestManager.Instance?.PurchaseWithCoins(config.chestType) ?? false;
            
            if (success)
            {
                AudioManager.Instance?.PlayChestOpen();
                UpdateButtonStates();
            }
            else
            {
                AudioManager.Instance?.PlayError();
                UIManager.Instance?.ShowPopup("Not enough coins!");
            }
        }
        
        private void OnBuyWithDiamondsClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            
            bool success = ChestManager.Instance?.PurchaseWithDiamonds(config.chestType) ?? false;
            
            if (success)
            {
                AudioManager.Instance?.PlayChestOpen();
                UpdateButtonStates();
            }
            else
            {
                AudioManager.Instance?.PlayError();
                UIManager.Instance?.ShowPopup("Not enough diamonds!");
            }
        }
        
        private Color GetRarityColor(CardRarity rarity)
        {
            return rarity switch
            {
                CardRarity.Common => Constants.Colors.COMMON,
                CardRarity.Uncommon => Constants.Colors.UNCOMMON,
                CardRarity.Rare => Constants.Colors.RARE,
                CardRarity.Epic => Constants.Colors.EPIC,
                CardRarity.Legendary => Constants.Colors.LEGENDARY,
                _ => Color.white
            };
        }
    }
}