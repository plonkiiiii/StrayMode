using UnityEngine;
using UnityEngine.UI;
using static Straymode.MainCode;
using System.Collections.Generic;
using ULTRAKILL.Cheats;
using HarmonyLib;

namespace Straymode.InGameCode
{
    [ConfigureSingleton(SingletonFlags.NoAutoInstance)]
    public class SuperDash : MonoSingleton<SuperDash>
    {
        public bool canJump;

        public void Start()
        {

        }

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

        public void RefreshJump()
        {
            if (canJump) return;
            canJump = true;
        }
        [HarmonyPatch]
        public class SuperDashPatches
        {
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
            [HarmonyPrefix, HarmonyPatch(typeof(NewMovement), nameof(NewMovement.WallJump))]
            public static void RefreshJump2(NewMovement __instance)
            {
                Instance?.RefreshJump();
            }
        }
    }
}
