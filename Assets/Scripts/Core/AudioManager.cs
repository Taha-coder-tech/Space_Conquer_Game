// Location: Assets/Scripts/Core/AudioManager.cs
using UnityEngine;
using System;
using System.Collections.Generic;

namespace SpaceConquest
{
    /// <summary>
    /// Manages all game audio - music and sound effects
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        // ═══════════════════════════════════════════
        // SINGLETON
        // ═══════════════════════════════════════════
        
        public static AudioManager Instance { get; private set; }
        
        // ═══════════════════════════════════════════
        // SERIALIZED FIELDS
        // ═══════════════════════════════════════════
        
        [Header("═══ AUDIO SOURCES ═══")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource uiSource;
        
        [Header("═══ MUSIC CLIPS ═══")]
        [SerializeField] private AudioClip menuMusic;
        [SerializeField] private AudioClip gameplayMusic;
        [SerializeField] private AudioClip bonusLevelMusic;
        
        [Header("═══ SFX CLIPS ═══")]
        [SerializeField] private AudioClip shipLaunchSFX;
        [SerializeField] private AudioClip shipExplosionSFX;
        [SerializeField] private AudioClip planetCaptureSFX;
        [SerializeField] private AudioClip planetLostSFX;
        [SerializeField] private AudioClip freezeAbilitySFX;
        [SerializeField] private AudioClip speedBoostSFX;
        [SerializeField] private AudioClip shieldAbilitySFX;
        [SerializeField] private AudioClip levelWinSFX;
        [SerializeField] private AudioClip levelLoseSFX;
        
        [Header("═══ UI CLIPS ═══")]
        [SerializeField] private AudioClip buttonClickSFX;
        [SerializeField] private AudioClip coinCollectSFX;
        [SerializeField] private AudioClip diamondCollectSFX;
        [SerializeField] private AudioClip cardFlipSFX;
        [SerializeField] private AudioClip chestOpenSFX;
        [SerializeField] private AudioClip spinWheelSFX;
        [SerializeField] private AudioClip rewardSFX;
        [SerializeField] private AudioClip errorSFX;
        [SerializeField] private AudioClip purchaseSFX;
        [SerializeField] private AudioClip upgradeSFX;
        
        [Header("═══ SETTINGS ═══")]
        [Range(0f, 1f)]
        [SerializeField] private float defaultMusicVolume = 0.5f;
        [Range(0f, 1f)]
        [SerializeField] private float defaultSFXVolume = 0.8f;
        
        [SerializeField] private float musicFadeDuration = 1f;
        
        // ═══════════════════════════════════════════
        // PRIVATE FIELDS
        // ═══════════════════════════════════════════
        
        private float musicVolume;
        private float sfxVolume;
        private bool isMusicEnabled = true;
        private bool isSFXEnabled = true;
        
        private Coroutine musicFadeCoroutine;
        
        // Object pool for SFX
        private List<AudioSource> sfxPool = new List<AudioSource>();
        private int sfxPoolSize = 10;
        
        // ═══════════════════════════════════════════
        // PROPERTIES
        // ═══════════════════════════════════════════
        
        public float MusicVolume => musicVolume;
        public float SFXVolume => sfxVolume;
        public bool IsMusicEnabled => isMusicEnabled;
        public bool IsSFXEnabled => isSFXEnabled;
        
        // ═══════════════════════════════════════════
        // UNITY LIFECYCLE
        // ═══════════════════════════════════════════
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeAudio();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        private void Start()
        {
            // Subscribe to events
            SubscribeToEvents();
        }
        
        private void OnDestroy()
        {
            UnsubscribeFromEvents();
            
            if (Instance == this)
            {
                Instance = null;
            }
        }
        
        // ═══════════════════════════════════════════
        // INITIALIZATION
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Initialize audio system
        /// </summary>
        private void InitializeAudio()
        {
            // Create audio sources if not assigned
            if (musicSource == null)
            {
                GameObject musicObj = new GameObject("MusicSource");
                musicObj.transform.SetParent(transform);
                musicSource = musicObj.AddComponent<AudioSource>();
                musicSource.loop = true;
                musicSource.playOnAwake = false;
            }
            
            if (sfxSource == null)
            {
                GameObject sfxObj = new GameObject("SFXSource");
                sfxObj.transform.SetParent(transform);
                sfxSource = sfxObj.AddComponent<AudioSource>();
                sfxSource.playOnAwake = false;
            }
            
            if (uiSource == null)
            {
                GameObject uiObj = new GameObject("UISource");
                uiObj.transform.SetParent(transform);
                uiSource = uiObj.AddComponent<AudioSource>();
                uiSource.playOnAwake = false;
            }
            
            // Create SFX pool
            CreateSFXPool();
            
            // Load settings
            LoadAudioSettings();
        }
        
        /// <summary>
        /// Create object pool for SFX
        /// </summary>
        private void CreateSFXPool()
        {
            GameObject poolContainer = new GameObject("SFXPool");
            poolContainer.transform.SetParent(transform);
            
            for (int i = 0; i < sfxPoolSize; i++)
            {
                GameObject sfxObj = new GameObject($"SFX_{i}");
                sfxObj.transform.SetParent(poolContainer.transform);
                AudioSource source = sfxObj.AddComponent<AudioSource>();
                source.playOnAwake = false;
                sfxPool.Add(source);
            }
        }
        
        /// <summary>
        /// Get available audio source from pool
        /// </summary>
        private AudioSource GetPooledSFXSource()
        {
            foreach (AudioSource source in sfxPool)
            {
                if (!source.isPlaying)
                {
                    return source;
                }
            }
            
            // All busy, return first one (will interrupt)
            return sfxPool[0];
        }
        
        // ═══════════════════════════════════════════
        // EVENT SUBSCRIPTIONS
        // ═══════════════════════════════════════════
        
        private void SubscribeToEvents()
        {
            GameEvents.OnGameStateChanged += HandleGameStateChanged;
            GameEvents.OnPlanetCaptured += HandlePlanetCaptured;
            GameEvents.OnShipsLaunched += HandleShipsLaunched;
            GameEvents.OnShipsCollided += HandleShipsCollided;
            GameEvents.OnAbilityActivated += HandleAbilityActivated;
            GameEvents.OnCoinsChanged += HandleCoinsChanged;
            GameEvents.OnDiamondsChanged += HandleDiamondsChanged;
        }
        
        private void UnsubscribeFromEvents()
        {
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
            GameEvents.OnPlanetCaptured -= HandlePlanetCaptured;
            GameEvents.OnShipsLaunched -= HandleShipsLaunched;
            GameEvents.OnShipsCollided -= HandleShipsCollided;
            GameEvents.OnAbilityActivated -= HandleAbilityActivated;
            GameEvents.OnCoinsChanged -= HandleCoinsChanged;
            GameEvents.OnDiamondsChanged -= HandleDiamondsChanged;
        }
        
        // ═══════════════════════════════════════════
        // MUSIC CONTROL
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Play music clip
        /// </summary>
        public void PlayMusic(AudioClip clip, bool fade = true)
        {
            if (clip == null) return;
            if (!isMusicEnabled) return;
            
            if (fade && musicSource.isPlaying)
            {
                if (musicFadeCoroutine != null)
                {
                    StopCoroutine(musicFadeCoroutine);
                }
                musicFadeCoroutine = StartCoroutine(CrossfadeMusic(clip));
            }
            else
            {
                musicSource.clip = clip;
                musicSource.volume = musicVolume;
                musicSource.Play();
            }
        }
        
        /// <summary>
        /// Crossfade to new music
        /// </summary>
        private System.Collections.IEnumerator CrossfadeMusic(AudioClip newClip)
        {
            float elapsed = 0f;
            float startVolume = musicSource.volume;
            
            // Fade out
            while (elapsed < musicFadeDuration / 2f)
            {
                elapsed += Time.unscaledDeltaTime;
                musicSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / (musicFadeDuration / 2f));
                yield return null;
            }
            
            // Switch clip
            musicSource.clip = newClip;
            musicSource.Play();
            
            // Fade in
            elapsed = 0f;
            while (elapsed < musicFadeDuration / 2f)
            {
                elapsed += Time.unscaledDeltaTime;
                musicSource.volume = Mathf.Lerp(0f, musicVolume, elapsed / (musicFadeDuration / 2f));
                yield return null;
            }
            
            musicSource.volume = musicVolume;
        }
        
