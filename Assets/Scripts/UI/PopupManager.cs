// Location: Assets/Scripts/UI/PopupManager.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;

namespace SpaceConquest
{
    /// <summary>
    /// Manages generic popup dialogs
    /// </summary>
    public class PopupManager : MonoBehaviour
    {
        [Header("═══ SIMPLE POPUP ═══")]
        [SerializeField] private GameObject simplePopupPanel;
        [SerializeField] private TextMeshProUGUI simpleMessageText;
        [SerializeField] private Button simpleOkButton;
        
        [Header("═══ CONFIRMATION POPUP ═══")]
        [SerializeField] private GameObject confirmPopupPanel;
        [SerializeField] private TextMeshProUGUI confirmMessageText;
        [SerializeField] private Button confirmYesButton;
        [SerializeField] private Button confirmNoButton;
        
        [Header("═══ LOADING POPUP ═══")]
        [SerializeField] private GameObject loadingPanel;
        [SerializeField] private TextMeshProUGUI loadingText;
        
        [Header("═══ TOAST MESSAGE ═══")]
        [SerializeField] private GameObject toastPanel;
        [SerializeField] private TextMeshProUGUI toastText;
        [SerializeField] private float toastDuration = 2f;
        
        [Header("═══ ANIMATION ═══")]
        [SerializeField] private float fadeInDuration = 0.2f;
        [SerializeField] private float fadeOutDuration = 0.2f;
        
        private Action simpleOnClose;
        private Action confirmOnYes;
        private Action confirmOnNo;
        
        private CanvasGroup simpleCanvasGroup;
        private CanvasGroup confirmCanvasGroup;
        private CanvasGroup toastCanvasGroup;
        
        private void Awake()
        {
            // Get canvas groups
            if (simplePopupPanel != null)
            {
                simpleCanvasGroup = simplePopupPanel.GetComponent<CanvasGroup>();
                if (simpleCanvasGroup == null)
                {
                    simpleCanvasGroup = simplePopupPanel.AddComponent<CanvasGroup>();
                }
            }
            
            if (confirmPopupPanel != null)
            {
                confirmCanvasGroup = confirmPopupPanel.GetComponent<CanvasGroup>();
                if (confirmCanvasGroup == null)
                {
                    confirmCanvasGroup = confirmPopupPanel.AddComponent<CanvasGroup>();
                }
            }
            
            if (toastPanel != null)
            {
                toastCanvasGroup = toastPanel.GetComponent<CanvasGroup>();
                if (toastCanvasGroup == null)
                {
                    toastCanvasGroup = toastPanel.AddComponent<CanvasGroup>();
                }
            }
            
            // Setup button listeners
            simpleOkButton?.onClick.AddListener(OnSimpleOkClicked);
            confirmYesButton?.onClick.AddListener(OnConfirmYesClicked);
            confirmNoButton?.onClick.AddListener(OnConfirmNoClicked);
            
            // Hide all initially
            if (simplePopupPanel != null) simplePopupPanel.SetActive(false);
            if (confirmPopupPanel != null) confirmPopupPanel.SetActive(false);
            if (loadingPanel != null) loadingPanel.SetActive(false);
            if (toastPanel != null) toastPanel.SetActive(false);
        }
        
        // ═══════════════════════════════════════════
        // SIMPLE POPUP
        // ═══════════════════════════════════════════
        
        public void ShowPopup(string message, Action onClose = null)
        {
            if (simplePopupPanel == null) return;
            
            simpleOnClose = onClose;
            
            if (simpleMessageText != null)
            {
                simpleMessageText.text = message;
            }
            
            StartCoroutine(ShowPanel(simplePopupPanel, simpleCanvasGroup));
        }
        
        private void OnSimpleOkClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            
            StartCoroutine(HidePanel(simplePopupPanel, simpleCanvasGroup, () =>
            {
                simpleOnClose?.Invoke();
                simpleOnClose = null;
            }));
        }
        
        // ═══════════════════════════════════════════
        // CONFIRMATION POPUP
        // ═══════════════════════════════════════════
        
        public void ShowConfirmation(string message, Action onYes, Action onNo = null)
        {
            if (confirmPopupPanel == null) return;
            
            confirmOnYes = onYes;
            confirmOnNo = onNo;
            
            if (confirmMessageText != null)
            {
                confirmMessageText.text = message;
            }
            
            StartCoroutine(ShowPanel(confirmPopupPanel, confirmCanvasGroup));
        }
        
        private void OnConfirmYesClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            
            StartCoroutine(HidePanel(confirmPopupPanel, confirmCanvasGroup, () =>
            {
                confirmOnYes?.Invoke();
                confirmOnYes = null;
                confirmOnNo = null;
            }));
        }
        
        private void OnConfirmNoClicked()
        {
            AudioManager.Instance?.PlayButtonClick();
            
            StartCoroutine(HidePanel(confirmPopupPanel, confirmCanvasGroup, () =>
            {
                confirmOnNo?.Invoke();
                confirmOnYes = null;
                confirmOnNo = null;
            }));
        }
        
        // ═══════════════════════════════════════════
        // LOADING POPUP
        // ═══════════════════════════════════════════
        
        public void ShowLoading(string message = "Loading...")
        {
            if (loadingPanel == null) return;
            
            if (loadingText != null)
            {
                loadingText.text = message;
            }
            
            loadingPanel.SetActive(true);
        }
        
        public void HideLoading()
        {
            if (loadingPanel != null)
            {
                loadingPanel.SetActive(false);
            }
        }
        
        // ═══════════════════════════════════════════
        // TOAST MESSAGE
        // ═══════════════════════════════════════════
        
        public void ShowToast(string message)
        {
            if (toastPanel == null) return;
            
            if (toastText != null)
            {
                toastText.text = message;
            }
            
            StartCoroutine(ShowToastCoroutine());
        }
        
        private IEnumerator ShowToastCoroutine()
        {
            // Show
            yield return ShowPanel(toastPanel, toastCanvasGroup);
            
            // Wait
            yield return new WaitForSecondsRealtime(toastDuration);
            
            // Hide
            yield return HidePanel(toastPanel, toastCanvasGroup);
        }
        
        // ═══════════════════════════════════════════
        // ANIMATION HELPERS
        // ═══════════════════════════════════════════
        
        private IEnumerator ShowPanel(GameObject panel, CanvasGroup canvasGroup)
        {
            panel.SetActive(true);
            
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
                float elapsed = 0f;
                
                while (elapsed < fadeInDuration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeInDuration);
                    yield return null;
                }
                
                canvasGroup.alpha = 1f;
            }
        }
        
        private IEnumerator HidePanel(GameObject panel, CanvasGroup canvasGroup, Action onComplete = null)
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
                float elapsed = 0f;
                
                while (elapsed < fadeOutDuration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / fadeOutDuration);
                    yield return null;
                }
                
                canvasGroup.alpha = 0f;
            }
            
            panel.SetActive(false);
            
            onComplete?.Invoke();
        }
    }
}