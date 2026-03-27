// Location: Assets/Scripts/Core/TutorialManager.cs
using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

namespace SpaceConquest
{
    /// <summary>
    /// Manages the in-game tutorial system
    /// Shows step-by-step tips for first-time players
    /// </summary>
    public class TutorialManager : MonoBehaviour
    {
        // ═══════════════════════════════════════════
        // SINGLETON
        // ═══════════════════════════════════════════
        
        public static TutorialManager Instance { get; private set; }
        
        // ═══════════════════════════════════════════
        // SERIALIZED FIELDS
        // ═══════════════════════════════════════════
        
        [Header("═══ TUTORIAL STEPS ═══")]
        [SerializeField] private List<TutorialStep> tutorialSteps;
        
        [Header("═══ SETTINGS ═══")]
        [SerializeField] private float delayBetweenSteps = 0.5f;
        [SerializeField] private bool pauseGameDuringTutorial = true;
        
        [Header("═══ DEBUG ═══")]
        [SerializeField] private bool showDebugInfo = false;
        [SerializeField] private bool forceShowTutorial = false;
        
        // ═══════════════════════════════════════════
        // PRIVATE FIELDS
        // ═══════════════════════════════════════════
        
        private int currentStepIndex = -1;
        private bool isTutorialActive = false;
        private bool tutorialCompleted = false;
        
        // ═══════════════════════════════════════════
        // EVENTS
        // ═══════════════════════════════════════════
        
        public event Action<TutorialStep> OnStepStarted;
        public event Action<TutorialStep> OnStepCompleted;
        public event Action OnTutorialStarted;
        public event Action OnTutorialCompleted;
        public event Action OnTutorialSkipped;
        
        // ═══════════════════════════════════════════
        // PROPERTIES
        // ═══════════════════════════════════════════
        
        public bool IsTutorialActive => isTutorialActive;
        public bool IsTutorialCompleted => tutorialCompleted;
        public int CurrentStepIndex => currentStepIndex;
        public TutorialStep CurrentStep => GetCurrentStep();
        
        // ═══════════════════════════════════════════
        // UNITY LIFECYCLE
        // ═══════════════════════════════════════════
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeTutorialSteps();
                LoadTutorialState();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        private void Start()
        {
            // Subscribe to events
            GameEvents.OnLevelStarted += HandleLevelStarted;
        }
        
        private void OnDestroy()
        {
            GameEvents.OnLevelStarted -= HandleLevelStarted;
            
            if (Instance == this)
            {
                Instance = null;
            }
        }
        
        // ═══════════════════════════════════════════
        // INITIALIZATION
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Initialize default tutorial steps
        /// </summary>
        private void InitializeTutorialSteps()
        {
            if (tutorialSteps == null || tutorialSteps.Count == 0)
            {
                tutorialSteps = new List<TutorialStep>
                {
                    new TutorialStep
                    {
                        stepId = 1,
                        title = "Your Planet",
                        message = "This is your planet! It produces spaceships over time.",
                        highlightType = TutorialHighlight.PlayerPlanet,
                        requiresAction = false
                    },
                    new TutorialStep
                    {
                        stepId = 2,
                        title = "Ship Count",
                        message = "The number shows how many spaceships you have!",
                        highlightType = TutorialHighlight.ShipCount,
                        requiresAction = false
                    },
                    new TutorialStep
                    {
                        stepId = 3,
                        title = "Attack!",
                        message = "Drag from your planet to attack enemies or capture neutral planets!",
                        highlightType = TutorialHighlight.DragArrow,
                        requiresAction = true,
                        requiredAction = TutorialAction.DragToAttack
                    },
                    new TutorialStep
                    {
                        stepId = 4,
                        title = "Stop Sending",
                        message = "Tap your planet to stop sending ships!",
                        highlightType = TutorialHighlight.PlayerPlanet,
                        requiresAction = true,
                        requiredAction = TutorialAction.TapToStop
                    },
                    new TutorialStep
                    {
                        stepId = 5,
                        title = "Win Condition",
                        message = "Capture all enemy planets to win!",
                        highlightType = TutorialHighlight.EnemyPlanets,
                        requiresAction = false
                    },
                    new TutorialStep
                    {
                        stepId = 6,
                        title = "Good Luck!",
                        message = "Good luck, Commander! Conquer the galaxy!",
                        highlightType = TutorialHighlight.None,
                        requiresAction = false
                    }
                };
            }
        }
        
        /// <summary>
        /// Load tutorial completion state
        /// </summary>
        private void LoadTutorialState()
        {
            tutorialCompleted = PlayerPrefs.GetInt("TutorialCompleted", 0) == 1;
        }
        
        // ═══════════════════════════════════════════
        // TUTORIAL CONTROL
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Start the tutorial
        /// </summary>
        public void StartTutorial()
        {
            if (tutorialCompleted && !forceShowTutorial)
            {
                if (showDebugInfo)
                    Debug.Log("[TutorialManager] Tutorial already completed");
                return;
            }
            
            isTutorialActive = true;
            currentStepIndex = -1;
            
            if (pauseGameDuringTutorial)
            {
                Time.timeScale = 0f;
            }
            
            OnTutorialStarted?.Invoke();
            
            // Start first step
            NextStep();
            
            if (showDebugInfo)
                Debug.Log("[TutorialManager] Tutorial started");
        }
        
