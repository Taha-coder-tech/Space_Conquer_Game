using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace SpaceConquest
{
    /// <summary>
    /// Main gameplay UI - shows coins, diamonds, level, pause button
    /// </summary>
    public class GameplayUI : UIScreen
    {
        [Header("═══ UI REFERENCES ═══")]
        [SerializeField] private TextMeshProUGUI coinsText;
        [SerializeField] private TextMeshProUGUI diamondsText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private Button pauseButton;
        [SerializeField] private GameObject pausePanel;
        
        [Header("═══ WIN/LOSE PANELS ═══")]
        [SerializeField] private GameObject winPanel;
        [SerializeField] private GameObject losePanel;
        [SerializeField] private TextMeshProUGUI winCoinsText;
        [SerializeField] private TextMeshProUGUI winDiamondsText;
        
        private bool isPaused = false;
        
        protected override void OnShown()
        {
            // Subscribe to events
            if (CurrencyManager.Instance != null)
            {
                CurrencyManager.Instance.OnCoinsChanged += UpdateCoinsDisplay;
                CurrencyManager.Instance.OnDiamondsChanged += UpdateDiamondsDisplay;
            }
            
            // Setup buttons
            if (pauseButton != null)
                pauseButton.onClick.AddListener(TogglePause);
            
            // Hide panels
            if (pausePanel != null) pausePanel.SetActive(false);
            if (winPanel != null) winPanel.SetActive(false);
            if (losePanel != null) losePanel.SetActive(false);
            
            // Initial update
            UpdateUI();
        }
        
        protected override void OnHidden()
        {
            // Unsubscribe from events
            if (CurrencyManager.Instance != null)
            {
                CurrencyManager.Instance.OnCoinsChanged -= UpdateCoinsDisplay;
                CurrencyManager.Instance.OnDiamondsChanged -= UpdateDiamondsDisplay;
            }
        }
        
        private void Update()
        {
            if (!IsVisible) return;
            
            // Update UI every frame
            UpdateUI();
            
            // Check for win/lose
            CheckGameState();
        }
        
        private void UpdateUI()
        {
            // Update currency
            if (CurrencyManager.Instance != null)
            {
                if (coinsText != null)
                    coinsText.text = CurrencyManager.Instance.Coins.ToString();
                
                if (diamondsText != null)
                    diamondsText.text = CurrencyManager.Instance.Diamonds.ToString();
            }
            
            // Update level
            if (levelText != null && GameManager.Instance != null)
            {
                levelText.text = $"Level {GameManager.Instance.CurrentLevel}";
            }
        }
        
        private void UpdateCoinsDisplay(int coins)
        {
            if (coinsText != null)
                coinsText.text = coins.ToString();
        }
        
        private void UpdateDiamondsDisplay(int diamonds)
        {
            if (diamondsText != null)
                diamondsText.text = diamonds.ToString();
        }
        
        private void CheckGameState()
        {
            if (GameManager.Instance == null) return;
            
            GameState state = GameManager.Instance.CurrentState;
            
            if (state == GameState.Won && winPanel != null && !winPanel.activeSelf)
            {
                ShowWinPanel();
            }
            else if (state == GameState.Lost && losePanel != null && !losePanel.activeSelf)
            {
                ShowLosePanel();
            }
        }
        
        private void ShowWinPanel()
        {
            if (winPanel == null) return;
            
            winPanel.SetActive(true);
            Time.timeScale = 0f;
            
            // Show rewards
            if (CurrencyManager.Instance != null)
            {
                int coins = 50; // Base reward
                int diamonds = 5;
                
                if (winCoinsText != null)
                    winCoinsText.text = $"+{coins}";
                
                if (winDiamondsText != null)
                    winDiamondsText.text = $"+{diamonds}";
                
                // Award currency
                CurrencyManager.Instance.AddCoins(coins);
                CurrencyManager.Instance.AddDiamonds(diamonds);
            }
        }
        
        private void ShowLosePanel()
        {
            if (losePanel == null) return;
            
            losePanel.SetActive(true);
            Time.timeScale = 0f;
        }
        
        private void TogglePause()
        {
            isPaused = !isPaused;
            
            if (pausePanel != null)
                pausePanel.SetActive(isPaused);
            
            Time.timeScale = isPaused ? 0f : 1f;
        }
        
        public void OnResumeButton()
        {
            isPaused = false;
            if (pausePanel != null)
                pausePanel.SetActive(false);
            Time.timeScale = 1f;
        }
        
        public void OnRestartButton()
        {
            Time.timeScale = 1f;
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
            );
        }
        
        public void OnNextLevelButton()
        {
            Time.timeScale = 1f;
            
            if (GameManager.Instance != null)
            {
                int nextLevel = GameManager.Instance.CurrentLevel + 1;
                GameManager.Instance.SetCurrentLevel(nextLevel);
            }
            
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
            );
        }
    }
}
