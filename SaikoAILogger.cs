using MelonLoader;
using UnityEngine;
using UnityEngine.AI;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using System.Collections.Generic;
using UnhollowerBaseLib;
using UnhollowerBaseLib.Runtime;
namespace SaikoUtilityMod
{   
    public class YandereAIIL2CppObject : MonoBehaviour
    {
        public string currentState(){
            return "TEST";
        }
    }
    public class SaikoAILogger
    {
        private float logTimer = 0f;
        private const float LOG_INTERVAL = 0.5f; // Log every 1 second
        private bool searchedForYandereAI = false;
        private Il2CppSystem.Type cachedYandereAIType = null;
        // Enable/disable logging
        public bool IsEnabled { get; set; }

        // Store AI state data for GUI display
        private System.Collections.Generic.List<AIStateData> cachedAIStateData = new System.Collections.Generic.List<AIStateData>();

        public SaikoAILogger(bool enabled = false)
        {
            IsEnabled = enabled;
        }

        /// <summary>
        /// Call this from OnUpdate() to handle periodic logging
        /// </summary>
        public void Update()
        {
            if (!IsEnabled)
                return;

            logTimer += Time.deltaTime;
            if (logTimer >= LOG_INTERVAL)
            {
                LogAIState();
                logTimer = 0f;
            }
        }

        /// <summary>
        /// Logs the current state of all Saiko AI characters
        /// </summary>
        private void LogAIState()
        {
            // Only log if Camera.main parent is "Kickback" (in-game camera)
            var mainCamera = Camera.main;
            if (mainCamera == null)
                return;
            
            var parent = mainCamera.transform.parent;
            if (parent == null || parent.name != "Kickback")
                return;

            MelonLogger.Msg("=== Saiko AI State Log ===");

            // Clear cached data
            cachedAIStateData.Clear();

            // Check for all Saiko variants
            CheckSaikoCharacter("bunny_saiko");
            CheckSaikoCharacter("sane saiko");
            CheckSaikoCharacter("nightmare");
            CheckSaikoCharacter("yandere 2");

            MelonLogger.Msg("========================\n");
        }

        /// <summary>
        /// Get AI state data for GUI display
        /// </summary>
        public System.Collections.Generic.List<AIStateData> GetAIStateData()
        {
            // Only return data if Camera.main parent is "Kickback" (in-game)
            var mainCamera = Camera.main;
            if (mainCamera == null)
                return new System.Collections.Generic.List<AIStateData>();
            
            var parent = mainCamera.transform.parent;
            if (parent == null || parent.name != "Kickback")
                return new System.Collections.Generic.List<AIStateData>();
            
            return cachedAIStateData;
        }

        /// <summary>
        /// Get the parent GameObject of Camera.main
        /// </summary>
        private GameObject GetCameraParent()
        {
            var mainCamera = Camera.main;
            if (mainCamera == null)
            {
                MelonLogger.Warning("[Camera Parent] Camera.main not found!");
                return null;
            }

            var parent = mainCamera.transform.parent;
            if (parent != null)
            {
                MelonLogger.Msg($"[Camera Parent] Camera.main parent: '{parent.name}'");
                MelonLogger.Msg($"[Camera Parent] Parent components: {string.Join(", ", GetComponentNames(parent.gameObject))}");
                return parent.gameObject;
            }
            else
            {
                MelonLogger.Msg("[Camera Parent] Camera.main has no parent (root object)");
                return mainCamera.gameObject;
            }
        }

        /// <summary>
        /// Get component names from a GameObject
        /// </summary>
        private string[] GetComponentNames(GameObject obj)
        {
            var components = obj.GetComponents<Component>();
            var names = new string[components.Length];
            for (int i = 0; i < components.Length; i++)
            {
                names[i] = components[i].GetType().Name;
            }
            return names;
        }

