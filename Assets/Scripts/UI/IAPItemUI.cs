// Location: Assets/Scripts/UI/IAPItemUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SpaceConquest
{
    /// <summary>
    /// Individual IAP item display
    /// </summary>
    public class IAPItemUI : MonoBehaviour
    {
        [Header("═══ UI ELEMENTS ═══")]
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI priceText;
        [SerializeField] private Button purchaseButton;
        [SerializeField] private GameObject bestValueBadge;
        
        private IAPItem item;
        
        private void Awake()
        {
            purchaseButton?.onClick.AddListener(OnPurchaseClicked);
        }
        
        public void Setup(IAPItem iapItem)
        {
            item = iapItem;
            
            // Set icon
            if (iconImage != null && iapItem.icon != null)
            {
                iconImage.sprite = iapItem.icon;
            }
            
            // Set name
            if (nameText != null)
            {
                nameText.text = iapItem.displayName;
            }
            
            // Set price
            if (priceText != null)
            {
                priceText.text = $"${iapItem.priceUSD:F2}";
            }
            
            // Show best value badge for starter pack or biggest diamond pack
            if (bestValueBadge != null)
            {
                bool isBestValue = iapItem.itemType == IAPItemType.StarterPack || 
                                   (iapItem.itemType == IAPItemType.Diamonds && iapItem.amount >= 2000);
                bestValueBadge.SetActive(isBestValue);
            }
        }
        
        private void OnPurchaseClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            ShopManager.Instance?.InitiateIAP(item.productId);
        }
    }
}