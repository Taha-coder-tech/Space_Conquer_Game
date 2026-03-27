// Location: Assets/Scripts/Core/InputManager.cs
using UnityEngine;
using System.Collections.Generic;

namespace SpaceConquest
{
    /// <summary>
    /// Handles all touch/mouse input for the game
    /// Manages dragging, tapping, and multi-planet selection
    /// </summary>
    public class InputManager : MonoBehaviour
    {
        // ═══════════════════════════════════════════
        // SINGLETON
        // ═══════════════════════════════════════════
        
        public static InputManager Instance { get; private set; }
        
        // ═══════════════════════════════════════════
        // SERIALIZED FIELDS
        // ═══════════════════════════════════════════
        
        [Header("═══ REFERENCES ═══")]
        [SerializeField] private Camera mainCamera;
        [SerializeField] private SelectionManager selectionManager;
        
        [Header("═══ SETTINGS ═══")]
        [Tooltip("How far to drag before it counts as a drag, not a tap")]
        [SerializeField] private float dragThreshold = 0.3f;
        
        [Tooltip("Layer mask for planet detection")]
        [SerializeField] private LayerMask planetLayerMask;
        
        [Tooltip("Maximum distance to detect planet from touch")]
        [SerializeField] private float planetDetectionRadius = 1.5f;
        
        [Header("═══ DEBUG ═══")]
        [SerializeField] private bool showDebugInfo = false;
        [SerializeField] private bool showDragLine = true;
        [SerializeField] private LineRenderer dragLineRenderer;
        
        // ═══════════════════════════════════════════
        // PRIVATE FIELDS
        // ═══════════════════════════════════════════
        
        private bool isDragging = false;
        private bool isValidDrag = false;
        private Vector3 dragStartPosition;
        private Vector3 currentDragPosition;
        private Planet dragStartPlanet;
        private List<Planet> selectedPlanets = new List<Planet>();
        
        // Touch tracking
        private int activeTouchId = -1;
        
        // ═══════════════════════════════════════════
        // PROPERTIES
        // ═══════════════════════════════════════════
        
        public bool IsDragging => isDragging;
        public Planet DragStartPlanet => dragStartPlanet;
        public List<Planet> SelectedPlanets => selectedPlanets;
        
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
            // Get camera if not assigned
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }
            
            // Get selection manager if not assigned
            if (selectionManager == null)
            {
                selectionManager = FindFirstObjectByType<SelectionManager>();
            }
            
