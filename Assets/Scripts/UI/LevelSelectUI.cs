// Location: Assets/Scripts/UI/LevelSelectUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

namespace SpaceConquest
{
    /// <summary>
    /// Level selection grid interface
    /// </summary>
    public class LevelSelectUI : UIScreen
    {
        [Header("═══ LEVEL GRID ═══")]
        [SerializeField] private Transform levelGridContainer;
        [SerializeField] private GameObject levelButtonPrefab;
        [SerializeField] private int levelsPerPage = 20;
        
        [Header("═══ PAGINATION ═══")]
        [SerializeField] private Button prevPageButton;
        [SerializeField] private Button nextPageButton;
        [SerializeField] private TextMeshProUGUI pageText;
        
        [Header("═══ INFO ═══")]
        [SerializeField] private TextMeshProUGUI totalStarsText;
        
        [Header("═══ BUTTONS ═══")]
        [SerializeField] private Button closeButton;
        
        private int currentPage = 0;
        private int totalPages = 1;
        private List<LevelButtonUI> levelButtons = new List<LevelButtonUI>();
        
        protected override void Awake()
        {
            base.Awake();
            
            prevPageButton?.onClick.AddListener(OnPrevPageClicked);
            nextPageButton?.onClick.AddListener(OnNextPageClicked);
            closeButton?.onClick.AddListener(OnCloseClicked);
        }
        
        protected override void OnShown()
        {
            base.OnShown();
            
            currentPage = 0;
            CalculateTotalPages();
            PopulateLevels();
            UpdateDisplay();
        }
        
        private void CalculateTotalPages()
        {
            int highestLevel = SaveManager.Instance?.CurrentSaveData?.highestLevel ?? 1;
            int displayLevels = Mathf.Max(highestLevel + 10, levelsPerPage);
            totalPages = Mathf.CeilToInt((float)displayLevels / levelsPerPage);
        }
        
        private void PopulateLevels()
        {
            // Clear existing
            foreach (var button in levelButtons)
            {
                if (button != null)
                {
                    Destroy(button.gameObject);
                }
            }
            levelButtons.Clear();
            
            if (levelButtonPrefab == null || levelGridContainer == null) return;
            
            // Create level buttons for current page
            int startLevel = currentPage * levelsPerPage + 1;
            int endLevel = startLevel + levelsPerPage;
            
            for (int level = startLevel; level < endLevel; level++)
            {
                GameObject buttonObj = Instantiate(levelButtonPrefab, levelGridContainer);
                LevelButtonUI buttonUI = buttonObj.GetComponent<LevelButtonUI>();
                
                if (buttonUI != null)
                {
                    buttonUI.Setup(level, OnLevelSelected);
                    levelButtons.Add(buttonUI);
                }
            }
        }
        
        private void UpdateDisplay()
        {
            // Update pagination
            if (prevPageButton != null)
            {
                prevPageButton.interactable = currentPage > 0;
            }
            
            if (nextPageButton != null)
            {
                nextPageButton.interactable = currentPage < totalPages - 1;
            }
            
            if (pageText != null)
            {
                pageText.text = $"Page {currentPage + 1}/{totalPages}";
            }
            
            // Update total stars
            if (totalStarsText != null)
            {
                int totalStars = LevelManager.Instance?.GetTotalStars(1, 999) ?? 0;
                totalStarsText.text = $"Total Stars: {totalStars}";
            }
        }
        
        private void OnLevelSelected(int level)
        {
            AudioManager.Instance?.PlayButtonClick();
            
            bool isUnlocked = SaveManager.Instance?.IsLevelUnlocked(level) ?? false;
            
            if (isUnlocked)
            {
                GameManager.Instance?.StartLevel(level);
                SceneController.Instance?.LoadGameplay();
            }
            else
            {
                UIManager.Instance?.ShowPopup("Complete previous levels to unlock!");
            }
        }
        
        private void OnPrevPageClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            
            if (currentPage > 0)
            {
                currentPage--;
                PopulateLevels();
                UpdateDisplay();
            }
        }
        
        private void OnNextPageClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            
            if (currentPage < totalPages - 1)
            {
                currentPage++;
                PopulateLevels();
                UpdateDisplay();
            }
        }
        
        private void OnCloseClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            UIManager.Instance?.GoBack();
        }
    }
    
    /// <summary>
    /// Individual level button
    /// </summary>
    public class LevelButtonUI : MonoBehaviour
    {
        [Header("═══ UI ELEMENTS ═══")]
        [SerializeField] private TextMeshProUGUI levelNumberText;
        [SerializeField] private Image[] starImages;
        [SerializeField] private Button button;
        [SerializeField] private GameObject lockedOverlay;
        [SerializeField] private Image backgroundImage;
        
        [Header("═══ SPRITES ═══")]
        [SerializeField] private Sprite starEmpty;
        [SerializeField] private Sprite starFilled;
        
        [Header("═══ COLORS ═══")]
        [SerializeField] private Color unlockedColor = Color.white;
        [SerializeField] private Color lockedColor = Color.gray;
        [SerializeField] private Color completedColor = new Color(0.2f, 0.8f, 0.2f, 1f);
        
        private int levelNumber;
        private System.Action<int> onClickCallback;
        
        public void Setup(int level, System.Action<int> onClick)
        {
            levelNumber = level;
            onClickCallback = onClick;
            
            // Setup button
            if (button != null)
            {
                button.onClick.AddListener(OnClicked);
            }
            
            // Get level data
            bool isUnlocked = SaveManager.Instance?.IsLevelUnlocked(level) ?? false;
            int stars = SaveManager.Instance?.GetLevelStars(level) ?? 0;
            
            // Update level number
            if (levelNumberText != null)
            {
                levelNumberText.text = level.ToString();
            }
            
            // Update stars
            for (int i = 0; i < starImages.Length; i++)
            {
                if (starImages[i] != null)
                {
                    starImages[i].sprite = i < stars ? starFilled : starEmpty;
                    starImages[i].gameObject.SetActive(isUnlocked);
                }
            }
            
            // Update locked state
            if (lockedOverlay != null)
            {
                lockedOverlay.SetActive(!isUnlocked);
            }
            
            // Update background
            if (backgroundImage != null)
            {
                if (!isUnlocked)
                {
                    backgroundImage.color = lockedColor;
                }
                else if (stars > 0)
                {
                    backgroundImage.color = completedColor;
                }
                else
                {
                    backgroundImage.color = unlockedColor;
                }
            }
            
            // Update button interactable
            if (button != null)
            {
                button.interactable = isUnlocked;
            }
        }
        
        private void OnClicked()
        {
            onClickCallback?.Invoke(levelNumber);
        }
    }
}