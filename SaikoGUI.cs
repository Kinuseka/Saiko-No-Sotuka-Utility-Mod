using MelonLoader;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SaikoUtilityMod
{
    /// <summary>
    /// Centralized GUI module that handles all UI rendering and input
    /// </summary>
    public class SaikoGUI
    {
        private SaikoCamera cameraModule;
        private SaikoAILogger loggerModule;

        // GUI Display
        public bool ShowGUIDisplay { get; set; } = true;
        private GUIStyle guiStyle;

        // AI State color coding system - organized by danger level
        private static readonly System.Collections.Generic.Dictionary<string, Color> stateColors = new System.Collections.Generic.Dictionary<string, Color>()
        {
            // RED - Active Danger (Immediate Threat)
            ["Attacking"] = Color.red,
            ["Kill"] = Color.red,
            ["KillFromFront"] = Color.red,
            ["KillFromBehind"] = Color.red,
            ["Chasing"] = Color.red,
            ["RoomChase"] = Color.red,
            ["AroundLocker"] = Color.red,
            ["Harrass"] = Color.red,
            ["PushPlayerDown"] = Color.red,
            ["SlamTheDoor"] = Color.red,
            ["BreakGlass"] = Color.red,
            ["ChokePlayer"] = Color.red,
            ["DragPlayerToRoom"] = Color.red,
            ["StranglePlayer"] = Color.red,
            ["DropKick"] = Color.red,
            ["BadEnding"] = Color.red,
            ["BadEndingYangire"] = Color.red,
            ["BadEndingYandere"] = Color.red,
            ["StealKeyFromHand"] = Color.red,
            ["StandingChoking"] = Color.red,
            ["KickOnTheGuts"] = Color.red,
            ["SetSpringTrap"] = Color.red,
            ["SetTrapHallway"] = Color.red,
            ["HallwayAmbush"] = Color.red,

            // ORANGE - High Danger (Hunting/Stalking)
            ["Stalking"] = new Color(1f, 0.5f, 0f),
            ["FoundYou"] = new Color(1f, 0.5f, 0f),
            ["LockerCheckUp"] = new Color(1f, 0.5f, 0f),
            ["ScarePlayer"] = new Color(1f, 0.5f, 0f),
            ["LookInsideLocker"] = new Color(1f, 0.5f, 0f),
            ["Ambushing"] = new Color(1f, 0.5f, 0f),
            ["HideInsideLocker"] = new Color(1f, 0.5f, 0f),
            ["LookAtCamera"] = new Color(1f, 0.5f, 0f),
            ["HideBehindDesk"] = new Color(1f, 0.5f, 0f),
            ["CaptureMC"] = new Color(1f, 0.5f, 0f),
            ["AtemptAtKidnap"] = new Color(1f, 0.5f, 0f),
            ["BreakTheDoor"] = new Color(1f, 0.5f, 0f),
            ["HoldTheDoor"] = new Color(1f, 0.5f, 0f),
            ["SearchInsideTheRom"] = new Color(1f, 0.5f, 0f),
            ["LookForPlayerInRoom"] = new Color(1f, 0.5f, 0f),
            ["JamDoorFromInside"] = new Color(1f, 0.5f, 0f),
            ["TeasePlayerWithKey"] = new Color(1f, 0.5f, 0f),
            ["TeaseHidePosition"] = new Color(1f, 0.5f, 0f),
            ["WaitForPlayerToComeInside"] = new Color(1f, 0.5f, 0f),
            ["ChasePlayer"] = new Color(1f, 0.5f, 0f),
            ["HangTheKey"] = new Color(1f, 0.5f, 0f),
            ["PlayerStillInOffice"] = new Color(1f, 0.5f, 0f),
            ["GoToOfficeToWait"] = new Color(1f, 0.5f, 0f),
            ["WaitForPlayerToCloseCloseToExit"] = new Color(1f, 0.5f, 0f),
            ["FoundBodyInLocker"] = new Color(1f, 0.5f, 0f),

            // YELLOW - Medium Danger (Searching/Investigating)
            ["Searching"] = Color.yellow,
            ["Investigating"] = Color.yellow,
            ["FindingSpot"] = Color.yellow,
            ["Moving"] = Color.yellow,
            ["LookAround"] = Color.yellow,
            ["LookThroughWindows"] = Color.yellow,
            ["LookingAroundCrazy"] = Color.yellow,
            ["WaitInsideRoom"] = Color.yellow,
            ["WaitOutSide"] = Color.yellow,
            ["WaitingForPlayer"] = Color.yellow,
            ["GoToAndTalk"] = Color.yellow,
            ["WaitingIdle"] = Color.yellow,
            ["WaitingForPlayerToWakeUp"] = Color.yellow,
            ["StandingNearOfficeDoor"] = Color.yellow,
            ["Waiting"] = Color.yellow,
            ["PATROLLING"] = Color.yellow,

            // PURPLE - Cutscenes/Special Events
            ["Dialogue"] = new Color(0.6f, 0f, 1f),
            ["Intro"] = new Color(0.6f, 0f, 1f),
            ["SwitchSaikoState"] = new Color(0.6f, 0f, 1f),
            ["GiveSenpaiGift"] = new Color(0.6f, 0f, 1f),
            ["KidnapSenpai"] = new Color(0.6f, 0f, 1f),
            ["GoodEnding"] = new Color(0.6f, 0f, 1f),
            ["AskToOpenDoor"] = new Color(0.6f, 0f, 1f),
            ["GetsPushedDown"] = new Color(0.6f, 0f, 1f),
            ["TakeNewKnife"] = new Color(0.6f, 0f, 1f),
            ["YandereCookingEvent"] = new Color(0.6f, 0f, 1f),
            ["YandereModeIntro"] = new Color(0.6f, 0f, 1f),
            ["PlayRPS"] = new Color(0.6f, 0f, 1f),
            ["LetsPlayRPS"] = new Color(0.6f, 0f, 1f),
            ["LetsPlayRPSKey"] = new Color(0.6f, 0f, 1f),
            ["LetsPlayRPSKeyExtreme"] = new Color(0.6f, 0f, 1f),
            ["PostRPS"] = new Color(0.6f, 0f, 1f),
            ["MoveToLocation"] = new Color(0.6f, 0f, 1f),
            ["LockRoomAndCount"] = new Color(0.6f, 0f, 1f),

            // GREEN - Low Danger/Passive
            ["Idle"] = Color.green,
            ["IDLING"] = Color.green,
            ["Hiding"] = Color.green,
            ["InteractingWithDoor"] = Color.green,
            ["InteractingWithSwitch"] = Color.green,
            ["KnockedOut"] = Color.green,
            ["ShutDownPower"] = Color.green,
            ["HideTheKey"] = Color.green,
            ["CountingTen"] = Color.green,
            ["ComeHere"] = Color.green,
            ["GiveSpace"] = Color.green,
            ["GoAndResetPosition"] = Color.green,
            ["RideOnTheBack"] = Color.green,
            ["GetOffFromBack"] = Color.green,
            ["GiveMeKey"] = Color.green,
            ["PositionForDrag"] = Color.green,
            ["FakeAttack"] = Color.green,
            ["PassiveMode"] = Color.green,
            ["FollowAndPoint"] = Color.green,
            ["BunnyHop"] = Color.green,
            ["GoOutsideSchool"] = Color.green,
            ["TellPlayerCode"] = Color.green,
            ["SitOnOfficeTable"] = Color.green,
            ["TalkInPlace"] = Color.green,
            ["TakeToRoom"] = Color.green,
            ["TrySwitchingOnPower"] = Color.green,
            ["TalkToPlayer"] = Color.green,
            ["TryOpeningBreakerShield"] = Color.green,
            ["GiveKeyToPlayer"] = Color.green,
            ["SwitchPowerButton"] = Color.green,
            ["GoOutAndLockTheDoor"] = Color.green,
            ["CloseDoorFromInside"] = Color.green,
            ["TiredSaiko"] = Color.green,
            ["GetsCalmDown"] = Color.green,
            ["OffersKeyBack"] = Color.green,
            ["TakeRest"] = Color.green,
            ["GoOutAndCloseTheSafeRoom"] = Color.green,
            ["CloseTheSafeRoomFromInside"] = Color.green,
            ["StandingAction"] = Color.green,
            ["PickUpKey"] = Color.green,
            ["FallFaceDown"] = Color.green,
            ["LockTheDoorFromInside"] = Color.green,
            ["GetBookFromPlayer"] = Color.green,
            ["GiveMeDiary"] = Color.green,
            ["OpenTheDoorForPlayer"] = Color.green,
            ["FakeOfferKey"] = Color.green,
            ["Scared"] = Color.green,
            ["ScaredByMask"] = Color.green,
            ["DropKeyAndRunAWay"] = Color.green,
            ["SittingInExtremeMode"] = Color.green,
            ["GetStunned"] = Color.green,
            ["STATIONARY"] = Color.green,
            ["YourKey"] = Color.green,
        };

        public SaikoGUI(SaikoCamera camera, SaikoAILogger logger)
        {
            this.cameraModule = camera;
            this.loggerModule = logger;
        }

        /// <summary>
        /// Handle GUI-related input (called from Update)
        /// </summary>
        public void HandleInput()
        {
            if (!SceneManager.GetActiveScene().name.Contains("LevelNew"))
                return;

            // F1 - Toggle camera view
            if (Input.GetKeyDown(KeyCode.F1))
            {
                cameraModule?.ToggleCameraView();
            }

            // F2 - Toggle GUI display
            if (Input.GetKeyDown(KeyCode.F2))
            {
                ShowGUIDisplay = !ShowGUIDisplay;
                MelonLogger.Msg($"GUI Display: {(ShowGUIDisplay ? "ON" : "OFF")}");
            }
        }

        /// <summary>
        /// Render all GUI elements
        /// </summary>
        public void RenderGUI()
        {
            if (!ShowGUIDisplay || !SceneManager.GetActiveScene().name.Contains("LevelNew"))
                return;

            if (loggerModule == null || !loggerModule.IsEnabled)
                return;

            // Initialize GUI style
            if (guiStyle == null)
            {
                guiStyle = new GUIStyle();
                guiStyle.fontSize = 16;
                guiStyle.fontStyle = FontStyle.Bold;
                guiStyle.normal.textColor = Color.white;
            }

            // Get AI state data from logger
            var aiStateData = loggerModule.GetAIStateData();
            
            float yOffset = 10f;
            foreach (var aiData in aiStateData)
            {
                DrawAIStateInfo(aiData, ref yOffset);
            }

            // Draw keybind hints (reset color to white first)
            guiStyle.normal.textColor = Color.white;
            GUI.Label(new Rect(10, Screen.height - 60, 300, 25), "F1: Toggle Camera", guiStyle);
            GUI.Label(new Rect(10, Screen.height - 35, 300, 25), "F2: Toggle Display", guiStyle);
        }

        private void DrawAIStateInfo(AIStateData data, ref float yOffset)
        {
            if (data == null || data.CharacterName == null)
                return;

            // Determine color based on distance
            Color distanceColor = GetDistanceColor(data.HorizontalDistance);
            Color stateColor = GetStateColor(data.AIState, data.HorizontalDistance);

            guiStyle.normal.textColor = Color.white;
            GUI.Label(new Rect(10, yOffset, 400, 25), $"=== {data.CharacterName} ===", guiStyle);
            yOffset += 25;

            // Distance with color coding
            guiStyle.normal.textColor = distanceColor;
            GUI.Label(new Rect(10, yOffset, 400, 25), $"Distance: {data.HorizontalDistance:F1}u ({data.RelativePosition})", guiStyle);
            yOffset += 25;

            // AI State with color coding
            guiStyle.normal.textColor = stateColor;
            GUI.Label(new Rect(10, yOffset, 500, 25), $"State: {data.AIState}", guiStyle);
            yOffset += 30;
        }

        private Color GetDistanceColor(float distance)
        {
            if (distance > 30f)
                return Color.green;  // Safe
            else if (distance > 19f)
                return Color.yellow; // Caution
            else
                return Color.red;    // Danger
        }

        private Color GetStateColor(string state, float distance)
        {
            // Try exact match first (most efficient)
            if (stateColors.TryGetValue(state, out Color color))
            {
                return color;
            }

            // Fallback: Check if state contains any known state keyword
            foreach (var kvp in stateColors)
            {
                if (state.Contains(kvp.Key))
                {
                    return kvp.Value;
                }
            }

            // Unknown state - return white
            return Color.white;
        }
    }
}

