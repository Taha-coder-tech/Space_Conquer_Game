using UnityEngine;
using TMPro;

namespace SpaceConquest
{
    /// <summary>
    /// Updates planet visuals (ship count text and colors) in real-time
    /// </summary>
    public class PlanetVisualUpdater : MonoBehaviour
    {
        [Header("═══ COLORS ═══")]
        [SerializeField] private Color playerColor = new Color(0.3f, 0.5f, 1f);      // Blue
        [SerializeField] private Color enemy1Color = new Color(1f, 0.3f, 0.3f);      // Red
        [SerializeField] private Color enemy2Color = new Color(1f, 0.5f, 0f);        // Orange
        [SerializeField] private Color enemy3Color = new Color(0.6f, 0.2f, 0.8f);    // Purple
        [SerializeField] private Color enemy4Color = new Color(0.2f, 0.8f, 0.2f);    // Green
        [SerializeField] private Color neutralColor = new Color(0.7f, 0.7f, 0.7f);   // Gray
        
        [Header("═══ SETTINGS ═══")]
        [SerializeField] private float updateInterval = 0.1f;
        
        private float updateTimer = 0f;
        
        private void Update()
        {
            updateTimer += Time.deltaTime;
            
            if (updateTimer >= updateInterval)
            {
                updateTimer = 0f;
                UpdateAllPlanets();
            }
        }
        
        private void UpdateAllPlanets()
        {
            Planet[] allPlanets = FindObjectsOfType<Planet>();
            
            foreach (Planet planet in allPlanets)
            {
                UpdatePlanetVisuals(planet);
            }
        }
        
        private void UpdatePlanetVisuals(Planet planet)
        {
            if (planet == null) return;
            
            // Update ship count text
            UpdateShipCountText(planet);
            
            // Update planet color based on owner
            UpdatePlanetColor(planet);
        }
        
        private void UpdateShipCountText(Planet planet)
        {
            // Find TextMeshPro component in children
            TextMeshPro[] texts = planet.GetComponentsInChildren<TextMeshPro>();
            
            foreach (TextMeshPro text in texts)
            {
                if (text.name.Contains("ShipCount") || text.name.Contains("Display"))
                {
                    text.text = planet.ShipCount.ToString();
                    
                    // Color text based on owner
                    text.color = GetColorForOwner(planet.Owner);
                }
            }
        }
        
        private void UpdatePlanetColor(Planet planet)
        {
            Color targetColor = GetColorForOwner(planet.Owner);
            
            // Update all sprite renderers except ship count display
            SpriteRenderer[] renderers = planet.GetComponentsInChildren<SpriteRenderer>();
            
            foreach (SpriteRenderer renderer in renderers)
            {
                if (!renderer.name.Contains("Display") && !renderer.name.Contains("ShipCount"))
                {
                    renderer.color = targetColor;
                }
            }
        }
        
        private Color GetColorForOwner(OwnerType owner)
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
    }
}
