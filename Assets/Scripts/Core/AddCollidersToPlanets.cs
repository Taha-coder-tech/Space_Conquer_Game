using UnityEngine;

namespace SpaceConquest
{
    /// <summary>
    /// Adds CircleCollider2D to all planets so they can be clicked
    /// Run this once to fix interaction issues
    /// </summary>
    public class AddCollidersToPlanets : MonoBehaviour
    {
        [Header("═══ SETTINGS ═══")]
        [SerializeField] private float colliderRadius = 1f;
        [SerializeField] private bool autoAddOnStart = true;
        
        private void Start()
        {
            if (autoAddOnStart)
            {
                Invoke(nameof(AddCollidersToAllPlanets), 0.5f);
            }
        }
        
        [ContextMenu("Add Colliders to All Planets")]
        public void AddCollidersToAllPlanets()
        {
            Planet[] allPlanets = FindObjectsOfType<Planet>();
            
            if (allPlanets.Length == 0)
            {
                Debug.LogWarning("[AddColliders] No planets found!");
                return;
            }
            
            Debug.Log($"[AddColliders] Adding colliders to {allPlanets.Length} planets...");
            
            foreach (Planet planet in allPlanets)
            {
                // Check if already has collider
                CircleCollider2D existingCollider = planet.GetComponent<CircleCollider2D>();
                
                if (existingCollider == null)
                {
                    // Add new collider
                    CircleCollider2D collider = planet.gameObject.AddComponent<CircleCollider2D>();
                    collider.radius = colliderRadius;
                    collider.isTrigger = false;
                    
                    Debug.Log($"[AddColliders] Added collider to {planet.name}");
                }
                else
                {
                    Debug.Log($"[AddColliders] {planet.name} already has collider");
                }
            }
            
            Debug.Log("[AddColliders] ✅ All planets now have colliders! You can now click and drag!");
        }
    }
}