        /// <summary>
        /// Inspect a specific component's public fields and properties (for AI behavior discovery)
        /// Call this manually when you know the component name you want to inspect
        /// </summary>
        public void InspectComponent(string characterName, string componentTypeName)
        {
            if (!IsEnabled)
                return;

            var character = GameObject.Find(characterName);
            if (character == null)
            {
                MelonLogger.Warning($"Character '{characterName}' not found!");
                return;
            }

            var components = character.GetComponents<Component>();
            Component targetComponent = null;
            
            foreach (var comp in components)
            {
                if (comp.GetType().Name == componentTypeName)
                {
                    targetComponent = comp;
                    break;
                }
            }

            if (targetComponent == null)
            {
                MelonLogger.Warning($"Component '{componentTypeName}' not found on '{characterName}'!");
                return;
            }

            MelonLogger.Msg($"=== Inspecting {componentTypeName} on {characterName} ===");
            
            var type = targetComponent.GetType();
            
            // Log public fields
            var fields = type.GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (fields.Length > 0)
            {
                MelonLogger.Msg("  Public Fields:");
                foreach (var field in fields)
                {
                    try
                    {
                        var value = field.GetValue(targetComponent);
                        MelonLogger.Msg($"    - {field.Name} = {value}");
                    }
                    catch (System.Exception ex)
                    {
                        MelonLogger.Msg($"    - {field.Name} = (Error: {ex.Message})");
                    }
                }
            }

            // Log public properties
            var properties = type.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (properties.Length > 0)
            {
                MelonLogger.Msg("  Public Properties:");
                foreach (var prop in properties)
                {
                    if (prop.CanRead)
                    {
                        try
                        {
                            var value = prop.GetValue(targetComponent);
                            MelonLogger.Msg($"    - {prop.Name} = {value}");
                        }
                        catch (System.Exception ex)
                        {
                            MelonLogger.Msg($"    - {prop.Name} = (Error: {ex.Message})");
                        }
                    }
                }
            }

            MelonLogger.Msg("========================\n");
        }

