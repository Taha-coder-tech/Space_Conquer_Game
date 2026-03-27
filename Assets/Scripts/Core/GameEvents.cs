// Location: Assets/Scripts/Core/GameEvents.cs
using System;
using UnityEngine;

namespace SpaceConquest
{
    /// <summary>
    /// Central event system for game-wide communication
    /// Uses C# events for loose coupling between systems
    /// </summary>
    public static class GameEvents
    {
        // ═══════════════════════════════════════════
        // GAME STATE EVENTS
        // ═══════════════════════════════════════════
        
        /// <summary>Called when game state changes (Playing, Paused, Won, Lost)</summary>
        public static event Action<GameState> OnGameStateChanged;
        public static void TriggerGameStateChanged(GameState newState)
        {
            OnGameStateChanged?.Invoke(newState);
        }
        
        /// <summary>Called when level starts</summary>
        public static event Action<int> OnLevelStarted;
        public static void TriggerLevelStarted(int levelNumber)
        {
            OnLevelStarted?.Invoke(levelNumber);
        }
        
        /// <summary>Called when level is completed</summary>
        public static event Action<int, int> OnLevelCompleted; // level, stars
        public static void TriggerLevelCompleted(int levelNumber, int stars)
        {
            OnLevelCompleted?.Invoke(levelNumber, stars);
        }
        
        // ═══════════════════════════════════════════
        // PLANET EVENTS
        // ═══════════════════════════════════════════
        
        /// <summary>Called when a planet is captured</summary>
        public static event Action<Planet, OwnerType, OwnerType> OnPlanetCaptured; // planet, oldOwner, newOwner
        public static void TriggerPlanetCaptured(Planet planet, OwnerType oldOwner, OwnerType newOwner)
        {
            OnPlanetCaptured?.Invoke(planet, oldOwner, newOwner);
        }
        
        /// <summary>Called when planet's ship count changes</summary>
        public static event Action<Planet, int> OnPlanetShipsChanged;
        public static void TriggerPlanetShipsChanged(Planet planet, int newCount)
        {
            OnPlanetShipsChanged?.Invoke(planet, newCount);
        }
        
        // ═══════════════════════════════════════════
        // SHIP EVENTS
        // ═══════════════════════════════════════════
        
        /// <summary>Called when ships are launched from a planet</summary>
        public static event Action<Planet, Planet, int> OnShipsLaunched; // from, to, count
        public static void TriggerShipsLaunched(Planet from, Planet to, int count)
        {
            OnShipsLaunched?.Invoke(from, to, count);
        }
        
        /// <summary>Called when a ship is destroyed in combat</summary>
        public static event Action<Spaceship, Spaceship> OnShipsCollided; // ship1, ship2
        public static void TriggerShipsCollided(Spaceship ship1, Spaceship ship2)
        {
            OnShipsCollided?.Invoke(ship1, ship2);
        }
        
        /// <summary>Called when ship reaches destination</summary>
        public static event Action<Spaceship, Planet> OnShipReachedPlanet;
        public static void TriggerShipReachedPlanet(Spaceship ship, Planet planet)
        {
            OnShipReachedPlanet?.Invoke(ship, planet);
        }
        
        // ═══════════════════════════════════════════
        // SELECTION EVENTS
        // ═══════════════════════════════════════════
        
        /// <summary>Called when player selects/deselects planets</summary>
        public static event Action<Planet[]> OnPlanetsSelected;
        public static void TriggerPlanetsSelected(Planet[] planets)
        {
            OnPlanetsSelected?.Invoke(planets);
        }
        
        /// <summary>Called when attack command is given</summary>
        public static event Action<Planet[], Planet> OnAttackCommand; // from planets, target
        public static void TriggerAttackCommand(Planet[] fromPlanets, Planet target)
        {
            OnAttackCommand?.Invoke(fromPlanets, target);
        }
        
        /// <summary>Called when stop sending command is given</summary>
        public static event Action<Planet> OnStopSendingCommand;
        public static void TriggerStopSendingCommand(Planet planet)
        {
            OnStopSendingCommand?.Invoke(planet);
        }
        
        // ═══════════════════════════════════════════
        // ECONOMY EVENTS
        // ═══════════════════════════════════════════
        
        /// <summary>Called when coins change</summary>
        public static event Action<int, int> OnCoinsChanged; // oldAmount, newAmount
        public static void TriggerCoinsChanged(int oldAmount, int newAmount)
        {
            OnCoinsChanged?.Invoke(oldAmount, newAmount);
        }
        
        /// <summary>Called when diamonds change</summary>
        public static event Action<int, int> OnDiamondsChanged; // oldAmount, newAmount
        public static void TriggerDiamondsChanged(int oldAmount, int newAmount)
        {
            OnDiamondsChanged?.Invoke(oldAmount, newAmount);
        }
        
        // ═══════════════════════════════════════════
        // ABILITY EVENTS
        // ═══════════════════════════════════════════
        
        /// <summary>Called when ability is activated</summary>
        public static event Action<AbilityType> OnAbilityActivated;
        public static void TriggerAbilityActivated(AbilityType abilityType)
        {
            OnAbilityActivated?.Invoke(abilityType);
        }
        
        /// <summary>Called when ability ends</summary>
        public static event Action<AbilityType> OnAbilityEnded;
        public static void TriggerAbilityEnded(AbilityType abilityType)
        {
            OnAbilityEnded?.Invoke(abilityType);
        }
        
        // ═══════════════════════════════════════════
        // UI EVENTS
        // ═══════════════════════════════════════════
        
        /// <summary>Called to show popup message</summary>
        public static event Action<string> OnShowPopup;
        public static void TriggerShowPopup(string message)
        {
            OnShowPopup?.Invoke(message);
        }
        
        /// <summary>Called to show tutorial tip</summary>
        public static event Action<int> OnShowTutorial; // step number
        public static void TriggerShowTutorial(int step)
        {
            OnShowTutorial?.Invoke(step);
        }
    }
}