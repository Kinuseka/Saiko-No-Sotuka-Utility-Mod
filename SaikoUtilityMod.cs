using MelonLoader;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SaikoUtilityMod
{
    public class SaikoUtilityMod : MelonMod
    {
        // Submodules
        private SaikoCamera cameraModule;
        private SaikoAILogger aiLoggerModule;
        private SaikoGUI guiModule;

        public override void OnInitializeMelon()
        {
            base.OnInitializeMelon();
            MelonLogger.Msg("=== Saiko Utility Mod Initialized ===");
            
            // Initialize submodules (order matters!)
            aiLoggerModule = new SaikoAILogger(enabled: true);
            cameraModule = new SaikoCamera();
            guiModule = new SaikoGUI(cameraModule, aiLoggerModule);
            
            MelonLogger.Msg("All modules loaded successfully!");
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            base.OnSceneWasLoaded(buildIndex, sceneName);
            
            // Delegate to camera module
            cameraModule?.OnSceneLoaded(buildIndex, sceneName);
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            
            // Update AI Logger module
            aiLoggerModule?.Update();
            
            // Update Camera module
            cameraModule?.Update();
            
            // Handle GUI input
            guiModule?.HandleInput();
        }

        public override void OnGUI()
        {
            base.OnGUI();
            
            // Delegate GUI rendering to GUI module
            guiModule?.RenderGUI();
        }
    }
}

