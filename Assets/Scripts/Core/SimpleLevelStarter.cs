using UnityEngine;

namespace SpaceConquest
{
    /// <summary>
    /// Simple script to start a test level when scene loads
    /// </summary>
    public class SimpleLevelStarter : MonoBehaviour
    {
        [Header("═══ TEST LEVEL SETTINGS ═══")]
        [SerializeField] private int testLevelNumber = 1;
        [SerializeField] private float startDelay = 0.5f;
        
        private void Start()
        {
            // Start the test level after a short delay
            Invoke(nameof(StartTestLevel), startDelay);
        }
        
        private void StartTestLevel()
        {
            Debug.Log($"[SimpleLevelStarter] Starting test level {testLevelNumber}");
            
            // Make sure GameManager exists
            if (GameManager.Instance == null)
            {
                Debug.LogError("[SimpleLevelStarter] GameManager not found!");
                return;
            }
            
            // Set the current level
            GameManager.Instance.SetCurrentLevel(testLevelNumber);
            
            // Load the level
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.LoadLevel(testLevelNumber, false);
            }
            else
            {
                Debug.LogError("[SimpleLevelStarter] LevelManager not found!");
                return;
            }
            
            // Set game state to playing
            GameManager.Instance.SetGameState(GameState.Playing);
            
            Debug.Log("[SimpleLevelStarter] Test level started!");
        }
    }
}