        /// <summary>
        /// Play menu music
        /// </summary>
        public void PlayMenuMusic()
        {
            PlayMusic(menuMusic);
        }
        
        /// <summary>
        /// Play gameplay music
        /// </summary>
        public void PlayGameplayMusic()
        {
            PlayMusic(gameplayMusic);
        }
        
        /// <summary>
        /// Play bonus level music
        /// </summary>
        public void PlayBonusLevelMusic()
        {
            PlayMusic(bonusLevelMusic);
        }
        
        /// <summary>
        /// Stop music
        /// </summary>
        public void StopMusic()
        {
            musicSource.Stop();
        }
        
        /// <summary>
        /// Pause music
        /// </summary>
        public void PauseMusic()
        {
            musicSource.Pause();
        }
        
        /// <summary>
        /// Resume music
        /// </summary>
        public void ResumeMusic()
        {
            musicSource.UnPause();
        }
        
        // ═══════════════════════════════════════════
        // SFX CONTROL
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Play a sound effect
        /// </summary>
        public void PlaySFX(AudioClip clip, float volumeScale = 1f)
        {
            if (clip == null) return;
            if (!isSFXEnabled) return;
            
            AudioSource source = GetPooledSFXSource();
            source.clip = clip;
            source.volume = sfxVolume * volumeScale;
            source.Play();
        }
        