        /// <summary>
        /// Checks and logs information about a specific Saiko character
        /// </summary>
        private void CheckSaikoCharacter(string characterName)
        {
            var character = GameObject.Find(characterName);
            if (character == null)
                return;

            MelonLogger.Msg($"[{characterName}]");
            
            // Log all components (helps discover AI behavior scripts)
            var componentNames = GetComponentNames(character);
            MelonLogger.Msg($"  Components: {string.Join(", ", componentNames)}");
            
            MelonLogger.Msg($"  Position: {character.transform.position}");
            MelonLogger.Msg($"  Rotation: {character.transform.rotation.eulerAngles}");
            MelonLogger.Msg($"  Active: {character.activeInHierarchy}");

            // Log Animator state
            var animator = character.GetComponent<Animator>();
            if (animator != null)
            {
                var stateInfo = animator.GetCurrentAnimatorStateInfo(0);
                MelonLogger.Msg($"  Animation: Hash={stateInfo.shortNameHash}, Speed={animator.speed}");
            }

            // Log Rigidbody (movement)
            var rigidbody = character.GetComponent<Rigidbody>();
            if (rigidbody != null)
            {
                MelonLogger.Msg($"  Velocity: {rigidbody.velocity.magnitude:F2} units/sec");
                MelonLogger.Msg($"  Direction: {rigidbody.velocity.normalized}");
            }

            // Log NavMeshAgent (pathfinding)
            var navAgent = character.GetComponent<NavMeshAgent>();
            if (navAgent != null)
            {
                try
                {
                    MelonLogger.Msg($"  NavMesh Agent:");
                    MelonLogger.Msg($"    - Has Path: {navAgent.hasPath}");
                    MelonLogger.Msg($"    - Path Pending: {navAgent.pathPending}");
                    MelonLogger.Msg($"    - Is Stopped: {navAgent.isStopped}");
                    MelonLogger.Msg($"    - Remaining Distance: {navAgent.remainingDistance:F2} units");
                    if (navAgent.hasPath)
                    {
                        MelonLogger.Msg($"    - Path Status: {navAgent.pathStatus}");
                        MelonLogger.Msg($"    - Destination: {navAgent.destination}");
                    }
                }
                catch (System.Exception ex)
                {
                    MelonLogger.Msg($"  NavMesh Agent: Error reading ({ex.Message})");
                }
            }

            // Log distance to player
            var player = Camera.main;
            if (player != null)
            {
                // Calculate distance excluding Y axis (horizontal distance only)
                Vector3 characterPos = character.transform.position;
                Vector3 playerPos = player.transform.position;
                
                MelonLogger.Msg($"  Player Position: {playerPos} (Y: {playerPos.y:F2})");
                
                Vector3 horizontalCharacterPos = new Vector3(characterPos.x, 0, characterPos.z);
                Vector3 horizontalPlayerPos = new Vector3(playerPos.x, 0, playerPos.z);
                
                float horizontalDistance = Vector3.Distance(horizontalCharacterPos, horizontalPlayerPos);
                float verticalDifference = characterPos.y - playerPos.y;
                float verticalDistance = Mathf.Abs(verticalDifference);
                float totalDistance = Vector3.Distance(characterPos, playerPos);
                
                // Determine relative vertical position based on actual Y levels
                // Game has 3 levels with player camera offset:
                //   Level 1: AI Y ~0.1, Player Y ~1.3-2.1 (0.8 crouch offset: 1.3 crouched, 2.1 standing)
                //   Level 2: AI Y ~4.1, Player Y ~5.3-6.14 (0.8 crouch offset + locker: 5.3 crouched, 6.14 in locker)
                //   Level 3: AI Y ~8.0, Player Y ~9.3-10.1 (0.8 crouch offset: 9.3 crouched, 10.1 standing)
                // Player camera is ~1.2-2.04 units above AI ground position on same floor
                string relativePosition;
                
                // Determine which level the player is on based on their Y position
                int playerLevel;
                if (playerPos.y >= 0f && playerPos.y < 3.5f)
                    playerLevel = 1; // Level 1
                else if (playerPos.y >= 3.5f && playerPos.y < 7.5f)
                    playerLevel = 2; // Level 2
                else
                    playerLevel = 3; // Level 3
                
                // Determine which level the AI is on
                int aiLevel;
                if (characterPos.y >= 0f && characterPos.y < 2.5f)
                    aiLevel = 1;
                else if (characterPos.y >= 2.5f && characterPos.y < 6.5f)
                    aiLevel = 2;
                else
                    aiLevel = 3;
                
                // Compare levels
                if (playerLevel == aiLevel)
                {
                    relativePosition = "SAME LEVEL";
                }
                else if (aiLevel > playerLevel)
                {
                    relativePosition = "ABOVE player";
                }
                else
                {
                    relativePosition = "BELOW player";
                }
                
                MelonLogger.Msg($"  Distance to Player (Horizontal): {horizontalDistance:F2} units");
                MelonLogger.Msg($"  Distance to Player (Vertical): {verticalDistance:F2} units ({relativePosition})");
                MelonLogger.Msg($"  Distance to Player (Total): {totalDistance:F2} units");
                
                // Detect and log AI state
                string aiState = DetectAIState(character, rigidbody, navAgent, animator, horizontalDistance, characterPos, playerPos);
                MelonLogger.Msg($"  AI State: {aiState}");

                // Cache data for GUI display
                cachedAIStateData.Add(new AIStateData
                {
                    CharacterName = characterName,
                    HorizontalDistance = horizontalDistance,
                    RelativePosition = relativePosition,
                    AIState = aiState
                });
            }

            MelonLogger.Msg("---");
        }

