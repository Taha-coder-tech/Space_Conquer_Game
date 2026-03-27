// Location: Assets/Scripts/UI/CardUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

namespace SpaceConquest
{
    /// <summary>
    /// Card selection interface with flip animation
    /// </summary>
    public class CardUI : UIScreen
    {
        [Header("═══ CARDS ═══")]
        [SerializeField] private List<CardItemUI> cardItems;
        
        [Header("═══ INFO ═══")]
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI picksRemainingText;
        [SerializeField] private TextMeshProUGUI instructionText;
        
        [Header("═══ BUTTONS ═══")]
        [SerializeField] private Button extraPickAdButton;
        [SerializeField] private Button closeButton;
        
        [Header("═══ ANIMATION ═══")]
        [SerializeField] private float flipDuration = 0.5f;
        
        private int pickedCount = 0;
        
        protected override void Awake()
        {
            base.Awake();
            
            extraPickAdButton?.onClick.AddListener(OnExtraPickAdClicked);
            closeButton?.onClick.AddListener(OnCloseClicked);
            
            // Initialize card items
            for (int i = 0; i < cardItems.Count; i++)
            {
                int index = i;
                cardItems[i].Initialize(index, OnCardClicked);
            }
        }
        
        protected override void OnShown()
        {
            base.OnShown();
            
            pickedCount = 0;
            
            if (CardManager.Instance != null)
            {
                CardManager.Instance.OnCardPicked += HandleCardPicked;
            }
            
            UpdateDisplay();
        }
        
        protected override void OnHidden()
        {
            base.OnHidden();
            
            if (CardManager.Instance != null)
            {
                CardManager.Instance.OnCardPicked -= HandleCardPicked;
            }
        }
        
        private void UpdateDisplay()
        {
            if (CardManager.Instance == null) return;
            
            List<CardData> cards = CardManager.Instance.CurrentCards;
            int picksRemaining = CardManager.Instance.PicksRemaining;
            
            // Update title
            if (titleText != null)
            {
                titleText.text = "PICK YOUR REWARD!";
            }
            
            // Update picks remaining
            if (picksRemainingText != null)
            {
                picksRemainingText.text = $"Picks: {picksRemaining}";
            }
            
            // Update instruction
            if (instructionText != null)
            {
                if (picksRemaining > 0)
                {
                    instructionText.text = "Tap a card to reveal your reward!";
                }
                else
                {
                    instructionText.text = "All picks used!";
                }
            }
            
            // Update cards
            for (int i = 0; i < cardItems.Count && i < cards.Count; i++)
            {
                cardItems[i].Setup(cards[i], picksRemaining > 0);
            }
            
            // Hide extra cards
            for (int i = cards.Count; i < cardItems.Count; i++)
            {
                cardItems[i].gameObject.SetActive(false);
            }
            
            // Update extra pick button
            if (extraPickAdButton != null)
            {
                bool hasUnrevealedCards = false;
                foreach (var card in cards)
                {
                    if (!card.isRevealed)
                    {
                        hasUnrevealedCards = true;
                        break;
                    }
                }
                
                extraPickAdButton.gameObject.SetActive(picksRemaining <= 0 && hasUnrevealedCards);
            }
            
            // Update close button
            if (closeButton != null)
            {
                closeButton.interactable = true;
            }
        }
        
        private void OnCardClicked(int cardIndex)
        {
            if (CardManager.Instance == null) return;
            if (CardManager.Instance.PicksRemaining <= 0) return;
            
            CardData card = CardManager.Instance.PickCard(cardIndex);
            
            if (card.isRevealed)
            {
                // Animate card flip
                StartCoroutine(FlipCard(cardIndex, card));
            }
        }
        
        private IEnumerator FlipCard(int index, CardData card)
        {
            CardItemUI cardItem = cardItems[index];
            
            // Flip to 90 degrees (edge-on)
            float elapsed = 0f;
            float halfDuration = flipDuration / 2f;
            
            while (elapsed < halfDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / halfDuration;
                float scaleX = Mathf.Lerp(1f, 0f, t);
                cardItem.transform.localScale = new Vector3(scaleX, 1f, 1f);
                yield return null;
            }
            
            // Switch to revealed state
            cardItem.ShowRevealed(card);
            AudioManager.Instance?.PlayCardFlip();
            
            // Flip back
            elapsed = 0f;
            
            while (elapsed < halfDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / halfDuration;
                float scaleX = Mathf.Lerp(0f, 1f, t);
                cardItem.transform.localScale = new Vector3(scaleX, 1f, 1f);
                yield return null;
            }
            
            cardItem.transform.localScale = Vector3.one;
            
            AudioManager.Instance?.PlayReward();
            
            UpdateDisplay();
        }
        
        private void HandleCardPicked(CardData card)
        {
            pickedCount++;
        }
        
        private void OnExtraPickAdClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            
            // In real implementation, show ad first
            // Then allow picking with CardManager.Instance.PickCardWithAd()
            #if UNITY_EDITOR
            UIManager.Instance?.ShowPopup("Watch ad for extra pick!");
            #endif
        }
        
        private void OnCloseClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            
            CardManager.Instance?.CloseCardSelection();
            Hide();
            
            // Go to next level
            GameManager.Instance?.NextLevel();
        }
    }
    
    /// <summary>
    /// Individual card item UI
    /// </summary>
    [System.Serializable]
    public class CardItemUI : MonoBehaviour
    {
        [Header("═══ UI ELEMENTS ═══")]
        [SerializeField] private GameObject cardBack;
        [SerializeField] private GameObject cardFront;
        [SerializeField] private Image rarityBorder;
        [SerializeField] private TextMeshProUGUI rewardText;
        [SerializeField] private Image rewardIcon;
        [SerializeField] private Button cardButton;
        
        private int cardIndex;
        private System.Action<int> onClickCallback;
        private CardData cardData;
        
        public void Initialize(int index, System.Action<int> onClick)
        {
            cardIndex = index;
            onClickCallback = onClick;
            
            if (cardButton != null)
            {
                cardButton.onClick.AddListener(OnClicked);
            }
        }
        
        public void Setup(CardData data, bool canPick)
        {
            cardData = data;
            gameObject.SetActive(true);
            
            if (data.isRevealed)
            {
                ShowRevealed(data);
            }
            else
            {
                ShowHidden();
            }
            
            if (cardButton != null)
            {
                cardButton.interactable = !data.isRevealed && canPick;
            }
        }
        
        public void ShowHidden()
        {
            if (cardBack != null) cardBack.SetActive(true);
            if (cardFront != null) cardFront.SetActive(false);
        }
        
        public void ShowRevealed(CardData data)
        {
            if (cardBack != null) cardBack.SetActive(false);
            if (cardFront != null) cardFront.SetActive(true);
            
            // Rarity border color
            if (rarityBorder != null)
            {
                rarityBorder.color = data.GetRarityColor();
            }
            
            // Reward text
            if (rewardText != null)
            {
                rewardText.text = data.GetDescription();
            }
        }
        
        private void OnClicked()
        {
            onClickCallback?.Invoke(cardIndex);
        }
    }
}