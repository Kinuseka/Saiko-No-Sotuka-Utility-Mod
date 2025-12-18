using MelonLoader;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SaikoUtilityMod
{
    public class SaikoCamera
    {
        static string playText = string.Empty; // Set the "Play" text for Nightmare Mode

        // === Camera Toggle ===
        private Camera mainCamera;
        private Camera saikoCamera;
        private bool cameraSwapped = false;

        public SaikoCamera()
        {
        }

        public void OnSceneLoaded(int buildIndex, string sceneName)
        {
            if (!sceneName.Contains("LevelNew"))
                return;

            // Reset camera swap state
            cameraSwapped = false;

            // Set player's camera
            mainCamera = Camera.main;
            mainCamera.depth = 0;
            
            if (GameObject.Find("bunny_saiko") || GameObject.Find("sane saiko") || GameObject.Find("nightmare"))
            {
                var cam = new GameObject("Camera");
                Transform head;

                if (GameObject.Find("bunny_saiko"))
                    head = GetHead("bunny_saiko");
                else if (GameObject.Find("nightmare"))
                    head = GetHead("nightmare");
                else
                    head = GetHead("sane saiko");

                // Creating Saiko's camera
                cam.AddComponent<Camera>();
                cam.transform.position = head.position;
                cam.transform.rotation = head.rotation;
                cam.transform.SetParent(head);
                cam.SetActive(true);
                saikoCamera = cam.GetComponent<Camera>();
                if (saikoCamera) {
                    saikoCamera.rect = new Rect(.75f, 0.75f, .35f, .35f);
                    saikoCamera.depth = 5;
                }
                return;
            }

            var cam2 = GetHead("yandere 2").FindChild("Camera");
            if (cam2) {
                cam2.gameObject.SetActive(true);
                saikoCamera = cam2.GetComponent<Camera>();
                if (saikoCamera) {
                    saikoCamera.rect = new Rect(.75f, 0.75f, .35f, .35f);
                    saikoCamera.depth = 5;
                }
            }
        }

        public void Update()
        {
            // Just unlocks the Nightmare Mode
            if (SceneManager.GetActiveScene().name.Contains("MainMenu"))
            {
                var n = GameObject.Find("MainMenu").transform.FindChild("Canvas").FindChild("ChooseDifficulty").FindChild("Practice (1)").gameObject;
                var textComp = n.transform.FindChild("Text").GetComponent<Text>();

                if (playText.Equals(string.Empty))
                    playText = textComp.text;

                textComp.text = playText;
                n.GetComponent<Button>().interactable = true;
            }
        }

        public void ToggleCameraView()
        {
            if (mainCamera == null || saikoCamera == null)
            {
                MelonLogger.Warning("Cameras not initialized!");
                return;
            }

            cameraSwapped = !cameraSwapped;

            if (cameraSwapped)
            {
                // Swap: Main camera becomes small, Saiko camera becomes big
                mainCamera.rect = new Rect(0.75f, 0.75f, 0.25f, 0.25f);
                mainCamera.depth = 5;
                saikoCamera.rect = new Rect(0f, 0f, 1f, 1f);
                saikoCamera.depth = 0;
                MelonLogger.Msg("Camera View: SAIKO (Main view)");
            }
            else
            {
                // Normal: Main camera is big, Saiko camera is small
                mainCamera.rect = new Rect(0f, 0f, 1f, 1f);
                mainCamera.depth = 0;
                saikoCamera.rect = new Rect(0.75f, 0.75f, 0.25f, 0.25f);
                saikoCamera.depth = 5;
                MelonLogger.Msg("Camera View: PLAYER (Main view)");
            }
        }

        private Transform GetHead(string name)
        {
            var character = GameObject.Find(name);
            if (character == null)
                return null;

            var armatureName = "Armature" + (name.Contains("bunny") ? ".002" : "");
            return character.transform
                .FindChild(armatureName)
                .FindChild("mixamorig:Hips")
                .FindChild("mixamorig:Spine")
                .FindChild("mixamorig:Spine1")
                .FindChild("mixamorig:Spine2")
                .FindChild("mixamorig:Neck")
                .FindChild("mixamorig:Head");
        }
    }
}
