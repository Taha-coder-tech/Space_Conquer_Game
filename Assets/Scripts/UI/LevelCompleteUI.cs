// Location: Assets/Scripts/UI/LevelCompleteUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

namespace SpaceConquest
{
    /// <summary>
    /// Level complete/failed screen with results
    /// </summary>
    public class LevelCompleteUI : UIScreen
    {
        [Header("═══ WIN/LOSE PANELS ═══")]
        [SerializeField] private GameObject winPanel;
        [SerializeField] private GameObject losePanel;
        
        [Header("═══ WIN ELEMENTS ═══")]
        [SerializeField] private TextMeshProUGUI winTitleText;
        [SerializeField] private Image[] starImages;
        [SerializeField] private TextMeshProUGUI coinsEarnedText;
        [SerializeField] private TextMeshProUGUI diamondsEarnedText;
        [SerializeField] private Button nextLevelButton;
        [SerializeField] private Button replayButton;
        
        [Header("═══ LOSE ELEMENTS ═══")]
        [SerializeField] private TextMeshProUGUI loseTitleText;
        [SerializeField] private TextMeshProUGUI loseCoinsText;
        [SerializeField] private Button retryButton;
        [SerializeField] private Button continueWithCoinsButton;
        [SerializeField] private Button continueWithAdButton;
        [SerializeField] private TextMeshProUGUI continueCountText;
        
        [Header("═══ COMMON BUTTONS ═══")]
        [SerializeField] private Button mainMenuButton;
        
        [Header("═══ STAR SPRITES ═══")]
        [SerializeField] private Sprite starEmpty;
        [SerializeField] private Sprite starFilled;
        
        [Header("═══ ANIMATION ═══")]
        [SerializeField] private float starAnimationDelay = 0.3f;
        
        private int currentStars;
        private int continuesUsed = 0;
        private const int MAX_CONTINUES = 3;
        
        protected override void Awake()
        {
            base.Awake();
            
            // Win buttons
            nextLevelButton?.onClick.AddListener(OnNextLevelClicked);
            replayButton?.onClick.AddListener(OnReplayClicked);
            
            // Lose buttons
            retryButton?.onClick.AddListener(OnRetryClicked);
            continueWithCoinsButton?.onClick.AddListener(OnContinueWithCoinsClicked);
            continueWithAdButton?.onClick.AddListener(OnContinueWithAdClicked);
            
            // Common
            mainMenuButton?.onClick.AddListener(OnMainMenuClicked);
        }
        
        /// <summary>
        /// Setup the screen with results
        /// </summary>
        public void Setup(bool won, int stars, int coins, int diamonds)
        {
            currentStars = stars;
            
            if (won)
            {
                SetupWinScreen(stars, coins, diamonds);
            }
            else
            {
                SetupLoseScreen(coins);
            }
        }
        
        // ═══════════════════════════════════════════
        // WIN SCREEN
        // ═══════════════════════════════════════════
        
        private void SetupWinScreen(int stars, int coins, int diamonds)
        {
            if (winPanel != null) winPanel.SetActive(true);
            if (losePanel != null) losePanel.SetActive(false);
            
            if (winTitleText != null)
            {
                winTitleText.text = "LEVEL COMPLETE!";
            }
            
            // Setup star display
            StartCoroutine(AnimateStars(stars));
            
            // Setup rewards
            if (coinsEarnedText != null)
            {
                coinsEarnedText.text = $"+{coins}";
            }
            
            if (diamondsEarnedText != null)
            {
                diamondsEarnedText.text = $"+{diamonds}";
            }
        }
        
