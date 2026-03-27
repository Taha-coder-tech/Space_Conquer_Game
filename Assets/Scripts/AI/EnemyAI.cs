// Location: Assets/Scripts/AI/EnemyAI.cs
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace SpaceConquest
{
    /// <summary>
    /// Intelligent Enemy AI System
    /// Controls all enemy decision-making and actions
    /// Scales difficulty based on level progression
    /// </summary>
    public class EnemyAI : MonoBehaviour
    {
        // ═══════════════════════════════════════════
        // SINGLETON
        // ═══════════════════════════════════════════
        
        public static EnemyAI Instance { get; private set; }
        
        // ═══════════════════════════════════════════
        // SERIALIZED FIELDS
        // ═══════════════════════════════════════════
        
        [Header("═══ AI TIMING ═══")]
        [Tooltip("Base time between AI decisions (seconds)")]
        [SerializeField] private float baseDecisionInterval = 2f;
        
        [Tooltip("Minimum decision interval at highest difficulty")]
        [SerializeField] private float minDecisionInterval = 0.5f;
        
        [Header("═══ AI PARAMETERS ═══")]
        [Tooltip("Minimum strength advantage to attack (1.0 = equal)")]
        [SerializeField] private float attackThreshold = 0.7f;
        
        [Tooltip("How much AI values capturing neutrals vs attacking player")]
        [SerializeField] private float neutralPriority = 0.6f;
        
        [Header("═══ DIFFICULTY SCALING ═══")]
        [SerializeField] private bool scaleWithLevel = true;
        
        [Header("═══ DEBUG ═══")]
        [SerializeField] private bool showDebugInfo = false;
        
        // ═══════════════════════════════════════════
        // PRIVATE FIELDS
        // ═══════════════════════════════════════════
        
        private AIDifficulty currentDifficulty = AIDifficulty.Passive;
        private float decisionInterval;
        private Coroutine aiLoopCoroutine;
        
        // Track which enemies are active
        private List<OwnerType> activeEnemies = new List<OwnerType>();
        
        // ═══════════════════════════════════════════
        // PROPERTIES
        // ═══════════════════════════════════════════
        
        public AIDifficulty CurrentDifficulty => currentDifficulty;
        
        // ═══════════════════════════════════════════
        // UNITY LIFECYCLE
        // ═══════════════════════════════════════════
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }
        
        private void Start()
        {
            // Subscribe to events
            GameEvents.OnGameStateChanged += HandleGameStateChanged;
            GameEvents.OnLevelStarted += HandleLevelStarted;
        }
        
        private void OnDestroy()
        {
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
            GameEvents.OnLevelStarted -= HandleLevelStarted;
            
            if (Instance == this)
            {
                Instance = null;
            }
        }
        
        // ═══════════════════════════════════════════
        // EVENT HANDLERS
        // ═══════════════════════════════════════════
        
        private void HandleGameStateChanged(GameState newState)
        {
            if (newState == GameState.Playing || newState == GameState.BonusLevel)
            {
                StartAI();
            }
            else
            {
                StopAI();
            }
        }
        
        private void HandleLevelStarted(int levelNumber)
        {
            // Set difficulty based on level
            SetDifficultyForLevel(levelNumber);
            
            // Identify active enemies
            IdentifyActiveEnemies();
        }
        
        // ═══════════════════════════════════════════
        // DIFFICULTY SYSTEM
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Set AI difficulty based on current level
        /// </summary>
        private void SetDifficultyForLevel(int levelNumber)
        {
            // Determine difficulty tier
            if (levelNumber <= 10)
            {
                currentDifficulty = AIDifficulty.Passive;
                decisionInterval = baseDecisionInterval * 1.5f; // Slower
                attackThreshold = 1.5f; // Only attack when much stronger
                neutralPriority = 0.8f; // Focus on neutrals
            }
            else if (levelNumber <= 30)
            {
                currentDifficulty = AIDifficulty.Defensive;
                decisionInterval = baseDecisionInterval * 1.2f;
                attackThreshold = 1.2f;
                neutralPriority = 0.6f;
            }
            else if (levelNumber <= 60)
            {
                currentDifficulty = AIDifficulty.Aggressive;
                decisionInterval = baseDecisionInterval;
                attackThreshold = 0.9f;
                neutralPriority = 0.4f;
            }
            else if (levelNumber <= 100)
            {
                currentDifficulty = AIDifficulty.Strategic;
                decisionInterval = baseDecisionInterval * 0.7f;
                attackThreshold = 0.7f;
                neutralPriority = 0.3f;
            }
            else
            {
                currentDifficulty = AIDifficulty.Brutal;
                decisionInterval = minDecisionInterval;
                attackThreshold = 0.5f;
                neutralPriority = 0.2f;
            }
            
            if (showDebugInfo)
                Debug.Log($"[EnemyAI] Difficulty set to {currentDifficulty} for level {levelNumber}");
        }
        
        /// <summary>
        /// Identify which enemy types are active in current level
        /// </summary>
        private void IdentifyActiveEnemies()
        {
            activeEnemies.Clear();
            
            List<Planet> allPlanets = GameManager.Instance?.AllPlanets;
            if (allPlanets == null) return;
            
            foreach (Planet planet in allPlanets)
            {
                if (planet.IsEnemyOwned && !activeEnemies.Contains(planet.Owner))
                {
                    activeEnemies.Add(planet.Owner);
                }
            }
            
            if (showDebugInfo)
                Debug.Log($"[EnemyAI] Active enemies: {string.Join(", ", activeEnemies)}");
        }
        
        // ═══════════════════════════════════════════
        // AI LOOP
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Start the AI decision loop
        /// </summary>
        public void StartAI()
        {
            if (aiLoopCoroutine != null)
            {
                StopCoroutine(aiLoopCoroutine);
            }
            
            aiLoopCoroutine = StartCoroutine(AIDecisionLoop());
            
            if (showDebugInfo)
                Debug.Log("[EnemyAI] AI Started");
        }
        
        /// <summary>
        /// Stop the AI decision loop
        /// </summary>
        public void StopAI()
        {
            if (aiLoopCoroutine != null)
            {
                StopCoroutine(aiLoopCoroutine);
                aiLoopCoroutine = null;
            }
            
            if (showDebugInfo)
                Debug.Log("[EnemyAI] AI Stopped");
        }
        
        /// <summary>
        /// Main AI decision loop coroutine
        /// </summary>
        private IEnumerator AIDecisionLoop()
        {
            // Initial delay to let level setup
            yield return new WaitForSeconds(1f);
            
            while (true)
            {
                if (GameManager.Instance != null && GameManager.Instance.IsPlaying)
                {
                    // Each enemy makes decisions
                    foreach (OwnerType enemy in activeEnemies)
                    {
                        MakeDecision(enemy);
                        
                        // Small delay between enemies
                        yield return new WaitForSeconds(0.1f);
                    }
                }
                
                // Wait for next decision cycle
                float jitter = Random.Range(-0.3f, 0.3f);
                yield return new WaitForSeconds(decisionInterval + jitter);
            }
        }
        
        // ═══════════════════════════════════════════
        // DECISION MAKING
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Make a decision for a specific enemy
        /// </summary>
        private void MakeDecision(OwnerType enemy)
        {
            // Get this enemy's planets
            List<Planet> myPlanets = GetPlanetsByOwner(enemy);
            if (myPlanets.Count == 0) return;
            
            // Get potential targets
            List<Planet> neutralPlanets = GetPlanetsByOwner(OwnerType.Neutral);
            List<Planet> playerPlanets = GetPlanetsByOwner(OwnerType.Player);
            List<Planet> otherEnemyPlanets = GetOtherEnemyPlanets(enemy);
            
            // Evaluate best action
            AIAction bestAction = EvaluateBestAction(enemy, myPlanets, neutralPlanets, playerPlanets, otherEnemyPlanets);
            
            if (bestAction != null)
            {
                ExecuteAction(bestAction);
            }
        }
        
        /// <summary>
        /// Evaluate and find the best action to take
        /// </summary>
        private AIAction EvaluateBestAction(OwnerType enemy, List<Planet> myPlanets, 
            List<Planet> neutralPlanets, List<Planet> playerPlanets, List<Planet> otherEnemyPlanets)
        {
            List<AIAction> possibleActions = new List<AIAction>();
            
            // Evaluate attacking neutrals
            foreach (Planet neutral in neutralPlanets)
            {
                AIAction action = EvaluateAttack(myPlanets, neutral, true);
                if (action != null)
                {
                    action.priority *= neutralPriority;
                    possibleActions.Add(action);
                }
            }
            
            // Evaluate attacking player
            foreach (Planet playerPlanet in playerPlanets)
            {
                AIAction action = EvaluateAttack(myPlanets, playerPlanet, false);
                if (action != null)
                {
                    action.priority *= (1f - neutralPriority);
                    possibleActions.Add(action);
                }
            }
            
            // Evaluate attacking other enemies (if Strategic or higher)
            if (currentDifficulty >= AIDifficulty.Strategic)
            {
                foreach (Planet otherEnemy in otherEnemyPlanets)
                {
                    AIAction action = EvaluateAttack(myPlanets, otherEnemy, false);
                    if (action != null)
                    {
                        action.priority *= 0.3f; // Lower priority for enemy vs enemy
                        possibleActions.Add(action);
                    }
                }
            }
            
            // Evaluate reinforcing weak planets (if Defensive or higher)
            if (currentDifficulty >= AIDifficulty.Defensive)
            {
                AIAction reinforceAction = EvaluateReinforce(myPlanets);
                if (reinforceAction != null)
                {
                    possibleActions.Add(reinforceAction);
                }
            }
            
            // Sort by priority and return best
            if (possibleActions.Count > 0)
            {
                possibleActions.Sort((a, b) => b.priority.CompareTo(a.priority));
                return possibleActions[0];
            }
            
            return null;
        }
        
        /// <summary>
        /// Evaluate an attack action
        /// </summary>
        private AIAction EvaluateAttack(List<Planet> myPlanets, Planet target, bool isNeutral)
        {
            // Find best attacker(s) for this target
            List<Planet> attackers = new List<Planet>();
            int totalAttackerShips = 0;
            
            // Sort my planets by distance to target
            var sortedPlanets = myPlanets
                .Where(p => !p.IsSendingShips) // Don't use planets already attacking
                .OrderBy(p => p.GetDistanceTo(target))
                .ToList();
            
            foreach (Planet planet in sortedPlanets)
            {
                // Check if this planet has enough ships
                int available = planet.ShipCount;
                
                // Keep some ships for defense (based on difficulty)
                int reserve = currentDifficulty switch
                {
                    AIDifficulty.Passive => available / 2,
                    AIDifficulty.Defensive => available / 3,
                    AIDifficulty.Aggressive => available / 4,
                    AIDifficulty.Strategic => available / 5,
                    AIDifficulty.Brutal => 0,
                    _ => available / 3
                };
                
                int toSend = available - reserve;
                if (toSend > 5)
                {
                    attackers.Add(planet);
                    totalAttackerShips += toSend;
                }
                
                // Stop if we have enough
                if (totalAttackerShips >= target.ShipCount * attackThreshold)
                {
                    break;
                }
            }
            
            // Check if attack is viable
            if (attackers.Count == 0) return null;
            
            float strengthRatio = (float)totalAttackerShips / Mathf.Max(1, target.ShipCount);
            
            if (strengthRatio < attackThreshold)
            {
                // Not strong enough
                return null;
            }
            
            // Calculate priority
            float priority = strengthRatio;
            
            // Bonus for being close
            float avgDistance = attackers.Average(p => p.GetDistanceTo(target));
            priority += (10f - avgDistance) * 0.1f;
            
            // Bonus for high-value targets
            float targetValue = target.PlanetData?.productionRate ?? 1f;
            priority += targetValue * 0.5f;
            
            // Penalty for attacking player's strong planets (unless aggressive)
            if (!isNeutral && target.ShipCount > 50 && currentDifficulty < AIDifficulty.Aggressive)
            {
                priority *= 0.5f;
            }
            
            return new AIAction
            {
                actionType = AIActionType.Attack,
                attackers = attackers,
                target = target,
                priority = priority
            };
        }
        
        /// <summary>
        /// Evaluate reinforcing a weak planet
        /// </summary>
        private AIAction EvaluateReinforce(List<Planet> myPlanets)
        {
            if (myPlanets.Count < 2) return null;
            
            // Find weakest planet
            Planet weakest = myPlanets.OrderBy(p => p.ShipCount).FirstOrDefault();
            if (weakest == null || weakest.ShipCount > 30) return null;
            
            // Find strongest planet that can reinforce
            Planet strongest = myPlanets
                .Where(p => p != weakest && !p.IsSendingShips && p.ShipCount > 40)
                .OrderByDescending(p => p.ShipCount)
                .FirstOrDefault();
            
            if (strongest == null) return null;
            
            return new AIAction
            {
                actionType = AIActionType.Reinforce,
                attackers = new List<Planet> { strongest },
                target = weakest,
                priority = 0.3f // Lower priority than attacks
            };
        }
        
        /// <summary>
        /// Execute an AI action
        /// </summary>
        private void ExecuteAction(AIAction action)
        {
            if (action.attackers == null || action.target == null) return;
            
            foreach (Planet attacker in action.attackers)
            {
                if (attacker != null && !attacker.IsSendingShips)
                {
                    attacker.StartAttacking(action.target);
                    
                    if (showDebugInfo)
                        Debug.Log($"[EnemyAI] {attacker.Owner} attacking {action.target.name} from {attacker.name}");
                }
            }
        }
        
        // ═══════════════════════════════════════════
        // HELPER METHODS
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Get all planets owned by a specific owner
        /// </summary>
        private List<Planet> GetPlanetsByOwner(OwnerType owner)
        {
            return GameManager.Instance?.AllPlanets?
                .Where(p => p.Owner == owner)
                .ToList() ?? new List<Planet>();
        }
        
        /// <summary>
        /// Get planets owned by enemies other than the specified one
        /// </summary>
        private List<Planet> GetOtherEnemyPlanets(OwnerType excludeEnemy)
        {
            return GameManager.Instance?.AllPlanets?
                .Where(p => p.IsEnemyOwned && p.Owner != excludeEnemy)
                .ToList() ?? new List<Planet>();
        }
    }
    
    // ═══════════════════════════════════════════
    // AI ACTION DATA
    // ═══════════════════════════════════════════
    
    /// <summary>
    /// Types of actions AI can take
    /// </summary>
    public enum AIActionType
    {
        Attack,
        Reinforce,
        Defend
    }
    
    /// <summary>
    /// Represents a potential AI action
    /// </summary>
    public class AIAction
    {
        public AIActionType actionType;
        public List<Planet> attackers;
        public Planet target;
        public float priority;
    }
}