        /// <summary>
        /// Safely get remaining path distance by calculating from corners
        /// </summary>
        private float GetPathRemainingSafe(NavMeshAgent agent)
        {
            if (agent == null || !agent.hasPath || agent.pathPending)
                return float.NaN;

            try
            {
                var path = agent.path;
                if (path == null || path.corners == null || path.corners.Length < 2)
                    return 0f;

                float sum = 0f;
                for (int i = 0; i < path.corners.Length - 1; i++)
                    sum += Vector3.Distance(path.corners[i], path.corners[i + 1]);

                // Clean invalid values
                if (float.IsNaN(sum) || float.IsInfinity(sum) || sum < 0f)
                    return float.NaN;

                return sum;
            }
            catch
            {
                return float.NaN;
            }
        }

        /// <summary>
        /// Detects the current AI state using YandereAI.currentState and NavMeshAgent for movement context
        /// </summary>
        private string DetectAIState(GameObject character, Rigidbody rigidbody, NavMeshAgent navAgent, Animator animator, float horizontalDistance, Vector3 characterPos, Vector3 playerPos)
        {
            // try
            // {
                // First, try to get the actual AI state from YandereAI component
                string actualAIState = GetYandereAIState(character);
                MelonLogger.Msg($"Actual AI State: {actualAIState}");
                if (!string.IsNullOrEmpty(actualAIState))
                {
                    // Add NavMeshAgent context for movement information
                    string movementContext = GetMovementContext(navAgent, horizontalDistance, characterPos, playerPos);
                    if (!string.IsNullOrEmpty(movementContext))
                    {
                        return $"{actualAIState} ({movementContext})";
                    }
                    return actualAIState;
                }

                // Fallback to NavMeshAgent-based detection if YandereAI not found
                return GetNavMeshBasedState(rigidbody, navAgent, horizontalDistance, characterPos, playerPos);
            // }
            // catch (System.Exception ex)
            // {
                // MelonLogger.Error($"ERROR: {ex}");
                // return "Error detecting AI state";
            // }

        }

        /// <summary>
        /// Gets the actual AI state by finding component with currentState method/property
        /// </summary>
        private string GetYandereAIState(GameObject character)
        {
            // var keyword = character.name.ToLower();
            var keyword = "yandereai";
            var result =   null as Il2CppSystem.Type;
            var assemblies = Il2CppSystem.AppDomain.CurrentDomain.GetAssemblies();
            if (assemblies == null){
                MelonLogger.Msg("Assembly-CSharp not found");
                return null;
            }
            searchedForYandereAI = true;
            // if (!searchedForYandereAI){
            //     foreach (var asm in assemblies){
            //         if (asm == null || !asm.FullName.Contains("Assembly-CSharp"))
            //             continue;

            //         // Get the types from that single assembly
            //         var types = asm.GetTypes();
            //         foreach (var t in types)
            //         {
            //             if (t == null) continue;
            //             string fullName = $"{t.Name}".ToLowerInvariant();
            //             MelonLogger.Msg($"Checking {fullName}");
            //             if (fullName.Contains(keyword))
            //             {
            //                 cachedYandereAIType = t;
            //                 searchedForYandereAI = true;
            //                 MelonLogger.Msg($"Match → {t.FullName}");
            //             }
            //         }
            //     }
            // }
            
            // Get the component instance from the character GameObject
            var component = UnityEngine.Object.FindObjectFromInstanceID(257928);
            // cachedYandereAIType = component;
            if (component == null){
                MelonLogger.Warning($"Component {component.name} not found on {character.name}");
                return null;
            }

            var type = component.GetIl2CppType();
            MelonLogger.Msg($"Component {component.name} found on {character.name}, type: {type.FullName}");
            // var il2cppObj = null as Il2CppSystem.Object;
            // int success = 0;
            // var il2cppObj = component.Cast<type>(out success);
            var il2cppObj = component.TryCast<YandereAI>();
            // MelonLogger.Msg($"Success: {success}");
            
            var property = type.GetProperties(Il2CppSystem.Reflection.BindingFlags.Public | Il2CppSystem.Reflection.BindingFlags.Instance);
            foreach (var p in property){
                MelonLogger.Msg($"Property: {p.Name}");
            }
            // MelonLogger.Msg($"Property: {property.Name}");
            // if (property == null){
            //     MelonLogger.Warning($"Property {property.Name} not found on {component.name}");
            //     return null;
            // }
            // var value = property.GetValue(component, null);
            // if (value == null){
            //     MelonLogger.Warning($"Property {property.Name} not found on {component.name}");
            //     return null;
            // }
            // MelonLogger.Msg($"Current State: {value.ToString()}");
            // return v;
            return "TEST";
        }

