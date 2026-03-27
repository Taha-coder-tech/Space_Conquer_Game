using UnityEngine;
using UnityEngine.SceneManagement;

namespace SpaceConquest
{
    public class SimplePauseController : MonoBehaviour
    {
        [SerializeField] private GameObject pauseMenuPanel;
        
        private bool isPaused = false;
        
        private void Start()
        {
            if (pauseMenuPanel != null)
            {
                pauseMenuPanel.SetActive(false);
            }
            Time.timeScale = 1f;
        }
        
        public void PauseGame()
        {
            isPaused = true;
            Time.timeScale = 0f;
            if (pauseMenuPanel != null)
            {
                pauseMenuPanel.SetActive(true);
            }
        }
        
        public void ResumeGame()
        {
            isPaused = false;
            Time.timeScale = 1f;
            if (pauseMenuPanel != null)
            {
                pauseMenuPanel.SetActive(false);
            }
        }
        
        public void RestartLevel()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        
        public void GoToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenuScene");
        }
    }
}