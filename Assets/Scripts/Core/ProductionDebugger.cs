using UnityEngine;

namespace SpaceConquest
{
    /// <summary>
    /// Debug script to check why production isn't working
    /// </summary>
    public class ProductionDebugger : MonoBehaviour
    {
        private void Start()
        {
            InvokeRepeating(nameof(CheckProduction), 2f, 2f);
        }
        
        private void CheckProduction()
        {
            Planet[] planets = FindObjectsOfType<Planet>();
            
            Debug.Log("=== PRODUCTION CHECK ===");
            
            foreach (Planet planet in planets)
            {
                string planetDataInfo = planet.PlanetData != null 
                    ? $"Rate={planet.PlanetData.productionRate}" 
                    : "NO DATA";
                
                Debug.Log($"{planet.name}: Owner={planet.Owner}, Ships={planet.ShipCount}, " +
                         $"PlanetData={planetDataInfo}, IsSending={planet.IsSendingShips}");
            }
            
            // Check GameManager
            if (GameManager.Instance != null)
            {
                Debug.Log($"GameManager.IsPlaying = {GameManager.Instance.IsPlaying}");
            }
            else
            {
                Debug.LogError("GameManager.Instance is NULL!");
            }
        }
    }
}
