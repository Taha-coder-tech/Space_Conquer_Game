// Location: Assets/Scripts/Gameplay/Planet.cs
using UnityEngine;
using TMPro;
using System.Collections;

namespace SpaceConquest
{
    /// <summary>
    /// Represents a planet in the game
    /// Handles ownership, ship production, and visual updates
    /// </summary>
    public class Planet : MonoBehaviour
    {
        // ═══════════════════════════════════════════
        // SERIALIZED FIELDS
        // ═══════════════════════════════════════════
        
        [Header("═══ DATA ═══")]
        [SerializeField] private PlanetData planetData;
        
        [Header("═══ INITIAL SETUP (For Manual Placement) ═══")]
        [Tooltip("Who owns this planet at the start")]
        [SerializeField] private OwnerType startingOwner = OwnerType.Neutral;
        [Tooltip("How many ships this planet starts with")]
        [SerializeField] private int startingShips = 20;
        
        [Header("═══ VISUAL REFERENCES ═══")]
        [SerializeField] private Transform planetModel;
        [SerializeField] private SpriteRenderer glowOutline;
        [SerializeField] private TextMeshPro shipCountText;
        [SerializeField] private ParticleSystem captureEffect;
        
        [Header("═══ OWNER COLORS ═══")]
        [SerializeField] private Color playerColor = new Color(0f, 0.75f, 1f, 1f); // Blue
        [SerializeField] private Color enemy1Color = new Color(1f, 0.27f, 0.27f, 1f); // Red
        [SerializeField] private Color enemy2Color = new Color(1f, 0.5f, 0f, 1f); // Orange
        [SerializeField] private Color enemy3Color = new Color(0.6f, 0.2f, 0.8f, 1f); // Purple
        [SerializeField] private Color enemy4Color = new Color(0.2f, 0.8f, 0.2f, 1f); // Green
        [SerializeField] private Color neutralColor = new Color(0.8f, 0.8f, 0.8f, 1f); // White/Gray
        
        [Header("═══ SETTINGS ═══")]
        [SerializeField] private float productionInterval = 1f;
        
        // ═══════════════════════════════════════════
        // PRIVATE FIELDS
        // ═══════════════════════════════════════════
        
        private OwnerType owner = OwnerType.Neutral;
        private int shipCount = 0;
        private float productionTimer = 0f;
        private bool isProducing = true;
        private bool isSendingShips = false;
        private Planet attackTarget = null;
        private Coroutine sendingCoroutine = null;
        private bool isShielded = false;

        // Selection state
        private bool isSelected = false;
        
        // ═══════════════════════════════════════════
        // PROPERTIES
        // ═══════════════════════════════════════════
        
        public PlanetData PlanetData => planetData;
        public OwnerType Owner => owner;
        public int ShipCount => shipCount;
        public bool IsSelected => isSelected;
        public bool IsSendingShips => isSendingShips;
        public Planet AttackTarget => attackTarget;
        public bool IsShielded => isShielded;

        /// <summary>
        /// Is this planet owned by the player?
        /// </summary>
        public bool IsPlayerOwned => owner == OwnerType.Player;
        
        /// <summary>
        /// Is this planet owned by any enemy?
        /// </summary>
        public bool IsEnemyOwned => owner != OwnerType.Player && owner != OwnerType.Neutral;
        
        /// <summary>
        /// Is this planet neutral?
        /// </summary>
        public bool IsNeutral => owner == OwnerType.Neutral;
        
        // ═══════════════════════════════════════════
        // UNITY LIFECYCLE
        // ═══════════════════════════════════════════
        
        private void Start()
        {
            // If not initialized yet, use starting values
            if (startingOwner != OwnerType.Neutral || startingShips > 0)
            {
                owner = startingOwner;
                shipCount = startingShips;
            }
            
            // Register with GameManager
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RegisterPlanet(this);
            }
            
            // Initial setup
            UpdateVisuals();
        }
        // Add this method:
/// <summary>
/// Set shield state (from Shield ability)
/// </summary>
public void SetShielded(bool shielded)
{
    isShielded = shielded;
    
    // Could add visual indicator here
    if (shielded)
    {
        // Show shield visual
    }
    else
    {
        // Hide shield visual
    }
}