        /// <summary>
        /// Play UI sound effect
        /// </summary>
        public void PlayUISFX(AudioClip clip, float volumeScale = 1f)
        {
            if (clip == null) return;
            if (!isSFXEnabled) return;
            
            uiSource.PlayOneShot(clip, sfxVolume * volumeScale);
        }
        
        // Convenience methods for common SFX
        public void PlayButtonClick() => PlayUISFX(buttonClickSFX);
        public void PlayShipLaunch() => PlaySFX(shipLaunchSFX, 0.5f);
        public void PlayShipExplosion() => PlaySFX(shipExplosionSFX, 0.7f);
        public void PlayPlanetCapture() => PlaySFX(planetCaptureSFX);
        public void PlayPlanetLost() => PlaySFX(planetLostSFX);
        public void PlayFreeze() => PlaySFX(freezeAbilitySFX);
        public void PlaySpeedBoost() => PlaySFX(speedBoostSFX);
        public void PlayShield() => PlaySFX(shieldAbilitySFX);
        public void PlayLevelWin() => PlaySFX(levelWinSFX);
        public void PlayLevelLose() => PlaySFX(levelLoseSFX);
        public void PlayCoinCollect() => PlayUISFX(coinCollectSFX);
        public void PlayDiamondCollect() => PlayUISFX(diamondCollectSFX);
        public void PlayCardFlip() => PlayUISFX(cardFlipSFX);
        public void PlayChestOpen() => PlayUISFX(chestOpenSFX);
        public void PlaySpinWheel() => PlayUISFX(spinWheelSFX);
        public void PlayReward() => PlayUISFX(rewardSFX);
        public void PlayError() => PlayUISFX(errorSFX);
        public void PlayPurchase() => PlayUISFX(purchaseSFX);
        public void PlayUpgrade() => PlayUISFX(upgradeSFX);
        