        /// <summary>
        /// Move to next tutorial step
        /// </summary>
        public void NextStep()
        {
            if (!isTutorialActive) return;
            
            // Complete current step
            if (currentStepIndex >= 0 && currentStepIndex < tutorialSteps.Count)
            {
                OnStepCompleted?.Invoke(tutorialSteps[currentStepIndex]);
            }
            
            currentStepIndex++;
            
            // Check if tutorial is complete
            if (currentStepIndex >= tutorialSteps.Count)
            {
                CompleteTutorial();
                return;
            }
            
            // Start new step
            TutorialStep step = tutorialSteps[currentStepIndex];
            OnStepStarted?.Invoke(step);
            GameEvents.TriggerShowTutorial(step.stepId);
            
            if (showDebugInfo)
                Debug.Log($"[TutorialManager] Step {step.stepId}: {step.title}");
        }
        
        /// <summary>
        /// Skip the entire tutorial
        /// </summary>
        public void SkipTutorial()
        {
            if (!isTutorialActive) return;
            
            isTutorialActive = false;
            currentStepIndex = -1;
            
            if (pauseGameDuringTutorial)
            {
                Time.timeScale = 1f;
            }
            
            // Mark as completed
            tutorialCompleted = true;
            PlayerPrefs.SetInt("TutorialCompleted", 1);
            PlayerPrefs.Save();
            
            OnTutorialSkipped?.Invoke();
            
            if (showDebugInfo)
                Debug.Log("[TutorialManager] Tutorial skipped");
        }
        
        /// <summary>
        /// Complete the tutorial
        /// </summary>
        private void CompleteTutorial()
        {
            isTutorialActive = false;
            tutorialCompleted = true;
            currentStepIndex = -1;
            
            if (pauseGameDuringTutorial)
            {
                Time.timeScale = 1f;
            }
            
            // Save completion
            PlayerPrefs.SetInt("TutorialCompleted", 1);
            PlayerPrefs.Save();
            
            OnTutorialCompleted?.Invoke();
            
            if (showDebugInfo)
                Debug.Log("[TutorialManager] Tutorial completed!");
        }
        
        // ═══════════════════════════════════════════
        // ACTION COMPLETION
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Report that a tutorial action was completed
        /// </summary>
        public void ReportAction(TutorialAction action)
        {
            if (!isTutorialActive) return;
            
            TutorialStep currentStep = GetCurrentStep();
            if (currentStep == null) return;
            
            if (currentStep.requiresAction && currentStep.requiredAction == action)
            {
                if (showDebugInfo)
                    Debug.Log($"[TutorialManager] Action completed: {action}");
                
                // Small delay before next step
                StartCoroutine(DelayedNextStep());
            }
        }
        
        private IEnumerator DelayedNextStep()
        {
            yield return new WaitForSecondsRealtime(delayBetweenSteps);
            NextStep();
        }
        
        // ═══════════════════════════════════════════
        // QUERIES
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Get current tutorial step
        /// </summary>
        private TutorialStep GetCurrentStep()
        {
            if (currentStepIndex < 0 || currentStepIndex >= tutorialSteps.Count)
                return null;
            
            return tutorialSteps[currentStepIndex];
        }
        
        /// <summary>
        /// Check if tutorial should be shown
        /// </summary>
        public bool ShouldShowTutorial()
        {
            if (forceShowTutorial) return true;
            return !tutorialCompleted;
        }
        
        /// <summary>
        /// Get all tutorial steps
        /// </summary>
        public List<TutorialStep> GetAllSteps()
        {
            return new List<TutorialStep>(tutorialSteps);
        }
        
        // ═══════════════════════════════════════════
        // EVENT HANDLERS
        // ═══════════════════════════════════════════
        
        private void HandleLevelStarted(int levelNumber)
        {
            // Start tutorial on level 1 if not completed
            if (levelNumber == 1 && ShouldShowTutorial())
            {
                // Small delay to let level initialize
                StartCoroutine(StartTutorialDelayed());
            }
        }
        
        private IEnumerator StartTutorialDelayed()
        {
            yield return new WaitForSeconds(0.5f);
            StartTutorial();
        }
        
        // ═══════════════════════════════════════════
        // DEBUG
        // ═══════════════════════════════════════════
        
        [ContextMenu("Reset Tutorial")]
        public void ResetTutorial()
        {
            tutorialCompleted = false;
            PlayerPrefs.SetInt("TutorialCompleted", 0);
            PlayerPrefs.Save();
            Debug.Log("[TutorialManager] Tutorial reset");
        }
        
        [ContextMenu("Force Start Tutorial")]
        public void ForceStartTutorial()
        {
            forceShowTutorial = true;
            tutorialCompleted = false;
            StartTutorial();
        }
    }
    
    // ═══════════════════════════════════════════
    // TUTORIAL DATA STRUCTURES
    // ═══════════════════════════════════════════
    
    public enum TutorialHighlight
    {
        None,
        PlayerPlanet,
        EnemyPlanets,
        NeutralPlanets,
        ShipCount,
        DragArrow,
        Abilities,
        Currency
    }
    
    public enum TutorialAction
    {
        None,
        DragToAttack,
        TapToStop,
        UseAbility,
        CapturePlanet
    }
    
    [Serializable]
    public class TutorialStep
    {
        public int stepId;
        public string title;
        [TextArea(2, 4)]
        public string message;
        public TutorialHighlight highlightType;
        public bool requiresAction;
        public TutorialAction requiredAction;
        public Sprite image;
        public Vector2 highlightPosition;
        public Vector2 popupPosition;
    }
}