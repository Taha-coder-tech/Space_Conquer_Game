// Location: Assets/Scripts/UI/ShopItemUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SpaceConquest
{
    /// <summary>
    /// Individual shop item display
    /// </summary>
    public class ShopItemUI : MonoBehaviour
    {
        [Header("═══ UI ELEMENTS ═══")]
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI priceText;
        [SerializeField] private Button purchaseButton;
        [SerializeField] private Image currencyIcon;
        
        [Header("═══ CURRENCY SPRITES ═══")]
        [SerializeField] private Sprite coinSprite;
        [SerializeField] private Sprite diamondSprite;
        
        private ShopItem item;
        private bool usesCoins;
        
        private void Awake()
        {
            purchaseButton?.onClick.AddListener(OnPurchaseClicked);
        }
        
        public void Setup(ShopItem shopItem, bool useCoins)
        {
            item = shopItem;
            usesCoins = useCoins;
            
            // Set icon
            if (iconImage != null && shopItem.icon != null)
            {
                iconImage.sprite = shopItem.icon;
            }
            
            // Set name
            if (nameText != null)
            {
                nameText.text = shopItem.displayName;
            }
            
            // Set price
            int price = useCoins ? shopItem.costCoins : shopItem.costDiamonds;
            if (priceText != null)
            {
                priceText.text = Utilities.FormatNumber(price);
            }
            
            // Set currency icon
            if (currencyIcon != null)
            {
                currencyIcon.sprite = useCoins ? coinSprite : diamondSprite;
            }
            
            // Update button state
            UpdateButtonState();
        }
        
        private void UpdateButtonState()
        {
            if (purchaseButton == null) return;
            
            bool canAfford = false;
            
            if (usesCoins)
            {
                canAfford = CurrencyManager.Instance?.HasCoins(item.costCoins) ?? false;
            }
            else
            {
                canAfford = CurrencyManager.Instance?.HasDiamonds(item.costDiamonds) ?? false;
            }
            
            purchaseButton.interactable = canAfford;
        }
        
        private void OnPurchaseClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            
            bool success = false;
            
            if (usesCoins)
            {
                success = ShopManager.Instance?.PurchaseWithCoins(item.itemId) ?? false;
            }
            else
            {
                success = ShopManager.Instance?.PurchaseWithDiamonds(item.itemId) ?? false;
            }
            
            if (success)
            {
                AudioManager.Instance?.PlayPurchase();
                UIManager.Instance?.ShowPopup("Purchase successful!");
                UpdateButtonState();
            }
            else
            {
                AudioManager.Instance?.PlayError();
            }
        }
    }
}