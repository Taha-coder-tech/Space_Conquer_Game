// Location: Assets/Scripts/UI/PauseMenuUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SpaceConquest
{
    /// <summary>
    /// Pause menu shown when player pauses the game
    /// </summary>
    public class PauseMenuUI : UIScreen
    {
        [Header("═══ BUTTONS ═══")]
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button mainMenuButton;
        
        [Header("═══ AUDIO TOGGLES ═══")]
        [SerializeField] private Toggle musicToggle;
        [SerializeField] private Toggle sfxToggle;
        
        [Header("═══ INFO ═══")]
        [SerializeField] private TextMeshProUGUI levelText;
        
        protected override void Awake()
        {
            base.Awake();
            
            // Setup button listeners
            resumeButton?.onClick.AddListener(OnResumeClicked);
            restartButton?.onClick.AddListener(OnRestartClicked);
            settingsButton?.onClick.AddListener(OnSettingsClicked);
            mainMenuButton?.onClick.AddListener(OnMainMenuClicked);
            
            // Setup audio toggles
            musicToggle?.onValueChanged.AddListener(OnMusicToggled);
            sfxToggle?.onValueChanged.AddListener(OnSFXToggled);
        }
        
        protected override void OnShown()
        {
            base.OnShown();
            
            // Update level display
            if (levelText != null && GameManager.Instance != null)
            {
                levelText.text = $"Level {GameManager.Instance.CurrentLevel}";
            }
            
            // Update audio toggles
            if (AudioManager.Instance != null)
            {
                if (musicToggle != null)
                {
                    musicToggle.SetIsOnWithoutNotify(AudioManager.Instance.IsMusicEnabled);
                }
                
                if (sfxToggle != null)
                {
                    sfxToggle.SetIsOnWithoutNotify(AudioManager.Instance.IsSFXEnabled);
                }
            }
        }
        
        // ═══════════════════════════════════════════
        // BUTTON HANDLERS
        // ═══════════════════════════════════════════
        
        private void OnResumeClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            GameManager.Instance?.ResumeGame();
            Hide();
        }
        
        private void OnRestartClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            
            UIManager.Instance?.ShowConfirmation(
                "Restart level?",
                () =>
                {
                    GameManager.Instance?.RestartLevel();
                    Hide();
                }
            );
        }
        
        private void OnSettingsClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.ShowSettings();
        }
        
        private void OnMainMenuClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            
            UIManager.Instance?.ShowConfirmation(
                "Return to main menu? (Progress will be lost)",
                () =>
                {
                    GameManager.Instance?.SetGameState(GameState.Loading);
                    SceneController.Instance?.LoadMainMenu();
                }
            );
        }
        
        private void OnMusicToggled(bool isOn)
        {
            AudioManager.Instance?.SetMusicEnabled(isOn);
        }
        
        private void OnSFXToggled(bool isOn)
        {
            AudioManager.Instance?.SetSFXEnabled(isOn);
        }
    }
}