  // ═══════════════════════════════════════════
  // CAPTURE / COMBAT
  // ═══════════════════════════════════════════

// Modify ReceiveAttack method to check for shield:
/// <summary>
/// Handle incoming ship attacking this planet
/// </summary>
public void ReceiveAttack(Spaceship attackingShip)
{
    if (attackingShip == null) return;
    
    OwnerType attackerOwner = attackingShip.Owner;
    
    // Same team - add ships (transfer)
    if (attackerOwner == owner)
    {
        AddShips(1);
        return;
    }
    
    // CHECK FOR SHIELD - deflect attack
    if (isShielded && owner == OwnerType.Player)
    {
        // Ship is deflected, do nothing
        return;
    }
    
    // Different team - combat
    if (shipCount > 0)
    {
        // Remove one ship (combat)
        RemoveShips(1);
    }
    else
    {
        // Planet captured!
        OwnerType previousOwner = owner;
        SetOwner(attackerOwner);
        AddShips(1);
        
        if (captureEffect != null)
        {
            captureEffect.Play();
        }
        
        GameEvents.TriggerPlanetCaptured(this, previousOwner, attackerOwner);
    }
}

        private void Update()
        {
            // Rotate planet model
            if (planetModel != null && planetData != null)
            {
                planetModel.Rotate(Vector3.up, planetData.rotationSpeed * Time.deltaTime);
            }
            
            // Handle ship production
            HandleProduction();
        }
        
        private void OnDestroy()
        {
            GameManager.Instance?.UnregisterPlanet(this);
        }
        
        // ═══════════════════════════════════════════
        // INITIALIZATION
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Initialize the planet with specific data
        /// </summary>
        public void Initialize(PlanetData data, OwnerType startingOwner, int startingShips = 0)
        {
            planetData = data;
            owner = startingOwner;
            
            // Set starting ships
            if (startingShips > 0)
            {
                shipCount = startingShips;
            }
            else if (startingOwner == OwnerType.Neutral)
            {
                shipCount = data.startingUnitsNeutral;
            }
            else
            {
                shipCount = data.startingUnitsOwned;
            }
            
            // Apply player upgrades if this is player's planet
            if (startingOwner == OwnerType.Player && UpgradeManager.Instance != null)
            {
                shipCount += UpgradeManager.Instance.GetStartingShipsBonus();
            }
            
            // Set scale
            transform.localScale = data.GetActualScale();
            
            // Setup visuals
            UpdateVisuals();
        }
        
        // ═══════════════════════════════════════════
        // PRODUCTION
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Handle ship production over time
        /// </summary>
        private void HandleProduction()
        {
            // Only produce if owned (not neutral) and not sending ships
            if (owner == OwnerType.Neutral) return;
            if (isSendingShips) return; // Stop production while sending
            if (planetData == null) return;
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;
            
            productionTimer += Time.deltaTime;
            
            // Calculate production rate with modifiers
            float productionRate = planetData.productionRate;
            
            // Apply player upgrades
            if (owner == OwnerType.Player && UpgradeManager.Instance != null)
            {
                productionRate *= (1f + UpgradeManager.Instance.GetProductionBonus());
            }
            
            // Apply enemy difficulty multiplier
            if (IsEnemyOwned && GameManager.Instance != null)
            {
                LevelData levelData = LevelManager.Instance?.CurrentLevelData;
                if (levelData != null)
                {
                    productionRate *= levelData.enemyProductionMultiplier;
                }
            }
            
            float interval = 1f / productionRate;
            
            if (productionTimer >= interval)
            {
                productionTimer -= interval;
                AddShips(1);
            }
        }
        
        // ═══════════════════════════════════════════
        // SHIP MANAGEMENT
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Add ships to this planet
        /// </summary>
        public void AddShips(int amount)
        {
            int maxShips = planetData?.maxShips ?? 200;
            shipCount = Mathf.Min(shipCount + amount, maxShips);
            UpdateShipCountDisplay();
            GameEvents.TriggerPlanetShipsChanged(this, shipCount);
        }
        
        /// <summary>
        /// Remove ships from this planet
        /// </summary>
        public int RemoveShips(int amount)
        {
            int removed = Mathf.Min(amount, shipCount);
            shipCount -= removed;
            UpdateShipCountDisplay();
            GameEvents.TriggerPlanetShipsChanged(this, shipCount);
            return removed;
        }
        
        /// <summary>
        /// Set exact ship count
        /// </summary>
        public void SetShipCount(int count)
        {
            shipCount = Mathf.Max(0, count);
            UpdateShipCountDisplay();
            GameEvents.TriggerPlanetShipsChanged(this, shipCount);
        }
        