        /// <summary>
        /// Gets movement context from NavMeshAgent for additional information
        /// </summary>
        private string GetMovementContext(NavMeshAgent navAgent, float horizontalDistance, Vector3 characterPos, Vector3 playerPos)
        {
            if (navAgent == null)
                return null;

            try
            {
                bool hasPath = navAgent.hasPath;
                bool isStopped = navAgent.isStopped;
                bool pathPending = navAgent.pathPending;
                
                // Calculate path distance from corners
                float remainingDistance = GetPathRemainingSafe(navAgent);
                bool hasValidDistance = !float.IsNaN(remainingDistance) && !float.IsInfinity(remainingDistance);
                
                // Check if destination is near player position (including Y-axis)
                bool isPathingToPlayer = false;
                if (hasPath)
                {
                    try
                    {
                        Vector3 destination = navAgent.destination;
                        if (destination != Vector3.zero)
                        {
                            float distanceToPlayer = Vector3.Distance(destination, playerPos);
                            isPathingToPlayer = distanceToPlayer < 3f;
                        }
                    }
                    catch
                    {
                        // Ignore destination access errors
                    }
                }

                // Provide movement context
                if (pathPending)
                    return "Calculating Path";
                else if (hasPath && isStopped && isPathingToPlayer)
                    return hasValidDistance ? $"Stopped near player ({remainingDistance:F1}u)" : "Stopped near player";
                else if (hasPath && isStopped)
                    return hasValidDistance ? $"Stopped ({remainingDistance:F1}u remaining)" : "Stopped";
                else if (hasPath && !isStopped && isPathingToPlayer)
                    return hasValidDistance ? $"Moving to player ({remainingDistance:F1}u)" : "Moving to player";
                else if (hasPath && !isStopped)
                    return hasValidDistance ? $"Moving ({remainingDistance:F1}u)" : "Moving";
                else if (!hasPath)
                    return "No path";

                return null;
            }
            catch
            {
                return null;
            }
        }