            // Setup drag line
            if (dragLineRenderer != null)
            {
                dragLineRenderer.positionCount = 2;
                dragLineRenderer.enabled = false;
            }
        }
        
        private void Update()
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;
            
            // Handle input based on platform
            #if UNITY_EDITOR || UNITY_STANDALONE
                HandleMouseInput();
            #else
                HandleTouchInput();
            #endif
            
            // Update drag line visual
            UpdateDragLine();
        }
        
        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
        
        // ═══════════════════════════════════════════
        // MOUSE INPUT (Editor & Standalone)
        // ═══════════════════════════════════════════
        
        private void HandleMouseInput()
        {
            Vector3 mouseWorldPos = GetMouseWorldPosition();
            
            // Mouse button down - start drag
            if (Input.GetMouseButtonDown(0))
            {
                OnInputStart(mouseWorldPos);
            }
            
            // Mouse button held - continue drag
            if (Input.GetMouseButton(0) && isDragging)
            {
                OnInputMove(mouseWorldPos);
            }
            
            // Mouse button released - end drag
            if (Input.GetMouseButtonUp(0))
            {
                OnInputEnd(mouseWorldPos);
            }
        }
        
        /// <summary>
        /// Get mouse position in world coordinates
        /// </summary>
        private Vector3 GetMouseWorldPosition()
        {
            Vector3 mousePos = Input.mousePosition;
            mousePos.z = Mathf.Abs(mainCamera.transform.position.z);
            return mainCamera.ScreenToWorldPoint(mousePos);
        }
        
        // ═══════════════════════════════════════════
        // TOUCH INPUT (Mobile)
        // ═══════════════════════════════════════════
        
        private void HandleTouchInput()
        {
            if (Input.touchCount == 0) return;
            
            Touch touch = Input.GetTouch(0);
            Vector3 touchWorldPos = GetTouchWorldPosition(touch);
            
            switch (touch.phase)
            {
                case TouchPhase.Began:
                    activeTouchId = touch.fingerId;
                    OnInputStart(touchWorldPos);
                    break;
                    
                case TouchPhase.Moved:
                case TouchPhase.Stationary:
                    if (touch.fingerId == activeTouchId && isDragging)
                    {
                        OnInputMove(touchWorldPos);
                    }
                    break;
                    
                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    if (touch.fingerId == activeTouchId)
                    {
                        OnInputEnd(touchWorldPos);
                        activeTouchId = -1;
                    }
                    break;
            }
        }
        
        /// <summary>
        /// Get touch position in world coordinates
        /// </summary>
        private Vector3 GetTouchWorldPosition(Touch touch)
        {
            Vector3 touchPos = touch.position;
            touchPos.z = Mathf.Abs(mainCamera.transform.position.z);
            return mainCamera.ScreenToWorldPoint(touchPos);
        }
        
        // ═══════════════════════════════════════════
        // INPUT HANDLERS
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Called when input starts (touch/click begins)
        /// </summary>
        private void OnInputStart(Vector3 worldPosition)
        {
            dragStartPosition = worldPosition;
            currentDragPosition = worldPosition;
            isDragging = true;
            isValidDrag = false;
            
            // Clear previous selection
            ClearSelection();
            
            // Check if started on a player planet
            Planet hitPlanet = GetPlanetAtPosition(worldPosition);
            
            if (hitPlanet != null && hitPlanet.IsPlayerOwned)
            {
                dragStartPlanet = hitPlanet;
                isValidDrag = true;
                
                // Add to selection
                AddToSelection(hitPlanet);
                
                if (showDebugInfo)
                    Debug.Log($"[InputManager] Drag started on planet: {hitPlanet.name}");
            }
            else
            {
                dragStartPlanet = null;
            }
        }
        
        /// <summary>
        /// Called when input moves (drag)
        /// </summary>
        private void OnInputMove(Vector3 worldPosition)
        {
            currentDragPosition = worldPosition;
            
            if (!isValidDrag) return;
            
            // Check if dragged over another player planet (for multi-select)
            Planet hitPlanet = GetPlanetAtPosition(worldPosition);
            
            if (hitPlanet != null && hitPlanet.IsPlayerOwned && !selectedPlanets.Contains(hitPlanet))
            {
                AddToSelection(hitPlanet);
                
                if (showDebugInfo)
                    Debug.Log($"[InputManager] Added planet to selection: {hitPlanet.name}");
            }
        }
        
        /// <summary>
        /// Called when input ends (touch/click released)
        /// </summary>
        private void OnInputEnd(Vector3 worldPosition)
        {
            currentDragPosition = worldPosition;
            
            // Calculate drag distance
            float dragDistance = Vector3.Distance(dragStartPosition, worldPosition);
            
            // Check what we released on
            Planet targetPlanet = GetPlanetAtPosition(worldPosition);
            
            if (isValidDrag && dragDistance > dragThreshold && targetPlanet != null)
            {
                // Valid attack command
                if (targetPlanet.IsPlayerOwned && selectedPlanets.Contains(targetPlanet))
                {
                    // Tapped on already selected planet - this is stop sending
                    HandleTapOnOwnPlanet(targetPlanet);
                }
                else
                {
                    // Attack/Transfer command
                    HandleAttackCommand(targetPlanet);
                }
            }
            else if (isValidDrag && dragDistance <= dragThreshold && dragStartPlanet != null)
            {
                // This was a tap, not a drag - stop sending ships
                HandleTapOnOwnPlanet(dragStartPlanet);
            }
            
            // Reset state
            isDragging = false;
            isValidDrag = false;
            ClearSelection();
            
            // Hide drag line
            if (dragLineRenderer != null)
            {
                dragLineRenderer.enabled = false;
            }
        }
        
        // ═══════════════════════════════════════════
        // COMMAND HANDLERS
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Handle attack command (drag released on target)
        /// </summary>
        private void HandleAttackCommand(Planet target)
        {
            if (selectedPlanets.Count == 0) return;
            if (target == null) return;
            
            // All selected planets attack the target
            foreach (Planet planet in selectedPlanets)
            {
                if (planet != target) // Don't attack self
                {
                    planet.StartAttacking(target);
                }
            }
            
            // Trigger event
            GameEvents.TriggerAttackCommand(selectedPlanets.ToArray(), target);
            
            if (showDebugInfo)
                Debug.Log($"[InputManager] Attack command: {selectedPlanets.Count} planets → {target.name}");
        }
        
        /// <summary>
        /// Handle tap on own planet (stop sending)
        /// </summary>
        private void HandleTapOnOwnPlanet(Planet planet)
        {
            if (planet == null) return;
            if (!planet.IsPlayerOwned) return;
            
            // Stop sending ships from this planet
            planet.StopAttacking();
            
            if (showDebugInfo)
                Debug.Log($"[InputManager] Stop sending from: {planet.name}");
        }
        
        // ═══════════════════════════════════════════
        // SELECTION MANAGEMENT
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Add a planet to the current selection
        /// </summary>
        private void AddToSelection(Planet planet)
        {
            if (planet == null) return;
            if (selectedPlanets.Contains(planet)) return;
            
            selectedPlanets.Add(planet);
            planet.Select();
            
            // Notify selection manager
            selectionManager?.OnPlanetSelected(planet);
            
            // Trigger event
            GameEvents.TriggerPlanetsSelected(selectedPlanets.ToArray());
        }
        
        /// <summary>
        /// Clear all selected planets
        /// </summary>
        private void ClearSelection()
        {
            foreach (Planet planet in selectedPlanets)
            {
                if (planet != null)
                {
                    planet.Deselect();
                }
            }
            
            selectedPlanets.Clear();
            dragStartPlanet = null;
            
            // Notify selection manager
            selectionManager?.OnSelectionCleared();
        }
        
        // ═══════════════════════════════════════════
        // PLANET DETECTION
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Get planet at world position using overlap circle
        /// </summary>
        private Planet GetPlanetAtPosition(Vector3 worldPosition)
        {
            // Use 2D overlap circle
            Collider2D hit = Physics2D.OverlapCircle(worldPosition, planetDetectionRadius, planetLayerMask);
            
            if (hit != null)
            {
                return hit.GetComponent<Planet>();
            }
            
            // Fallback: Check all planets manually
            return GetNearestPlanet(worldPosition);
        }
        
        /// <summary>
        /// Get the nearest planet to a position (fallback detection)
        /// </summary>
        private Planet GetNearestPlanet(Vector3 worldPosition)
        {
            List<Planet> allPlanets = GameManager.Instance?.AllPlanets;
            if (allPlanets == null) return null;
            
            Planet nearest = null;
            float nearestDistance = planetDetectionRadius;
            
            foreach (Planet planet in allPlanets)
            {
                float distance = Vector3.Distance(worldPosition, planet.transform.position);
                
                // Account for planet size
                float planetRadius = planet.PlanetData?.GetBaseScale() ?? 1f;
                distance -= planetRadius * 0.5f;
                
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = planet;
                }
            }
            
            return nearest;
        }
        
        // ═══════════════════════════════════════════
        // DRAG LINE VISUAL
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Update the visual drag line
        /// </summary>
        private void UpdateDragLine()
        {
            if (dragLineRenderer == null) return;
            if (!showDragLine) return;
            
            if (isDragging && isValidDrag && dragStartPlanet != null)
            {
                dragLineRenderer.enabled = true;
                dragLineRenderer.SetPosition(0, dragStartPlanet.transform.position);
                dragLineRenderer.SetPosition(1, currentDragPosition);
                
                // Color based on valid target
                Planet targetPlanet = GetPlanetAtPosition(currentDragPosition);
                if (targetPlanet != null && targetPlanet != dragStartPlanet)
                {
                    dragLineRenderer.startColor = Color.green;
                    dragLineRenderer.endColor = Color.green;
                }
                else
                {
                    dragLineRenderer.startColor = Color.white;
                    dragLineRenderer.endColor = Color.gray;
                }
            }
            else
            {
                dragLineRenderer.enabled = false;
            }
        }
        
        // ═══════════════════════════════════════════
        // UTILITY
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Check if a position is over UI
        /// </summary>
        public bool IsPointerOverUI()
        {
            return UnityEngine.EventSystems.EventSystem.current?.IsPointerOverGameObject() ?? false;
        }
    }
}