// Location: Assets/Scripts/Gameplay/Spaceship.cs
using UnityEngine;

namespace SpaceConquest
{
    /// <summary>
    /// Represents a single spaceship unit
    /// Handles movement, collision, and combat
    /// </summary>
    public class Spaceship : MonoBehaviour
    {
        // ═══════════════════════════════════════════
        // SERIALIZED FIELDS
        // ═══════════════════════════════════════════
        
        [Header("═══ VISUAL REFERENCES ═══")]
        [SerializeField] private SpriteRenderer shipSprite;
        [SerializeField] private TrailRenderer trailRenderer;
        [SerializeField] private ParticleSystem explosionEffect;
        
        [Header("═══ SETTINGS ═══")]
        [SerializeField] private float baseSpeed = 5f;
        [SerializeField] private float arrivalDistance = 0.5f;
        [SerializeField] private float collisionRadius = 0.2f;
        
        [Header("═══ COLORS ═══")]
        [SerializeField] private Color playerColor = new Color(0f, 0.75f, 1f, 1f);
        [SerializeField] private Color enemyColor = new Color(1f, 0.27f, 0.27f, 1f);
        
        [Header("═══ CURVED PATH (Enemy) ═══")]
        [SerializeField] private bool usesCurvedPath = false;
        [SerializeField] private float curveStrength = 2f;
        
        // ═══════════════════════════════════════════
        // PRIVATE FIELDS
        // ═══════════════════════════════════════════
        
        private OwnerType owner;
        private Planet sourcePlanet;
        private Planet targetPlanet;
        private bool isActive = false;
        private float currentSpeed;
        
        // Path following
        private Vector3 startPosition;
        private Vector3 targetPosition;
        private Vector3 controlPoint; // For curved path
        private float journeyProgress = 0f;
        private float journeyLength;
        
        // Freeze ability effect
        private bool isFrozen = false;
        
        // ═══════════════════════════════════════════
        // PROPERTIES
        // ═══════════════════════════════════════════
        
        public OwnerType Owner => owner;
        public Planet SourcePlanet => sourcePlanet;
        public Planet TargetPlanet => targetPlanet;
        public bool IsActive => isActive;
        public bool IsFrozen => isFrozen;
        
        /// <summary>
        /// Is this ship owned by the player?
        /// </summary>
        public bool IsPlayerOwned => owner == OwnerType.Player;
        
        /// <summary>
        /// Is this ship owned by any enemy?
        /// </summary>
        public bool IsEnemyOwned => owner != OwnerType.Player && owner != OwnerType.Neutral;
        
        // ═══════════════════════════════════════════
        // UNITY LIFECYCLE
        // ═══════════════════════════════════════════
        
        private void Update()
        {
            if (!isActive) return;
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;
            if (isFrozen) return;
            
            MoveTowardsTarget();
            CheckCollisions();
        }
        
        private void OnDestroy()
        {
            GameManager.Instance?.UnregisterSpaceship(this);
        }
        
        // ═══════════════════════════════════════════
        // INITIALIZATION
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Initialize the spaceship with owner and targets
        /// </summary>
        public void Initialize(OwnerType shipOwner, Planet source, Planet target)
        {
            owner = shipOwner;
            sourcePlanet = source;
            targetPlanet = target;
            
            // Setup path
            startPosition = transform.position;
            targetPosition = target.transform.position;
            journeyLength = Vector3.Distance(startPosition, targetPosition);
            journeyProgress = 0f;
            
            // Calculate speed with modifiers
            currentSpeed = baseSpeed;
            
            // Player upgrades
            if (owner == OwnerType.Player && UpgradeManager.Instance != null)
            {
                currentSpeed *= (1f + UpgradeManager.Instance.GetSpeedBonus());
            }
            
            // Speed boost ability
            if (owner == OwnerType.Player && AbilityManager.Instance != null)
            {
                if (AbilityManager.Instance.IsAbilityActive(AbilityType.SpeedBoost))
                {
                    currentSpeed *= 2f;
                }
            }
            
            // Enemy difficulty multiplier
            if (IsEnemyOwned)
            {
                LevelData levelData = LevelManager.Instance?.CurrentLevelData;
                if (levelData != null)
                {
                    currentSpeed *= levelData.enemySpeedMultiplier;
                }
            }
            
            // Setup curved path for enemies
            usesCurvedPath = IsEnemyOwned;
            if (usesCurvedPath)
            {
                CalculateCurvedPath();
            }
            
            // Setup visuals
            UpdateVisuals();
            
            // Register with GameManager
            GameManager.Instance?.RegisterSpaceship(this);
            
            isActive = true;
        }
        
        /// <summary>
        /// Calculate control point for curved path
        /// </summary>
        private void CalculateCurvedPath()
        {
            Vector3 midPoint = (startPosition + targetPosition) / 2f;
            Vector3 direction = (targetPosition - startPosition).normalized;
            Vector3 perpendicular = new Vector3(-direction.y, direction.x, 0f);
            
            // Random curve direction
            float curveDirection = Random.value > 0.5f ? 1f : -1f;
            
            controlPoint = midPoint + perpendicular * curveStrength * curveDirection;
        }
        
