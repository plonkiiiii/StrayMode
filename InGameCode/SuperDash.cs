// Dash, but SUPER. Regular dash is shaking in its boots.
using UnityEngine;
using UnityEngine.UI;
using static Straymode.MainCode;
using System.Collections.Generic;
using ULTRAKILL.Cheats;
using HarmonyLib;

namespace Straymode.InGameCode
{
    // Class is in session.
    [ConfigureSingleton(SingletonFlags.NoAutoInstance)]
    public class SuperDash : MonoSingleton<SuperDash>
    {
        public bool canJump;

        // Ready, set, go.
        public void Start()
        {

        }

        // Are we there yet? Are we there yet? Are we there yet?
        public void Update()
        {
            if (NewMovement.Instance?.modNoJump == true || !NewMovement.Instance) return;
            if (HookArm.Instance?.state == HookState.Pulling) { RefreshJump(); return; }
            if (InputManager.Instance && NewMovement.Instance)
            {
                bool flag = NewMovement.Instance.gc.onGround ||
                    NewMovement.Instance.gc.canJump ||
                    NewMovement.Instance.wcGroup.CheckForEnemyCols() ||
                    NewMovement.Instance.wcGroup.TryGetActiveInstance(out WallCheck wallCheck) ||
                    (wallCheck != null && wallCheck.onWall && NewMovement.Instance.currentWallJumps > 0);
                if (InputManager.Instance.InputSource.Jump.WasPerformedThisFrame && canJump && !flag)
                {
                    NewMovement.Instance.Jump();
                    NewMovement.Instance.windState = Mathf.Max(1f,NewMovement.Instance.windState);
                    canJump = false;
                }
            }
        }

        // Refreshing jump. Ahh, minty.
        public void RefreshJump()
        {
            if (canJump) return;
            canJump = true;
        }
        // Patches that make the super dash extra super.
        [HarmonyPatch]
        public class SuperDashPatches
        {
            // Here be code.
            [HarmonyPrefix, HarmonyPatch(typeof(NewMovement), nameof(NewMovement.FixedUpdate))]
            public static void RefreshJump(NewMovement __instance) 
            {
                bool flag = NewMovement.Instance.gc.onGround ||
                    NewMovement.Instance.gc.canJump ||
                    NewMovement.Instance.wcGroup.CheckForEnemyCols() ||
                    NewMovement.Instance.wcGroup.TryGetActiveInstance(out WallCheck wallCheck) ||
                    (wallCheck != null && wallCheck.onWall && NewMovement.Instance.currentWallJumps > 0);
                if (flag) 
                    Instance?.RefreshJump(); 
            }
            // RefreshJump 2: Refresh Harder.
            [HarmonyPrefix, HarmonyPatch(typeof(NewMovement), nameof(NewMovement.WallJump))]
            public static void RefreshJump2(NewMovement __instance)
            {
                Instance?.RefreshJump();
            }
        }
    }
}
