// Location: Assets/Scripts/Data/Constants.cs
using UnityEngine;

namespace SpaceConquest
{
    /// <summary>
    /// Game-wide constants and configuration values
    /// Centralized location for all magic numbers
    /// </summary>
    public static class Constants
    {
        // ═══════════════════════════════════════════
        // LAYERS
        // ═══════════════════════════════════════════
        
        public static class Layers
        {
            public const string DEFAULT = "Default";
            public const string PLANET = "Planet";
            public const string SPACESHIP = "Spaceship";
            public const string UI = "UI";
            public const string EFFECT = "Effect";
            
            // Layer masks
            public static int PlanetMask => LayerMask.GetMask(PLANET);
            public static int SpaceshipMask => LayerMask.GetMask(SPACESHIP);
        }
        
        // ═══════════════════════════════════════════
        // TAGS
        // ═══════════════════════════════════════════
        
        public static class Tags
        {
            public const string PLAYER = "Player";
            public const string ENEMY = "Enemy";
            public const string PLANET = "Planet";
            public const string SPACESHIP = "Spaceship";
        }
        
        // ═══════════════════════════════════════════
        // SORTING LAYERS
        // ═══════════════════════════════════════════
        
        public static class SortingLayers
        {
            public const string BACKGROUND = "Background";
            public const string PLANETS = "Planets";
            public const string SHIPS = "Ships";
            public const string EFFECTS = "Effects";
            public const string UI = "UI";
        }
        
        // ═══════════════════════════════════════════
        // GAMEPLAY VALUES
        // ═══════════════════════════════════════════
        
        public static class Gameplay
        {
            // Ship settings
            public const float BASE_SHIP_SPEED = 5f;
            public const float SHIP_SPAWN_DELAY = 0.1f;
            public const float SHIP_COLLISION_RADIUS = 0.2f;
            public const float SHIP_ARRIVAL_DISTANCE = 0.5f;
            
            // Planet settings
            public const float BASE_PRODUCTION_RATE = 1f;
            public const int MAX_SHIPS_PER_PLANET = 200;
            public const float PLANET_SPAWN_OFFSET = 0.8f;
            
            // Level settings
            public const int MIN_PLANETS = 4;
            public const int MAX_PLANETS = 8;
            public const int MIN_ENEMIES = 2;
            public const int MAX_ENEMIES = 4;
            public const float MIN_PLANET_DISTANCE = 2.5f;
            
            // Ability durations
            public const float FREEZE_DURATION = 5f;
            public const float SPEED_BOOST_DURATION = 10f;
            public const float SHIELD_DURATION = 8f;
            
            // Speed boost multiplier
            public const float SPEED_BOOST_MULTIPLIER = 2f;
        }
        
        // ═══════════════════════════════════════════
        // ECONOMY VALUES
        // ═══════════════════════════════════════════
        
        public static class Economy
        {
            // Starting currency
            public const int STARTING_COINS = 500;
            public const int STARTING_DIAMONDS = 50;
            
            // Max currency
            public const int MAX_COINS = 9999999;
            public const int MAX_DIAMONDS = 999999;
            
            // Level rewards
            public const int COINS_1_STAR = 30;
            public const int COINS_2_STARS = 50;
            public const int COINS_3_STARS = 80;
            public const int COINS_PER_SHIP = 1;
            public const int COINS_LOSE = 10;
            public const int COINS_LOSE_AD = 20;
            
            // Continue cost
            public const int CONTINUE_COST_COINS = 50;
            public const int MAX_CONTINUES = 3;
            
            // Ability costs
            public const int ABILITY_COST_COINS = 1000;
            public const int ABILITY_COST_DIAMONDS = 100;
            public const int ABILITY_UNLOCK_COINS = 1200;
            public const int ABILITY_UNLOCK_DIAMONDS = 120;
            
            // Chest costs
            public const int BRONZE_CHEST_COINS = 250;
            public const int SILVER_CHEST_DIAMONDS = 60;
            public const int GOLD_CHEST_DIAMONDS = 180;
            public const int LEGENDARY_CHEST_DIAMONDS = 600;
            
            // Ad rewards
            public const int AD_REWARD_COINS = 25;
            public const int AD_REWARD_DIAMONDS = 2;
        }
        
        // ═══════════════════════════════════════════
        // UPGRADE VALUES
        // ═══════════════════════════════════════════
        
        public static class Upgrades
        {
            public const int MAX_UPGRADE_LEVEL = 20;
            
            // Ship speed upgrade
            public const int SPEED_BASE_COST = 100;
            public const float SPEED_COST_MULTIPLIER = 1.5f;
            public const float SPEED_BONUS_PER_LEVEL = 0.05f; // 5%
            
            // Starting ships upgrade
            public const int SHIPS_BASE_COST = 80;
            public const float SHIPS_COST_MULTIPLIER = 1.4f;
            public const int SHIPS_BONUS_PER_LEVEL = 2;
            
            // Production upgrade
            public const int PRODUCTION_BASE_COST = 120;
            public const float PRODUCTION_COST_MULTIPLIER = 1.6f;
            public const float PRODUCTION_BONUS_PER_LEVEL = 0.05f; // 5%
        }
        
        // ═══════════════════════════════════════════
        // CARD & CHEST VALUES
        // ═══════════════════════════════════════════
        
        public static class Cards
        {
            // Progress per level
            public const float PROGRESS_1_STAR = 15f;
            public const float PROGRESS_2_STARS = 25f;
            public const float PROGRESS_3_STARS = 40f;
            public const float PROGRESS_BONUS_LEVEL = 50f;
            
