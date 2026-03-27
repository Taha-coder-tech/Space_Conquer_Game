// Location: Assets/Scripts/UI/SettingsUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SpaceConquest
{
    /// <summary>
    /// Settings panel for audio and other options
    /// </summary>
    public class SettingsUI : UIScreen
    {
        [Header("═══ AUDIO SETTINGS ═══")]
        [SerializeField] private Toggle musicToggle;
        [SerializeField] private Toggle sfxToggle;
        [SerializeField] private Slider musicVolumeSlider;
        [SerializeField] private Slider sfxVolumeSlider;
        [SerializeField] private TextMeshProUGUI musicVolumeText;
        [SerializeField] private TextMeshProUGUI sfxVolumeText;
        
        [Header("═══ OTHER SETTINGS ═══")]
        [SerializeField] private Toggle notificationsToggle;
        [SerializeField] private Toggle vibrationToggle;
        
        [Header("═══ INFO ═══")]
        [SerializeField] private TextMeshProUGUI versionText;
        
        [Header("═══ BUTTONS ═══")]
        [SerializeField] private Button closeButton;
        [SerializeField] private Button resetProgressButton;
        [SerializeField] private Button restorePurchasesButton;
        [SerializeField] private Button privacyPolicyButton;
        [SerializeField] private Button termsOfServiceButton;
        [SerializeField] private Button creditsButton;
        
        protected override void Awake()
        {
            base.Awake();
            
            // Setup toggles
            musicToggle?.onValueChanged.AddListener(OnMusicToggled);
            sfxToggle?.onValueChanged.AddListener(OnSFXToggled);
            
            // Setup sliders
            musicVolumeSlider?.onValueChanged.AddListener(OnMusicVolumeChanged);
            sfxVolumeSlider?.onValueChanged.AddListener(OnSFXVolumeChanged);
            
            // Setup buttons
            closeButton?.onClick.AddListener(OnCloseClicked);
            resetProgressButton?.onClick.AddListener(OnResetProgressClicked);
            restorePurchasesButton?.onClick.AddListener(OnRestorePurchasesClicked);
            privacyPolicyButton?.onClick.AddListener(OnPrivacyPolicyClicked);
            termsOfServiceButton?.onClick.AddListener(OnTermsOfServiceClicked);
            creditsButton?.onClick.AddListener(OnCreditsClicked);
        }
        
        protected override void OnShown()
        {
            base.OnShown();
            
            LoadSettings();
            
            // Set version text
            if (versionText != null)
            {
                versionText.text = $"Version {Application.version}";
            }
        }
        
        private void LoadSettings()
        {
            if (AudioManager.Instance == null) return;
            
            // Music toggle
            if (musicToggle != null)
            {
                musicToggle.SetIsOnWithoutNotify(AudioManager.Instance.IsMusicEnabled);
            }
            
            // SFX toggle
            if (sfxToggle != null)
            {
                sfxToggle.SetIsOnWithoutNotify(AudioManager.Instance.IsSFXEnabled);
            }
            
            // Music volume
            if (musicVolumeSlider != null)
            {
                musicVolumeSlider.SetValueWithoutNotify(AudioManager.Instance.MusicVolume);
                UpdateMusicVolumeText(AudioManager.Instance.MusicVolume);
            }
            
            // SFX volume
            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.SetValueWithoutNotify(AudioManager.Instance.SFXVolume);
                UpdateSFXVolumeText(AudioManager.Instance.SFXVolume);
            }
            
            // Other settings
            if (notificationsToggle != null)
            {
                notificationsToggle.SetIsOnWithoutNotify(
                    PlayerPrefs.GetInt("NotificationsEnabled", 1) == 1
                );
            }
            
            if (vibrationToggle != null)
            {
                vibrationToggle.SetIsOnWithoutNotify(
                    PlayerPrefs.GetInt("VibrationEnabled", 1) == 1
                );
            }
        }
        
        // ═══════════════════════════════════════════
        // AUDIO HANDLERS
        // ═══════════════════════════════════════════
        
        private void OnMusicToggled(bool isOn)
        {
            AudioManager.Instance?.SetMusicEnabled(isOn);
        }
        
        private void OnSFXToggled(bool isOn)
        {
            AudioManager.Instance?.SetSFXEnabled(isOn);
        }
        
        private void OnMusicVolumeChanged(float value)
        {
            AudioManager.Instance?.SetMusicVolume(value);
            UpdateMusicVolumeText(value);
        }
        
        private void OnSFXVolumeChanged(float value)
        {
            AudioManager.Instance?.SetSFXVolume(value);
            UpdateSFXVolumeText(value);
        }
        
        private void UpdateMusicVolumeText(float value)
        {
            if (musicVolumeText != null)
            {
                musicVolumeText.text = $"{Mathf.RoundToInt(value * 100)}%";
            }
        }
        
        private void UpdateSFXVolumeText(float value)
        {
            if (sfxVolumeText != null)
            {
                sfxVolumeText.text = $"{Mathf.RoundToInt(value * 100)}%";
            }
        }
        
        // ═══════════════════════════════════════════
        // BUTTON HANDLERS
        // ═══════════════════════════════════════════
        
        private void OnCloseClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.GoBack();
        }
        
        private void OnResetProgressClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            
            UIManager.Instance?.ShowConfirmation(
                "Reset all progress? This cannot be undone!",
                () =>
                {
                    SaveManager.Instance?.DeleteSaveData();
                    UIManager.Instance?.ShowPopup("Progress reset. Please restart the game.");
                }
            );
        }
        
        private void OnRestorePurchasesClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            
            // In real implementation, call IAP restore
            UIManager.Instance?.ShowPopup("Purchases restored!");
        }
        
        private void OnPrivacyPolicyClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            Application.OpenURL("https://yourwebsite.com/privacy");
        }
        
        private void OnTermsOfServiceClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            Application.OpenURL("https://yourwebsite.com/terms");
        }
        
        private void OnCreditsClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.ShowPopup("Space Conquest\n\nDeveloped by: Your Name\n\nThank you for playing!");
        }
    }
}