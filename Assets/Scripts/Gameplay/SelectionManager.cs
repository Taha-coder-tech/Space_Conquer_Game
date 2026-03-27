// Location: Assets/Scripts/Gameplay/SelectionManager.cs
using UnityEngine;
using System.Collections.Generic;

namespace SpaceConquest
{
    /// <summary>
    /// Manages visual feedback for planet selection
    /// Shows selection indicators and handles multi-select visuals
    /// </summary>
    public class SelectionManager : MonoBehaviour
    {
        // ═══════════════════════════════════════════
        // SINGLETON
        // ═══════════════════════════════════════════
        
        public static SelectionManager Instance { get; private set; }
        
        // ═══════════════════════════════════════════
        // SERIALIZED FIELDS
        // ═══════════════════════════════════════════
        
        [Header("═══ VISUAL PREFABS ═══")]
        [SerializeField] private GameObject selectionIndicatorPrefab;
        [SerializeField] private GameObject attackLinePrefab;
        
        [Header("═══ SELECTION COLORS ═══")]
        [SerializeField] private Color selectionColor = new Color(1f, 1f, 1f, 0.5f);
        [SerializeField] private Color validTargetColor = new Color(0f, 1f, 0f, 0.5f);
        [SerializeField] private Color invalidTargetColor = new Color(1f, 0f, 0f, 0.5f);
        
        [Header("═══ ANIMATION ═══")]
        [SerializeField] private float pulseSpeed = 2f;
        [SerializeField] private float pulseAmount = 0.2f;
        
        // ═══════════════════════════════════════════
        // PRIVATE FIELDS
        // ═══════════════════════════════════════════
        
        private List<Planet> currentSelection = new List<Planet>();
        private Dictionary<Planet, GameObject> selectionIndicators = new Dictionary<Planet, GameObject>();
        private List<LineRenderer> attackLines = new List<LineRenderer>();
        
        private Transform indicatorContainer;
        
        // ═══════════════════════════════════════════
        // PROPERTIES
        // ═══════════════════════════════════════════
        
        public List<Planet> CurrentSelection => currentSelection;
        public int SelectionCount => currentSelection.Count;
        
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
            
            // Create container for indicators
            GameObject container = new GameObject("SelectionIndicators");
            container.transform.SetParent(transform);
            indicatorContainer = container.transform;
        }
        
        private void Update()
        {
            // Animate selection indicators
            AnimateSelectionIndicators();
        }
        
        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
        
        // ═══════════════════════════════════════════
        // SELECTION CALLBACKS
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Called when a planet is selected
        /// </summary>
        public void OnPlanetSelected(Planet planet)
        {
            if (planet == null) return;
            if (currentSelection.Contains(planet)) return;
            
            currentSelection.Add(planet);
            
            // Create visual indicator
            CreateSelectionIndicator(planet);
        }
        
        /// <summary>
        /// Called when selection is cleared
        /// </summary>
        public void OnSelectionCleared()
        {
            currentSelection.Clear();
            
            // Remove all indicators
            foreach (var kvp in selectionIndicators)
            {
                if (kvp.Value != null)
                {
                    Destroy(kvp.Value);
                }
            }
            selectionIndicators.Clear();
            
            // Clear attack lines
            ClearAttackLines();
        }
        
        // ═══════════════════════════════════════════
        // VISUAL INDICATORS
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Create a selection indicator around a planet
        /// </summary>
        private void CreateSelectionIndicator(Planet planet)
        {
            if (selectionIndicatorPrefab == null) return;
            if (selectionIndicators.ContainsKey(planet)) return;
            
            GameObject indicator = Instantiate(selectionIndicatorPrefab, indicatorContainer);
            indicator.transform.position = planet.transform.position;
            
            // Scale to planet size
            float scale = planet.PlanetData?.GetBaseScale() ?? 1f;
            indicator.transform.localScale = Vector3.one * scale * 1.5f;
            
            // Set color
            SpriteRenderer sr = indicator.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = selectionColor;
            }
            
            selectionIndicators[planet] = indicator;
        }
        
        /// <summary>
        /// Animate all selection indicators with pulse effect
        /// </summary>
        private void AnimateSelectionIndicators()
        {
            float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
            
            foreach (var kvp in selectionIndicators)
            {
                if (kvp.Value != null && kvp.Key != null)
                {
                    float baseScale = kvp.Key.PlanetData?.GetBaseScale() ?? 1f;
                    kvp.Value.transform.localScale = Vector3.one * baseScale * 1.5f * pulse;
                }
            }
        }
        
        /// <summary>
        /// Show attack lines from selected planets to target
        /// </summary>
        public void ShowAttackLines(Planet target)
        {
            ClearAttackLines();
            
            if (target == null) return;
            if (attackLinePrefab == null) return;
            
            foreach (Planet planet in currentSelection)
            {
                if (planet == null || planet == target) continue;
                
                GameObject lineObj = Instantiate(attackLinePrefab, indicatorContainer);
                LineRenderer line = lineObj.GetComponent<LineRenderer>();
                
                if (line != null)
                {
                    line.positionCount = 2;
                    line.SetPosition(0, planet.transform.position);
                    line.SetPosition(1, target.transform.position);
                    
                    // Color based on target type
                    Color lineColor = target.IsPlayerOwned ? validTargetColor : validTargetColor;
                    line.startColor = lineColor;
                    line.endColor = lineColor;
                    
                    attackLines.Add(line);
                }
            }
        }
        
        /// <summary>
        /// Clear all attack line visuals
        /// </summary>
        private void ClearAttackLines()
        {
            foreach (LineRenderer line in attackLines)
            {
                if (line != null)
                {
                    Destroy(line.gameObject);
                }
            }
            attackLines.Clear();
        }
        
        /// <summary>
        /// Highlight a target planet
        /// </summary>
        public void HighlightTarget(Planet target, bool isValid)
        {
            // Could add a highlight effect on the target planet
            // For now, handled by the Planet's own selection state
        }
        
        // ═══════════════════════════════════════════
        // UTILITY
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Get total ships from all selected planets
        /// </summary>
        public int GetTotalSelectedShips()
        {
            int total = 0;
            foreach (Planet planet in currentSelection)
            {
                if (planet != null)
                {
                    total += planet.ShipCount;
                }
            }
            return total;
        }
    }
}