        // ═══════════════════════════════════════════
        // SETTINGS
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Set music volume (0-1)
        /// </summary>
        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            musicSource.volume = musicVolume;
            SaveAudioSettings();
        }
        
        /// <summary>
        /// Set SFX volume (0-1)
        /// </summary>
        public void SetSFXVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
            sfxSource.volume = sfxVolume;
            uiSource.volume = sfxVolume;
            SaveAudioSettings();
        }
        
        /// <summary>
        /// Toggle music on/off
        /// </summary>
        public void ToggleMusic()
        {
            isMusicEnabled = !isMusicEnabled;
            
            if (isMusicEnabled)
            {
                musicSource.UnPause();
            }
            else
            {
                musicSource.Pause();
            }
            
            SaveAudioSettings();
        }
        
        /// <summary>
        /// Toggle SFX on/off
        /// </summary>
        public void ToggleSFX()
        {
            isSFXEnabled = !isSFXEnabled;
            SaveAudioSettings();
        }
        
        /// <summary>
        /// Set music enabled state
        /// </summary>
        public void SetMusicEnabled(bool enabled)
        {
            isMusicEnabled = enabled;
            
            if (isMusicEnabled)
            {
                musicSource.UnPause();
            }
            else
            {
                musicSource.Pause();
            }
            
            SaveAudioSettings();
        }
        
        /// <summary>
        /// Set SFX enabled state
        /// </summary>
        public void SetSFXEnabled(bool enabled)
        {
            isSFXEnabled = enabled;
            SaveAudioSettings();
        }
        
        // ═══════════════════════════════════════════
        // SAVE/LOAD
        // ═══════════════════════════════════════════
        
        private void LoadAudioSettings()
        {
            musicVolume = PlayerPrefs.GetFloat("MusicVolume", defaultMusicVolume);
            sfxVolume = PlayerPrefs.GetFloat("SFXVolume", defaultSFXVolume);
            isMusicEnabled = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
            isSFXEnabled = PlayerPrefs.GetInt("SFXEnabled", 1) == 1;
            
            // Apply settings
            musicSource.volume = musicVolume;
            sfxSource.volume = sfxVolume;
            uiSource.volume = sfxVolume;
            
            if (!isMusicEnabled)
            {
                musicSource.Pause();
            }
        }
        
        private void SaveAudioSettings()
        {
            PlayerPrefs.SetFloat("MusicVolume", musicVolume);
            PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
            PlayerPrefs.SetInt("MusicEnabled", isMusicEnabled ? 1 : 0);
            PlayerPrefs.SetInt("SFXEnabled", isSFXEnabled ? 1 : 0);
            PlayerPrefs.Save();
        }
        
        // ═══════════════════════════════════════════
        // EVENT HANDLERS
        // ═══════════════════════════════════════════
        
        private void HandleGameStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.Playing:
                    PlayGameplayMusic();
                    break;
                    
                case GameState.BonusLevel:
                    PlayBonusLevelMusic();
                    break;
                    
                case GameState.Won:
                    PlayLevelWin();
                    break;
                    
                case GameState.Lost:
                    PlayLevelLose();
                    break;
            }
        }
        
        private void HandlePlanetCaptured(Planet planet, OwnerType oldOwner, OwnerType newOwner)
        {
            if (newOwner == OwnerType.Player)
            {
                PlayPlanetCapture();
            }
            else if (oldOwner == OwnerType.Player)
            {
                PlayPlanetLost();
            }
        }
        
        private void HandleShipsLaunched(Planet from, Planet to, int count)
        {
            PlayShipLaunch();
        }
        
        private void HandleShipsCollided(Spaceship ship1, Spaceship ship2)
        {
            PlayShipExplosion();
        }
        
        private void HandleAbilityActivated(AbilityType type)
        {
            switch (type)
            {
                case AbilityType.Freeze:
                    PlayFreeze();
                    break;
                case AbilityType.SpeedBoost:
                    PlaySpeedBoost();
                    break;
                case AbilityType.Shield:
                    PlayShield();
                    break;
            }
        }
        
        private void HandleCoinsChanged(int oldAmount, int newAmount)
        {
            if (newAmount > oldAmount)
            {
                PlayCoinCollect();
            }
        }
        
        private void HandleDiamondsChanged(int oldAmount, int newAmount)
        {
            if (newAmount > oldAmount)
            {
                PlayDiamondCollect();
            }
        }
    }
}