        private IEnumerator AnimateStars(int stars)
        {
            // Start with all empty
            for (int i = 0; i < starImages.Length; i++)
            {
                if (starImages[i] != null)
                {
                    starImages[i].sprite = starEmpty;
                    starImages[i].transform.localScale = Vector3.zero;
                }
            }
            
            // Animate filled stars
            for (int i = 0; i < stars && i < starImages.Length; i++)
            {
                if (starImages[i] != null)
                {
                    starImages[i].sprite = starFilled;
                    
                    // Scale animation
                    float elapsed = 0f;
                    float duration = 0.3f;
                    
                    while (elapsed < duration)
                    {
                        elapsed += Time.unscaledDeltaTime;
                        float t = elapsed / duration;
                        float scale = Mathf.Lerp(0f, 1.2f, t);
                        starImages[i].transform.localScale = Vector3.one * scale;
                        yield return null;
                    }
                    
                    // Bounce back
                    elapsed = 0f;
                    duration = 0.2f;
                    
                    while (elapsed < duration)
                    {
                        elapsed += Time.unscaledDeltaTime;
                        float t = elapsed / duration;
                        float scale = Mathf.Lerp(1.2f, 1f, t);
                        starImages[i].transform.localScale = Vector3.one * scale;
                        yield return null;
                    }
                    
                    starImages[i].transform.localScale = Vector3.one;
                    
                    AudioManager.Instance?.PlayReward();
                }
                
                yield return new WaitForSecondsRealtime(starAnimationDelay);
            }
            
            // Show remaining empty stars
            for (int i = stars; i < starImages.Length; i++)
            {
                if (starImages[i] != null)
                {
                    starImages[i].transform.localScale = Vector3.one;
                }
            }
        }
        
        // ═══════════════════════════════════════════
        // LOSE SCREEN
        // ═══════════════════════════════════════════
        
        private void SetupLoseScreen(int coins)
        {
            if (winPanel != null) winPanel.SetActive(false);
            if (losePanel != null) losePanel.SetActive(true);
            
            if (loseTitleText != null)
            {
                loseTitleText.text = "LEVEL FAILED";
            }
            
            if (loseCoinsText != null)
            {
                loseCoinsText.text = $"+{coins} coins";
            }
            
            // Update continue button states
            UpdateContinueButtons();
        }
        
        private void UpdateContinueButtons()
        {
            bool canContinue = continuesUsed < MAX_CONTINUES;
            
            if (continueWithCoinsButton != null)
            {
                continueWithCoinsButton.gameObject.SetActive(canContinue);
                continueWithCoinsButton.interactable = CurrencyManager.Instance?.HasCoins(Constants.Economy.CONTINUE_COST_COINS) ?? false;
            }
            
            if (continueWithAdButton != null)
            {
                continueWithAdButton.gameObject.SetActive(canContinue);
            }
            
            if (continueCountText != null)
            {
                continueCountText.text = $"({continuesUsed}/{MAX_CONTINUES})";
            }
        }
        
        // ═══════════════════════════════════════════
        // BUTTON HANDLERS
        // ═══════════════════════════════════════════
        
        private void OnNextLevelClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            
            // Check for card completion
            if (CardManager.Instance != null && CardManager.Instance.AreCardsReady)
            {
                Hide();
                UIManager.Instance?.ShowCards();
            }
            else
            {
                GameManager.Instance?.NextLevel();
            }
        }
        
        private void OnReplayClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            GameManager.Instance?.RestartLevel();
        }
        
        private void OnRetryClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            GameManager.Instance?.RestartLevel();
        }
        
        private void OnContinueWithCoinsClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            
            if (CurrencyManager.Instance != null && 
                CurrencyManager.Instance.SpendCoins(Constants.Economy.CONTINUE_COST_COINS))
            {
                ContinueLevel();
            }
            else
            {
                UIManager.Instance?.ShowPopup("Not enough coins!");
            }
        }
        
        private void OnContinueWithAdClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            
            // In real implementation, show ad first
            // For now, directly continue
            #if UNITY_EDITOR
            ContinueLevel();
            #else
            // Show ad, then call ContinueLevel() on completion
            #endif
        }
        
        private void ContinueLevel()
        {
            continuesUsed++;
            
            // Spawn rescue planet
            SpawnRescuePlanet();
            
            // Resume game
            GameManager.Instance?.SetGameState(GameState.Playing);
            Hide();
            UIManager.Instance?.ShowGameplayHUD();
        }
        
        private void SpawnRescuePlanet()
        {
            // This would create a special rescue planet that flies in
            // For now, just give player some ships on a random planet
            
            var playerPlanets = GameManager.Instance?.GetPlanetsByOwner(OwnerType.Player);
            if (playerPlanets != null && playerPlanets.Count > 0)
            {
                playerPlanets[0].AddShips(20);
            }
        }
        
        private void OnMainMenuClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            SceneController.Instance?.LoadMainMenu();
        }
    }
}