// Location: Assets/Scripts/Data/ShipSkinData.cs
using UnityEngine;

namespace SpaceConquest
{
    /// <summary>
    /// ScriptableObject containing ship skin data
    /// Create instances: Right-click > Create > SpaceConquest > Ship Skin
    /// </summary>
    [CreateAssetMenu(fileName = "NewShipSkin", menuName = "SpaceConquest/Ship Skin")]
    public class ShipSkinData : ScriptableObject
    {
        [Header("═══ IDENTITY ═══")]
        public string skinID = "ship_default";
        public string skinName = "Default Ship";
        
        [TextArea(2, 3)]
        public string description = "Standard issue spacecraft.";
        
        [Header("═══ VISUAL ═══")]
        public Sprite shipSprite;
        public Sprite iconSprite;
        
        [Tooltip("Color tint for the trail")]
        public Color trailColor = Color.cyan;
        
        [Header("═══ RARITY ═══")]
        public CardRarity rarity = CardRarity.Common;
        
        [Header("═══ UNLOCK ═══")]
        public bool unlockedByDefault = false;
        public bool unlockWithAd = false;
        
        [Tooltip("Cost in coins (0 = can't buy with coins)")]
        public int costCoins = 0;
        
        [Tooltip("Cost in diamonds (0 = can't buy with diamonds)")]
        public int costDiamonds = 0;
        
        /// <summary>
        /// Get the color associated with this rarity
        /// </summary>
        public Color GetRarityColor()
        {
            return rarity switch
            {
                CardRarity.Common => new Color(0.7f, 0.7f, 0.7f),      // Gray
                CardRarity.Uncommon => new Color(0.2f, 0.8f, 0.2f),    // Green
                CardRarity.Rare => new Color(0.2f, 0.4f, 1f),          // Blue
                CardRarity.Epic => new Color(0.6f, 0.2f, 0.8f),        // Purple
                CardRarity.Legendary => new Color(1f, 0.8f, 0f),       // Gold
                _ => Color.white
            };
        }
    }
}