        private string GetNavMeshBasedState(Rigidbody rigidbody, NavMeshAgent navAgent, float horizontalDistance, Vector3 characterPos, Vector3 playerPos)
        {
            // If no NavMeshAgent, fall back to basic velocity detection
            if (navAgent == null)
            {
                float velocityMagnitude = rigidbody != null ? rigidbody.velocity.magnitude : 0f;
                if (velocityMagnitude < 0.1f)
                    return "IDLING (No NavAgent)";
                else
                    return $"MOVING (No NavAgent, {velocityMagnitude:F2} units/sec)";
            }

            // NavMeshAgent-based state detection
            bool hasPath = navAgent.hasPath;
            bool isStopped = navAgent.isStopped;
            bool pathPending = navAgent.pathPending;
            
            // Calculate path distance from corners instead of using remainingDistance
            float remainingDistance = GetPathRemainingSafe(navAgent);
            bool hasValidDistance = !float.IsNaN(remainingDistance) && !float.IsInfinity(remainingDistance);
            
            // Check if destination is near player position (including Y-axis)
            bool isPathingToPlayer = false;
            if (hasPath)
            {
                try
                {
                    Vector3 destination = navAgent.destination;
                    if (destination != Vector3.zero)
                    {
                        // Check full 3D distance including Y-axis (vertical)
                        float distanceToPlayer = Vector3.Distance(destination, playerPos);
                        
                        // If destination is within 3 units of player (3D space), AI is likely pathing to player
                        isPathingToPlayer = distanceToPlayer < 3f;
                    }
                }
                catch
                {
                    // Ignore destination access errors
                }
            }
            
            // State detection based on pathfinding behavior
            // IDLING: No path and not stopped (just standing around)
            if (!hasPath && !isStopped)
            {
                return "IDLING";
            }
            // CALCULATING PATH: Pathfinding in progress
            else if (pathPending)
            {
                return "CALCULATING PATH...";
            }
            // STALKING: Pathing to player but stopped (watching/listening)
            else if (hasPath && isStopped && isPathingToPlayer)
            {
                if (hasValidDistance)
                    return $"STALKING PLAYER (Stopped, {remainingDistance:F1}u remaining)";
                else
                    return "STALKING PLAYER (Stopped)";
            }
            // INVESTIGATING: Has a path but stopped to investigate (not player)
            else if (hasPath && isStopped)
            {
                if (hasValidDistance)
                    return $"INVESTIGATING (Stopped, {remainingDistance:F1}u remaining)";
                else
                    return "INVESTIGATING (Stopped)";
            }
            // CHASING: Actively moving toward player (close range)
            else if (hasPath && !isStopped && isPathingToPlayer && horizontalDistance < 15f)
            {
                if (hasValidDistance)
                    return $"CHASING PLAYER (Path: {remainingDistance:F1}u)";
                else
                    return "CHASING PLAYER";
            }
            // AWARE: Actively moving toward player (far range)
            else if (hasPath && !isStopped && isPathingToPlayer && horizontalDistance >= 15f)
            {
                if (hasValidDistance)
                    return $"AWARE - Pathing to Player ({remainingDistance:F1}u)";
                else
                    return "AWARE - Pathing to Player";
            }
            // PATROLLING: Moving to waypoint (not player)
            else if (hasPath && !isStopped && !isPathingToPlayer && hasValidDistance && remainingDistance > 5f)
            {
                return $"PATROLLING (Waypoint: {remainingDistance:F1}u)";
            }
            // REACHED DESTINATION: Very close to destination
            else if (hasPath && hasValidDistance && remainingDistance < 0.5f)
            {
                return "REACHED DESTINATION";
            }
            // MOVING: Generic movement state
            else if (hasPath && !isStopped)
            {
                if (hasValidDistance)
                    return $"MOVING ({remainingDistance:F1}u)";
                else
                    return "MOVING";
            }
            
            return "UNKNOWN STATE";
        }

        /// <summary>
        /// Get a detailed snapshot of a specific character (can be called manually)
        /// </summary>
        public void LogDetailedSnapshot(string characterName)
        {
            if (!IsEnabled)
                return;

            var character = GameObject.Find(characterName);
            if (character == null)
            {
                MelonLogger.Warning($"Character '{characterName}' not found!");
                return;
            }

            MelonLogger.Msg($"=== Detailed Snapshot: {characterName} ===");
            MelonLogger.Msg($"Full Path: {GetFullPath(character.transform)}");
            MelonLogger.Msg($"Layer: {character.layer}");
            MelonLogger.Msg($"Tag: {character.tag}");
            
            // Log all children
            MelonLogger.Msg($"Children ({character.transform.childCount}):");
            for (int i = 0; i < character.transform.childCount; i++)
            {
                var child = character.transform.GetChild(i);
                MelonLogger.Msg($"  - {child.name}");
            }

            MelonLogger.Msg("========================\n");
        }

        /// <summary>
        /// Helper method to get full hierarchy path
        /// </summary>
        private string GetFullPath(Transform transform)
        {
            string path = transform.name;
            while (transform.parent != null)
            {
                transform = transform.parent;
                path = transform.name + "/" + path;
            }
            return path;
        }

    }

    // Data structure for AI state information
    public class AIStateData
    {
        public string CharacterName { get; set; }
        public float HorizontalDistance { get; set; }
        public string RelativePosition { get; set; }
        public string AIState { get; set; }
    }
}