        // ═══════════════════════════════════════════
        // MOVEMENT
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Move towards target planet
        /// </summary>
        private void MoveTowardsTarget()
        {
            if (targetPlanet == null)
            {
                // Target was destroyed, self-destruct
                DestroyShip(false);
                return;
            }
            
            // Update target position (in case planet moves)
            targetPosition = targetPlanet.transform.position;
            
            // Calculate movement
            float distanceThisFrame = currentSpeed * Time.deltaTime;
            journeyProgress += distanceThisFrame / journeyLength;
            journeyProgress = Mathf.Clamp01(journeyProgress);
            
            // Calculate new position
            Vector3 newPosition;
            if (usesCurvedPath)
            {
                // Quadratic Bezier curve for enemies
                newPosition = CalculateBezierPoint(journeyProgress);
            }
            else
            {
                // Straight line for player
                newPosition = Vector3.Lerp(startPosition, targetPosition, journeyProgress);
            }
            
            // Update rotation to face movement direction
            Vector3 moveDirection = (newPosition - transform.position).normalized;
            if (moveDirection != Vector3.zero)
            {
                float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0, 0, angle - 90f);
            }
            
            transform.position = newPosition;
            
            // Check if arrived at destination
            float distanceToTarget = Vector3.Distance(transform.position, targetPosition);
            if (distanceToTarget <= arrivalDistance)
            {
                ArriveAtPlanet();
            }
        }
        
        /// <summary>
        /// Calculate position on Bezier curve
        /// </summary>
        private Vector3 CalculateBezierPoint(float t)
        {
            float u = 1 - t;
            float tt = t * t;
            float uu = u * u;
            
            Vector3 point = uu * startPosition;
            point += 2 * u * t * controlPoint;
            point += tt * targetPosition;
            
            return point;
        }
        
        // ═══════════════════════════════════════════
        // ARRIVAL & COMBAT
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Handle arriving at target planet
        /// </summary>
        private void ArriveAtPlanet()
        {
            if (targetPlanet != null)
            {
                // Notify the planet
                targetPlanet.ReceiveAttack(this);
                
                // Trigger event
                GameEvents.TriggerShipReachedPlanet(this, targetPlanet);
            }
            
            // Destroy this ship
            DestroyShip(false);
        }
        
        // ═══════════════════════════════════════════
        // COLLISION DETECTION
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Check for collisions with enemy ships
        /// </summary>
        private void CheckCollisions()
        {
            // Get all active spaceships
            var allShips = GameManager.Instance?.ActiveSpaceships;
            if (allShips == null) return;
            
            foreach (var otherShip in allShips)
            {
                if (otherShip == null || otherShip == this) continue;
                if (!otherShip.IsActive) continue;
                
                // Same team - pass through
                if (otherShip.Owner == owner) continue;
                
                // Check distance
                float distance = Vector3.Distance(transform.position, otherShip.transform.position);
                if (distance <= collisionRadius + collisionRadius)
                {
                    // Collision! Both ships destroyed
                    HandleCollision(otherShip);
                    break;
                }
            }
        }
        
        /// <summary>
        /// Handle collision with another ship
        /// </summary>
        private void HandleCollision(Spaceship otherShip)
        {
            // Trigger event
            GameEvents.TriggerShipsCollided(this, otherShip);
            
            // Destroy both ships
            otherShip.DestroyShip(true);
            DestroyShip(true);
        }
        
        // ═══════════════════════════════════════════
        // DESTRUCTION
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Destroy this spaceship
        /// </summary>
        public void DestroyShip(bool playExplosion)
        {
            isActive = false;
            
            // Unregister from GameManager
            GameManager.Instance?.UnregisterSpaceship(this);
            
            if (playExplosion && explosionEffect != null)
            {
                // Spawn explosion effect and destroy
                ParticleSystem explosion = Instantiate(explosionEffect, transform.position, Quaternion.identity);
                explosion.Play();
                Destroy(explosion.gameObject, explosion.main.duration);
            }
            
            // Return to pool or destroy
            if (SpaceshipSpawner.Instance != null)
            {
                SpaceshipSpawner.Instance.ReturnToPool(this);
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        // ═══════════════════════════════════════════
        // ABILITIES
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Freeze this ship (from Freeze ability)
        /// </summary>
        public void Freeze()
        {
            if (IsEnemyOwned)
            {
                isFrozen = true;
                
                // Visual effect
                if (shipSprite != null)
                {
                    shipSprite.color = new Color(0.5f, 0.8f, 1f, 1f); // Ice blue
                }
            }
        }
        
        /// <summary>
        /// Unfreeze this ship
        /// </summary>
        public void Unfreeze()
        {
            isFrozen = false;
            UpdateVisuals();
        }
        
        // ═══════════════════════════════════════════
        // VISUALS
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Update visual appearance based on owner
        /// </summary>
        private void UpdateVisuals()
        {
            Color ownerColor = IsPlayerOwned ? playerColor : enemyColor;
            
            // Set sprite color
            if (shipSprite != null)
            {
                shipSprite.color = ownerColor;
            }
            
            // Set trail color
            if (trailRenderer != null)
            {
                trailRenderer.startColor = ownerColor;
                trailRenderer.endColor = new Color(ownerColor.r, ownerColor.g, ownerColor.b, 0f);
            }
        }
        
        /// <summary>
        /// Set custom ship skin
        /// </summary>
        public void SetSkin(Sprite skinSprite)
        {
            if (shipSprite != null && skinSprite != null)
            {
                shipSprite.sprite = skinSprite;
            }
        }
    }
}