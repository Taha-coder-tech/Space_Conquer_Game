// Location: Assets/Scripts/UI/SimpleButtonActions.cs
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SpaceConquest
{
    /// <summary>
    /// Simple button actions for menu navigation
    /// Attach this to any GameObject and reference in button OnClick
    /// </summary>
    public class SimpleButtonActions : MonoBehaviour
    {
        public void LoadGameplayScene()
        {
            Debug.Log("Loading Gameplay Scene...");
            SceneManager.LoadScene("GameplayScene");
        }
        
        public void LoadMainMenuScene()
        {
            Debug.Log("Loading Main Menu Scene...");
            SceneManager.LoadScene("MainMenuScene");
        }
        
        public void LoadSplashScene()
        {
            Debug.Log("Loading Splash Scene...");
            SceneManager.LoadScene("SplashScene");
        }
        
        public void QuitGame()
        {
            Debug.Log("Quitting Game...");
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
        
        public void ShowUpgradesMessage()
        {
            Debug.Log("Upgrades button clicked - Feature coming soon!");
        }
        
        public void ShowShopMessage()
        {
            Debug.Log("Shop button clicked - Feature coming soon!");
        }
        
        public void ShowSettingsMessage()
        {
            Debug.Log("Settings button clicked - Feature coming soon!");
        }
        
        public void ShowDailyRewardMessage()
        {
            Debug.Log("Daily Reward button clicked - Feature coming soon!");
        }
        
        public void ShowSpinWheelMessage()
        {
            Debug.Log("Spin Wheel button clicked - Feature coming soon!");
        }
        
        public void ShowCardsMessage()
        {
            Debug.Log("Cards button clicked - Feature coming soon!");
        }
        
        public void ShowChestsMessage()
        {
            Debug.Log("Chests button clicked - Feature coming soon!");
        }
        
        public void ShowAbilitiesMessage()
        {
            Debug.Log("Abilities button clicked - Feature coming soon!");
        }
        
        public void ShowShipsMessage()
        {
            Debug.Log("Ships button clicked - Feature coming soon!");
        }
    }
}