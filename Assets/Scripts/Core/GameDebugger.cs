using UnityEngine;
using System.Linq;

namespace SpaceConquest
{
    /// <summary>
    /// Debug script to diagnose game issues
    /// </summary>
    public class GameDebugger : MonoBehaviour
    {
        private void Start()
        {
            Invoke(nameof(RunDiagnostics), 1f);
        }
        
        private void RunDiagnostics()
        {
            Debug.Log("========== GAME DIAGNOSTICS ==========");
            
            // Check GameManager
            if (GameManager.Instance == null)
                Debug.LogError("❌ GameManager.Instance is NULL!");
            else
                Debug.Log($"✅ GameManager found. IsPlaying: {GameManager.Instance.IsPlaying}");
            
            // Check InputManager
            if (InputManager.Instance == null)
                Debug.LogError("❌ InputManager.Instance is NULL!");
            else
                Debug.Log("✅ InputManager found");
            
            // Check SpaceshipSpawner
            if (SpaceshipSpawner.Instance == null)
                Debug.LogError("❌ SpaceshipSpawner.Instance is NULL!");
            else
                Debug.Log("✅ SpaceshipSpawner found");
            
            // Check Planets
            Planet[] planets = FindObjectsOfType<Planet>();
            Debug.Log($"Found {planets.Length} planets:");
            
            foreach (Planet p in planets)
            {
                bool hasCollider = p.GetComponent<CircleCollider2D>() != null;
                Debug.Log($"  - {p.name}: Owner={p.Owner}, Ships={p.ShipCount}, Collider={hasCollider}");
            }
            
            // Check Camera
            Camera cam = Camera.main;
            if (cam == null)
                Debug.LogError("❌ Main Camera not found!");
            else
                Debug.Log($"✅ Camera found at {cam.transform.position}");
            
            Debug.Log("========== END DIAGNOSTICS ==========");
            Debug.Log("TRY: Click on a planet and watch Console for messages");
        }
        
        private void Update()
        {
            // Debug mouse clicks
            if (Input.GetMouseButtonDown(0))
            {
                Vector3 mousePos = Input.mousePosition;
                Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
                worldPos.z = 0;
                
                Debug.Log($"CLICK at screen:{mousePos} world:{worldPos}");
                
                // Check what's at this position
                Collider2D hit = Physics2D.OverlapCircle(worldPos, 2f);
                if (hit != null)
                {
                    Debug.Log($"  Hit: {hit.gameObject.name}");
                    Planet planet = hit.GetComponent<Planet>();
                    if (planet != null)
                        Debug.Log($"  Planet: {planet.name}, Owner: {planet.Owner}");
                }
                else
                {
                    Debug.Log("  No collider hit");
                    
                    // Check nearest planet
                    Planet[] planets = FindObjectsOfType<Planet>();
                    Planet nearest = planets.OrderBy(p => Vector3.Distance(p.transform.position, worldPos)).FirstOrDefault();
                    if (nearest != null)
                    {
                        float dist = Vector3.Distance(nearest.transform.position, worldPos);
                        Debug.Log($"  Nearest planet: {nearest.name} at distance {dist}");
                    }
                }
            }
        }
    }
}
