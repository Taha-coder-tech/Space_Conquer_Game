using UnityEngine;
using System.Linq;
using System.Collections;

namespace SpaceConquest
{
    /// <summary>
    /// Detects win and lose conditions during gameplay
    /// </summary>
    public class WinLoseDetector : MonoBehaviour
    {
        [Header("═══ SETTINGS ═══")]
        [SerializeField] private float checkInterval = 1f;
        [SerializeField] private float delayBeforeWinScreen = 1f;
        
        [Header("═══ DEBUG ═══")]
        [SerializeField] private bool showDebugInfo = true;
        
        private float checkTimer = 0f;
        private bool gameEnded = false;
        
        private void Update()
        {
            if (gameEnded) return;
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;
            
            checkTimer += Time.deltaTime;
            
            if (checkTimer >= checkInterval)
            {
                checkTimer = 0f;
                CheckWinLose();
            }
            
            // Check for restart key
            if (gameEnded && Input.GetKeyDown(KeyCode.R))
            {
                RestartLevel();
            }
        }
        
        private void CheckWinLose()
        {
            // Get all planets
            Planet[] allPlanets = FindObjectsOfType<Planet>();
            
            if (allPlanets.Length == 0) return;
            
            // Count planets by owner
            int playerPlanets = allPlanets.Count(p => p.Owner == OwnerType.Player);
            int enemyPlanets = allPlanets.Count(p => p.IsEnemyOwned);
            
            // Count ships
            int playerShips = allPlanets.Where(p => p.Owner == OwnerType.Player).Sum(p => p.ShipCount);
            int enemyShips = allPlanets.Where(p => p.IsEnemyOwned).Sum(p => p.ShipCount);
            
            if (showDebugInfo)
            {
                Debug.Log($"[WinLose] Player: {playerPlanets} planets, {playerShips} ships | Enemy: {enemyPlanets} planets, {enemyShips} ships");
            }
            
            // Check WIN condition
            if (enemyPlanets == 0 && playerPlanets > 0)
            {
                StartCoroutine(TriggerWin());
            }
            // Check LOSE condition
            else if (playerPlanets == 0 && enemyPlanets > 0)
            {
                StartCoroutine(TriggerLose());
            }
        }
        
        private IEnumerator TriggerWin()
        {
            gameEnded = true;
            
            Debug.Log("🎉 YOU WIN! All enemy planets captured!");
            
            // Wait a moment for dramatic effect
            yield return new WaitForSeconds(delayBeforeWinScreen);
            
            // Set game state
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetGameState(GameState.Won);
            }
            
            // Show win screen (we'll create this next)
            ShowWinScreen();
        }
        
        private IEnumerator TriggerLose()
        {
            gameEnded = true;
            
            Debug.Log("💀 YOU LOSE! All your planets were captured!");
            
            // Wait a moment
            yield return new WaitForSeconds(delayBeforeWinScreen);
            
            // Set game state
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetGameState(GameState.Lost);
            }
            
            // Show lose screen
            ShowLoseScreen();
        }
        
        private void ShowWinScreen()
        {
            // For now, just log and pause
            Debug.Log("🎉 VICTORY! Press R to restart");
            Time.timeScale = 0f;
        }
        
        private void ShowLoseScreen()
        {
            // For now, just log and pause
            Debug.Log("💀 DEFEAT! Press R to restart");
            Time.timeScale = 0f;
        }
        
        private void RestartLevel()
        {
            Time.timeScale = 1f;
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
            );
        }
    }
}
