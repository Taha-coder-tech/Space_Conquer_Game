// Location: Assets/Scripts/Gameplay/SpaceshipSpawner.cs
using UnityEngine;
using System.Collections.Generic;

namespace SpaceConquest
{
    /// <summary>
    /// Handles spaceship spawning with object pooling for performance
    /// Object pooling reuses destroyed ships instead of creating new ones
    /// </summary>
    public class SpaceshipSpawner : MonoBehaviour
    {
        // ═══════════════════════════════════════════
        // SINGLETON
        // ═══════════════════════════════════════════
        
        public static SpaceshipSpawner Instance { get; private set; }
        
        // ═══════════════════════════════════════════
        // SERIALIZED FIELDS
        // ═══════════════════════════════════════════
        
        [Header("═══ PREFABS ═══")]
        [SerializeField] private Spaceship spaceshipPrefab;
        
        [Header("═══ SHIP SKINS ═══")]
        [SerializeField] private Sprite defaultPlayerShipSprite;
        [SerializeField] private Sprite defaultEnemyShipSprite;
        [SerializeField] private List<ShipSkinData> availableSkins;
        
        [Header("═══ POOL SETTINGS ═══")]
        [Tooltip("Initial number of ships to create in pool")]
        [SerializeField] private int initialPoolSize = 100;
        
        [Tooltip("Maximum ships allowed in pool")]
        [SerializeField] private int maxPoolSize = 500;
        
        [Header("═══ SPAWN SETTINGS ═══")]
        [Tooltip("Offset from planet center when spawning")]
        [SerializeField] private float spawnOffset = 0.8f;
        
        [Header("═══ DEBUG ═══")]
        [SerializeField] private bool showDebugInfo = false;
        
        // ═══════════════════════════════════════════
        // PRIVATE FIELDS
        // ═══════════════════════════════════════════
        
        private Queue<Spaceship> shipPool = new Queue<Spaceship>();
        private Transform poolContainer;
        private int totalShipsCreated = 0;
        
        // Currently equipped skin
        private ShipSkinData equippedSkin = null;
        
        // ═══════════════════════════════════════════
        // PROPERTIES
        // ═══════════════════════════════════════════
        
        public int PooledShipsCount => shipPool.Count;
        public int TotalShipsCreated => totalShipsCreated;
        public ShipSkinData EquippedSkin => equippedSkin;
        
        // ═══════════════════════════════════════════
        // UNITY LIFECYCLE
        // ═══════════════════════════════════════════
        
        private void Awake()
        {
            // Singleton setup
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
            
            // Create pool container
            CreatePoolContainer();
            
            // Initialize pool
            InitializePool();
            
            // Load equipped skin
            LoadEquippedSkin();
        }
        
        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
        
        // ═══════════════════════════════════════════
        // POOL INITIALIZATION
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Create container object to hold pooled ships
        /// </summary>
        private void CreatePoolContainer()
        {
            GameObject container = new GameObject("ShipPool");
            container.transform.SetParent(transform);
            poolContainer = container.transform;
        }
        
        /// <summary>
        /// Pre-create ships for the pool
        /// </summary>
        private void InitializePool()
        {
            for (int i = 0; i < initialPoolSize; i++)
            {
                Spaceship ship = CreateNewShip();
                ship.gameObject.SetActive(false);
                shipPool.Enqueue(ship);
            }
            
            if (showDebugInfo)
                Debug.Log($"[SpaceshipSpawner] Pool initialized with {initialPoolSize} ships");
        }
        
        /// <summary>
        /// Create a new spaceship instance
        /// </summary>
        private Spaceship CreateNewShip()
        {
            if (spaceshipPrefab == null)
            {
                Debug.LogError("[SpaceshipSpawner] Spaceship prefab is not assigned!");
                return null;
            }
            
            Spaceship newShip = Instantiate(spaceshipPrefab, poolContainer);
            newShip.name = $"Spaceship_{totalShipsCreated}";
            totalShipsCreated++;
            
            return newShip;
        }
        
        // ═══════════════════════════════════════════
        // SPAWNING
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Spawn a spaceship from source planet to target planet
        /// </summary>
        public Spaceship SpawnShip(Planet source, Planet target)
        {
            if (source == null || target == null) return null;
            
            // Get ship from pool
            Spaceship ship = GetFromPool();
            if (ship == null) return null;
            
            // Calculate spawn position (offset from planet center towards target)
            Vector3 direction = (target.transform.position - source.transform.position).normalized;
            Vector3 spawnPosition = source.transform.position + direction * spawnOffset;
            
            // Position and activate ship
            ship.transform.position = spawnPosition;
            ship.transform.SetParent(null); // Remove from pool container
            ship.gameObject.SetActive(true);
            
            // Apply skin
            ApplySkinToShip(ship, source.Owner);
            
            if (showDebugInfo)
                Debug.Log($"[SpaceshipSpawner] Spawned ship from {source.name} to {target.name}");
            
            return ship;
        }
        
