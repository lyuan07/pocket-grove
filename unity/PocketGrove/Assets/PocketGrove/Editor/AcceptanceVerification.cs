using PocketGrove.Gameplay;
using UnityEditor;
using UnityEngine;

namespace PocketGrove.Editor
{
    internal static class AcceptanceVerification
    {
        [MenuItem("Pocket Grove/Verification/Show Full Run Game Over")]
        private static void ShowFullRunGameOver()
        {
            FindController().RunEditorFullRunVerification();
        }

        [MenuItem("Pocket Grove/Verification/Show Simultaneous Row And Column Clear")]
        private static void ShowSimultaneousRowAndColumnClear()
        {
            FindController().RunEditorSimultaneousClearVerification();
        }

        [MenuItem("Pocket Grove/Verification/Show Full Run Game Over", true)]
        [MenuItem("Pocket Grove/Verification/Show Simultaneous Row And Column Clear", true)]
        private static bool VerificationIsAvailable()
        {
            return EditorApplication.isPlaying && Object.FindFirstObjectByType<PocketGroveBoardController>() != null;
        }

        private static PocketGroveBoardController FindController()
        {
            var controller = Object.FindFirstObjectByType<PocketGroveBoardController>();
            if (!EditorApplication.isPlaying || controller == null)
            {
                throw new System.InvalidOperationException("Enter Play mode before running a Pocket Grove verification scenario.");
            }

            return controller;
        }
    }
}
