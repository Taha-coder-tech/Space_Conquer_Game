// Location: Assets/Scripts/UI/UIManager.cs
using UnityEngine;
using System;
using System.Collections.Generic;

namespace SpaceConquest
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("═══ UI SCREENS ═══")]
        [SerializeField] private MainMenuUI mainMenuUI;
        [SerializeField] private GameplayUI gameplayUI;
        [SerializeField] private PauseMenuUI pauseMenuUI;
        [SerializeField] private LevelCompleteUI levelCompleteUI;
        [SerializeField] private ShopUI shopUI;
        [SerializeField] private UpgradeUI upgradeUI;
        [SerializeField] private SettingsUI settingsUI;

        [Header("═══ POPUP SCREENS ═══")]
        [SerializeField] private DailyRewardUI dailyRewardUI;
        [SerializeField] private SpinWheelUI spinWheelUI;
        [SerializeField] private CardUI cardUI;
        [SerializeField] private PopupManager popupManager;

        [Header("═══ DEBUG ═══")]
        [SerializeField] private bool showDebugInfo = false;

        private UIScreen currentScreen;
        private Stack<UIScreen> screenHistory = new Stack<UIScreen>();

        public UIScreen CurrentScreen => currentScreen;
        public MainMenuUI MainMenu => mainMenuUI;
        public GameplayUI GameplayHUD => gameplayUI;
        public PopupManager Popup => popupManager;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeUI();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            GameEvents.OnGameStateChanged += HandleGameStateChanged;
            GameEvents.OnLevelCompleted += HandleLevelCompleted;
        }

        private void OnDestroy()
        {
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
            GameEvents.OnLevelCompleted -= HandleLevelCompleted;

            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void InitializeUI()
        {
            if (mainMenuUI != null) mainMenuUI.Hide();
            if (gameplayUI != null) gameplayUI.Hide();
            if (pauseMenuUI != null) pauseMenuUI.Hide();
            if (levelCompleteUI != null) levelCompleteUI.Hide();
            if (shopUI != null) shopUI.Hide();
            if (upgradeUI != null) upgradeUI.Hide();
            if (settingsUI != null) settingsUI.Hide();
            if (dailyRewardUI != null) dailyRewardUI.Hide();
            if (spinWheelUI != null) spinWheelUI.Hide();
            if (cardUI != null) cardUI.Hide();
        }

        public void ShowScreen(UIScreen screen, bool addToHistory = true)
        {
            if (screen == null) return;

            // Hide current screen
            if (currentScreen != null)
            {
                if (addToHistory)
                {
                    screenHistory.Push(currentScreen);
                }
                currentScreen.Hide(); // ← FIXED: Call Hide on currentScreen, not this
            }

            // Show new screen
            screen.Show(); // ← FIXED: Call Show on screen parameter, not this
            currentScreen = screen;

            if (showDebugInfo)
                Debug.Log($"[UIManager] Showing screen: {screen.GetType().Name}");
        }

        public void GoBack()
        {
            if (screenHistory.Count > 0)
            {
                UIScreen previousScreen = screenHistory.Pop();
                ShowScreen(previousScreen, false);
            }
            else
            {
                ShowMainMenu();
            }
        }

        public void ClearHistory()
        {
            screenHistory.Clear();
        }

        // ═══════════════════════════════════════════
        // CONVENIENCE METHODS
        // ═══════════════════════════════════════════

        public void ShowMainMenu()
        {
            ClearHistory();
            ShowScreen(mainMenuUI, false);
            AudioManager.Instance?.PlayMenuMusic();
        }

        public void ShowGameplayHUD()
        {
            ClearHistory();
            ShowScreen(gameplayUI, false);
        }

        public void ShowPauseMenu()
        {
            ShowScreen(pauseMenuUI, true);
        }

        public void ShowLevelComplete(bool won, int stars, int coins, int diamonds)
        {
            if (levelCompleteUI != null)
            {
                levelCompleteUI.Setup(won, stars, coins, diamonds);
                ShowScreen(levelCompleteUI, false);
            }
        }

        public void ShowShop()
        {
            ShowScreen(shopUI, true);
        }

        public void ShowUpgrades()
        {
            ShowScreen(upgradeUI, true);
        }

        public void ShowSettings()
        {
            ShowScreen(settingsUI, true);
        }

        // ═══════════════════════════════════════════
        // POPUPS
        // ═══════════════════════════════════════════

        public void ShowDailyReward()
        {
            if (dailyRewardUI != null)
            {
                dailyRewardUI.Show();
            }
        }

        public void ShowSpinWheel()
        {
            if (spinWheelUI != null)
            {
                spinWheelUI.Show();
            }
        }

        public void ShowCards()
        {
            if (cardUI != null)
            {
                cardUI.Show();
            }
        }

        public void ShowPopup(string message, Action onClose = null)
        {
            popupManager?.ShowPopup(message, onClose);
        }

        public void ShowConfirmation(string message, Action onConfirm, Action onCancel = null)
        {
            popupManager?.ShowConfirmation(message, onConfirm, onCancel);
        }

        // ═══════════════════════════════════════════
        // EVENT HANDLERS
        // ═══════════════════════════════════════════

        private void HandleGameStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.Playing:
                case GameState.BonusLevel:
                    ShowGameplayHUD();
                    break;

                case GameState.Paused:
                    ShowPauseMenu();
                    break;
            }
        }

        private void HandleLevelCompleted(int level, int stars)
        {
            // Handled by GameManager calling ShowLevelComplete
        }
    }
}