        // ═══════════════════════════════════════════
        // ATTACKING
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Start sending ships to target planet
        /// </summary>
        public void StartAttacking(Planet target)
        {
            if (target == null) return;
            if (target == this) return;
            if (shipCount <= 0) return;
            
            attackTarget = target;
            isSendingShips = true;
            
            // Stop any existing sending coroutine
            if (sendingCoroutine != null)
            {
                StopCoroutine(sendingCoroutine);
            }
            
            // Start new sending coroutine
            sendingCoroutine = StartCoroutine(SendShipsCoroutine());
            
            GameEvents.TriggerShipsLaunched(this, target, shipCount);
        }
        
        /// <summary>
        /// Stop sending ships
        /// </summary>
        public void StopAttacking()
        {
            isSendingShips = false;
            attackTarget = null;
            
            if (sendingCoroutine != null)
            {
                StopCoroutine(sendingCoroutine);
                sendingCoroutine = null;
            }
            
            GameEvents.TriggerStopSendingCommand(this);
        }
        
        /// <summary>
        /// Coroutine that sends ships one by one with delay
        /// </summary>
        private IEnumerator SendShipsCoroutine()
        {
            float delay = 0.1f; // Delay between each ship (State.io style)
            
            while (isSendingShips && shipCount > 0 && attackTarget != null)
            {
                // Spawn one ship
                SpawnShip(attackTarget);
                RemoveShips(1);
                
                yield return new WaitForSeconds(delay);
            }
            
            // Finished sending
            isSendingShips = false;
            attackTarget = null;
            sendingCoroutine = null;
        }
        
        /// <summary>
        /// Spawn a single spaceship heading to target
        /// </summary>
        private void SpawnShip(Planet target)
        {
            // Get ship prefab from SpaceshipSpawner
            Spaceship ship = SpaceshipSpawner.Instance?.SpawnShip(this, target);
            
            if (ship != null)
            {
                ship.Initialize(owner, this, target);
            }
        }
               
        // ═══════════════════════════════════════════
        // OWNERSHIP
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Change the owner of this planet
        /// </summary>
        public void SetOwner(OwnerType newOwner)
        {
            OwnerType previousOwner = owner;
            owner = newOwner;
            
            UpdateVisuals();
            
            if (previousOwner != newOwner)
            {
                GameEvents.TriggerPlanetCaptured(this, previousOwner, newOwner);
            }
        }
        
        // ═══════════════════════════════════════════
        // SELECTION
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Select this planet (for multi-planet attack)
        /// </summary>
        public void Select()
        {
            isSelected = true;
            UpdateVisuals();
        }
        
        /// <summary>
        /// Deselect this planet
        /// </summary>
        public void Deselect()
        {
            isSelected = false;
            UpdateVisuals();
        }
        
        // ═══════════════════════════════════════════
        // VISUALS
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Update all visual elements based on current state
        /// </summary>
        private void UpdateVisuals()
        {
            UpdateGlowColor();
            UpdateShipCountDisplay();
        }
        
        /// <summary>
        /// Update the glow outline color based on owner
        /// </summary>
        private void UpdateGlowColor()
        {
            if (glowOutline == null) return;
            
            Color targetColor = GetOwnerColor();
            
            // Make glow brighter if selected
            if (isSelected)
            {
                targetColor = Color.Lerp(targetColor, Color.white, 0.5f);
            }
            
            glowOutline.color = targetColor;
        }
        
        /// <summary>
        /// Get the color for the current owner
        /// </summary>
        public Color GetOwnerColor()
        {
            return owner switch
            {
                OwnerType.Player => playerColor,
                OwnerType.Enemy1 => enemy1Color,
                OwnerType.Enemy2 => enemy2Color,
                OwnerType.Enemy3 => enemy3Color,
                OwnerType.Enemy4 => enemy4Color,
                _ => neutralColor
            };
        }
        
        /// <summary>
        /// Update the ship count display
        /// </summary>
        private void UpdateShipCountDisplay()
        {
            if (shipCountText != null)
            {
                shipCountText.text = shipCount.ToString();
                
                // Color the text based on owner
                shipCountText.color = GetOwnerColor();
            }
        }
        
        // ═══════════════════════════════════════════
        // UTILITY
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Get distance to another planet
        /// </summary>
        public float GetDistanceTo(Planet other)
        {
            if (other == null) return float.MaxValue;
            return Vector3.Distance(transform.position, other.transform.position);
        }
        
        /// <summary>
        /// Get direction to another planet (normalized)
        /// </summary>
        public Vector3 GetDirectionTo(Planet other)
        {
            if (other == null) return Vector3.zero;
            return (other.transform.position - transform.position).normalized;
        }
    }
}