            // Rarity chances (%)
            public const float COMMON_CHANCE = 45f;
            public const float UNCOMMON_CHANCE = 28f;
            public const float RARE_CHANCE = 18f;
            public const float EPIC_CHANCE = 7f;
            public const float LEGENDARY_CHANCE = 2f;
            
            // Cards per set
            public const int CARDS_PER_SET = 4;
            public const int FREE_PICKS = 1;
        }
        
        // ═══════════════════════════════════════════
        // AI VALUES
        // ═══════════════════════════════════════════
        
        public static class AI
        {
            // Decision intervals
            public const float PASSIVE_INTERVAL = 3f;
            public const float DEFENSIVE_INTERVAL = 2.4f;
            public const float AGGRESSIVE_INTERVAL = 2f;
            public const float STRATEGIC_INTERVAL = 1.4f;
            public const float BRUTAL_INTERVAL = 0.5f;
            
            // Attack thresholds
            public const float PASSIVE_THRESHOLD = 1.5f;
            public const float DEFENSIVE_THRESHOLD = 1.2f;
            public const float AGGRESSIVE_THRESHOLD = 0.9f;
            public const float STRATEGIC_THRESHOLD = 0.7f;
            public const float BRUTAL_THRESHOLD = 0.5f;
            
            // Level ranges
            public const int PASSIVE_MAX_LEVEL = 10;
            public const int DEFENSIVE_MAX_LEVEL = 30;
            public const int AGGRESSIVE_MAX_LEVEL = 60;
            public const int STRATEGIC_MAX_LEVEL = 100;
        }
        
        // ═══════════════════════════════════════════
        // UI VALUES
        // ═══════════════════════════════════════════
        
        public static class UI
        {
            // Animation durations
            public const float FADE_DURATION = 0.3f;
            public const float POPUP_ANIMATION_DURATION = 0.5f;
            public const float CARD_FLIP_DURATION = 0.5f;
            public const float WHEEL_SPIN_DURATION = 3f;
            
            // Font sizes
            public const int FONT_SIZE_SMALL = 24;
            public const int FONT_SIZE_MEDIUM = 32;
            public const int FONT_SIZE_LARGE = 48;
            public const int FONT_SIZE_TITLE = 64;
        }
        
        // ═══════════════════════════════════════════
        // COLORS
        // ═══════════════════════════════════════════
        
        public static class Colors
        {
            // Owner colors
            public static readonly Color PLAYER = new Color(0f, 0.75f, 1f, 1f);       // Blue
            public static readonly Color ENEMY1 = new Color(1f, 0.27f, 0.27f, 1f);    // Red
            public static readonly Color ENEMY2 = new Color(1f, 0.5f, 0f, 1f);        // Orange
            public static readonly Color ENEMY3 = new Color(0.6f, 0.2f, 0.8f, 1f);    // Purple
            public static readonly Color ENEMY4 = new Color(0.2f, 0.8f, 0.2f, 1f);    // Green
            public static readonly Color NEUTRAL = new Color(0.8f, 0.8f, 0.8f, 1f);   // Gray
            
            // Rarity colors
            public static readonly Color COMMON = new Color(0.7f, 0.7f, 0.7f, 1f);    // Gray
            public static readonly Color UNCOMMON = new Color(0.2f, 0.8f, 0.2f, 1f);  // Green
            public static readonly Color RARE = new Color(0.2f, 0.4f, 1f, 1f);        // Blue
            public static readonly Color EPIC = new Color(0.6f, 0.2f, 0.8f, 1f);      // Purple
            public static readonly Color LEGENDARY = new Color(1f, 0.8f, 0f, 1f);     // Gold
            
            // Background
            public static readonly Color SPACE_BACKGROUND = new Color(0.04f, 0.04f, 0.1f, 1f);
            
            // UI
            public static readonly Color BUTTON_NORMAL = new Color(0.2f, 0.6f, 1f, 1f);
            public static readonly Color BUTTON_DISABLED = new Color(0.5f, 0.5f, 0.5f, 1f);
            public static readonly Color POSITIVE = new Color(0.2f, 0.8f, 0.2f, 1f);  // Green
            public static readonly Color NEGATIVE = new Color(0.8f, 0.2f, 0.2f, 1f);  // Red
        }
        
        // ═══════════════════════════════════════════
        // PLAYERPREFS KEYS
        // ═══════════════════════════════════════════
        
        public static class SaveKeys
        {
            public const string COINS = "PlayerCoins";
            public const string DIAMONDS = "PlayerDiamonds";
            public const string HIGHEST_LEVEL = "HighestLevel";
            public const string TUTORIAL_COMPLETED = "TutorialCompleted";
            public const string MUSIC_ENABLED = "MusicEnabled";
            public const string SFX_ENABLED = "SFXEnabled";
            public const string MUSIC_VOLUME = "MusicVolume";
            public const string SFX_VOLUME = "SFXVolume";
            public const string ADS_REMOVED = "AdsRemoved";
            public const string EQUIPPED_SHIP_SKIN = "EquippedShipSkin";
            public const string EQUIPPED_PLANET_THEME = "EquippedPlanetTheme";
        }
        
        // ═══════════════════════════════════════════
        // SCENE NAMES
        // ═══════════════════════════════════════════
        
        public static class Scenes
        {
            public const string SPLASH = "SplashScene";
            public const string MAIN_MENU = "MainMenuScene";
            public const string GAMEPLAY = "GameplayScene";
            public const string LEVEL_SELECT = "LevelSelectScene";
        }
    }
}