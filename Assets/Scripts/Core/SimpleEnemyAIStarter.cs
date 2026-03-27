using UnityEngine;
using System.Collections;
using System.Linq;

namespace SpaceConquest
{
    /// <summary>
    /// Simple script to start the Enemy AI after level loads
    /// </summary>
    public class SimpleEnemyAIStarter : MonoBehaviour
    {
        [Header("═══ SETTINGS ═══")]
        [SerializeField] private float startDelay = 2f;
        [SerializeField] private float aiDecisionInterval = 3f;
        
        [Header("═══ DEBUG ═══")]
        [SerializeField] private bool showDebugInfo = true;
        
        private void Start()
        {
            StartCoroutine(StartAILoop());
        }
        
        private IEnumerator StartAILoop()
        {
            // Wait for level to load
            yield return new WaitForSeconds(startDelay);
            
            if (showDebugInfo)
            {
                Debug.Log("[SimpleEnemyAI] Starting AI...");
            }
            
            // Main AI loop
            while (true)
            {
                if (GameManager.Instance != null && GameManager.Instance.IsPlaying)
                {
                    MakeAIDecision();
                }
                
                yield return new WaitForSeconds(aiDecisionInterval);
            }
        }
        
        private void MakeAIDecision()
        {
            // Find all planets
            Planet[] allPlanets = FindObjectsOfType<Planet>();
            
            if (allPlanets.Length == 0) return;
            
            // Find enemy planets
            Planet[] enemyPlanets = allPlanets.Where(p => p.IsEnemyOwned && p.ShipCount > 5).ToArray();
            
            if (enemyPlanets.Length == 0) return;
            
            // Each enemy planet makes a decision
            foreach (Planet enemyPlanet in enemyPlanets)
            {
                // Find potential targets
                Planet[] targets = allPlanets.Where(p => 
                    p.Owner != enemyPlanet.Owner && // Not same owner
                    !p.IsEnemyOwned // Not another enemy
                ).ToArray();
                
                if (targets.Length == 0) continue;
                
                // Choose best target
                Planet bestTarget = ChooseBestTarget(enemyPlanet, targets);
                
                if (bestTarget != null)
                {
                    // Attack!
                    enemyPlanet.StartAttacking(bestTarget);
                    
                    if (showDebugInfo)
                    {
                        Debug.Log($"[SimpleEnemyAI] {enemyPlanet.name} attacking {bestTarget.name}");
                    }
                }
            }
        }
        
        private Planet ChooseBestTarget(Planet attacker, Planet[] targets)
        {
            if (targets.Length == 0) return null;
            
            Planet bestTarget = null;
            float bestScore = float.MinValue;
            
            foreach (Planet target in targets)
            {
                float score = EvaluateTarget(attacker, target);
                
                if (score > bestScore)
                {
                    bestScore = score;
                    bestTarget = target;
                }
            }
            
            return bestTarget;
        }
        
        private float EvaluateTarget(Planet attacker, Planet target)
        {
            float score = 0f;
            
            // Distance (closer is better)
            float distance = Vector3.Distance(attacker.transform.position, target.transform.position);
            score -= distance * 0.5f;
            
            // Strength difference (weaker targets are better)
            int strengthDiff = attacker.ShipCount - target.ShipCount;
            score += strengthDiff * 2f;
            
            // Prefer player planets over neutral
            if (target.IsPlayerOwned)
            {
                score += 20f; // High priority to attack player!
            }
            else if (target.IsNeutral)
            {
                score += 5f; // Lower priority for neutrals
            }
            
            // Prefer targets we can actually capture
            if (attacker.ShipCount > target.ShipCount)
            {
                score += 30f; // Big bonus for winnable fights
            }
            
            return score;
        }
    }
}