        /// <summary>
        /// Get a ship from the pool, or create new if empty
        /// </summary>
        private Spaceship GetFromPool()
        {
            if (shipPool.Count > 0)
            {
                return shipPool.Dequeue();
            }
            
            // Pool is empty, create new ship if under max
            if (totalShipsCreated < maxPoolSize)
            {
                return CreateNewShip();
            }
            
            Debug.LogWarning("[SpaceshipSpawner] Max pool size reached!");
            return null;
        }
        
        /// <summary>
        /// Return a ship to the pool for reuse
        /// </summary>
        public void ReturnToPool(Spaceship ship)
        {
            if (ship == null) return;
            
            // Reset ship state
            ship.gameObject.SetActive(false);
            ship.transform.SetParent(poolContainer);
            ship.transform.localPosition = Vector3.zero;
            
            // Add back to pool
            shipPool.Enqueue(ship);
            
            if (showDebugInfo)
                Debug.Log($"[SpaceshipSpawner] Ship returned to pool. Pool size: {shipPool.Count}");
        }
        
        /// <summary>
        /// Clear the entire pool (for level cleanup)
        /// </summary>
        public void ClearPool()
        {
            while (shipPool.Count > 0)
            {
                Spaceship ship = shipPool.Dequeue();
                if (ship != null)
                {
                    Destroy(ship.gameObject);
                }
            }
            
            totalShipsCreated = 0;
            
            // Reinitialize pool
            InitializePool();
        }
        
        // ═══════════════════════════════════════════
        // SKIN SYSTEM
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Apply the appropriate skin to a ship
        /// </summary>
        private void ApplySkinToShip(Spaceship ship, OwnerType owner)
        {
            Sprite skinToUse;
            
            if (owner == OwnerType.Player && equippedSkin != null)
            {
                skinToUse = equippedSkin.shipSprite;
            }
            else if (owner == OwnerType.Player)
            {
                skinToUse = defaultPlayerShipSprite;
            }
            else
            {
                skinToUse = defaultEnemyShipSprite;
            }
            
            if (skinToUse != null)
            {
                ship.SetSkin(skinToUse);
            }
        }
        
        /// <summary>
        /// Equip a new ship skin
        /// </summary>
        public void EquipSkin(ShipSkinData skin)
        {
            equippedSkin = skin;
            SaveEquippedSkin();
            
            if (showDebugInfo)
                Debug.Log($"[SpaceshipSpawner] Equipped skin: {skin?.skinName ?? "Default"}");
        }
        
        /// <summary>
        /// Load equipped skin from save
        /// </summary>
        private void LoadEquippedSkin()
        {
            string equippedSkinID = PlayerPrefs.GetString("EquippedShipSkin", "");
            
            if (!string.IsNullOrEmpty(equippedSkinID))
            {
                equippedSkin = availableSkins.Find(s => s.skinID == equippedSkinID);
            }
        }
        
        /// <summary>
        /// Save equipped skin to PlayerPrefs
        /// </summary>
        private void SaveEquippedSkin()
        {
            string skinID = equippedSkin?.skinID ?? "";
            PlayerPrefs.SetString("EquippedShipSkin", skinID);
            PlayerPrefs.Save();
        }
        
        /// <summary>
        /// Get all available skins
        /// </summary>
        public List<ShipSkinData> GetAllSkins()
        {
            return availableSkins;
        }
        
        /// <summary>
        /// Check if a skin is unlocked
        /// </summary>
        public bool IsSkinUnlocked(ShipSkinData skin)
        {
            if (skin == null) return false;
            if (skin.unlockedByDefault) return true;
            
            return PlayerPrefs.GetInt($"Skin_{skin.skinID}_Unlocked", 0) == 1;
        }
        
        /// <summary>
        /// Unlock a skin
        /// </summary>
        public void UnlockSkin(ShipSkinData skin)
        {
            if (skin == null) return;
            
            PlayerPrefs.SetInt($"Skin_{skin.skinID}_Unlocked", 1);
            PlayerPrefs.Save();
            
            if (showDebugInfo)
                Debug.Log($"[SpaceshipSpawner] Unlocked skin: {skin.skinName}");
        }
    }
}