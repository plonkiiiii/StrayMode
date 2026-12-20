// Dual wield, but angry about it.
using System;
using UnityEngine;
using HarmonyLib;

namespace Straymode.WeaponCode
{
    // A class act.
    public class EnrageWield : MonoBehaviour
    {
        // Token: 0x060005A7 RID: 1447 RVA: 0x00027771 File Offset: 0x00025971
        // Wakey wakey, eggs and bakey.
        public void Awake()
        {
            this.meter = MonoSingleton<PowerUpMeter>.Instance;
        }

        // Token: 0x060005A8 RID: 1448 RVA: 0x0002778C File Offset: 0x0002598C
        // And so it begins.
        public void Start()
        {
            if (this.juiceAmount == 0f)
            {
                this.juiceAmount = 30f;
            }
            if (this.meter.juice < this.juiceAmount)
            {
                this.meter.latestMaxJuice = this.juiceAmount;
                this.meter.juice = this.juiceAmount;
            }
            this.meter.powerUpColor = new Color(1f, 0.6f, 0f);
            this.juiceGiven = true;
        }

        // Token: 0x060005A9 RID: 1449 RVA: 0x00027884 File Offset: 0x00025A84
        // Lights on.
        public void OnEnable()
        {
            MainCode.rageCount++;
        }

        // Token: 0x060005AA RID: 1450 RVA: 0x0002789D File Offset: 0x00025A9D
        // Brb.
        public void OnDisable()
        {
            MainCode.rageCount--;
        }

        // Token: 0x060005AB RID: 1451 RVA: 0x000278B6 File Offset: 0x00025AB6
        // Tick tock.
        public void Update()
        {
            if (this.juiceGiven && this.meter.juice <= 0f)
            {
                this.EndPowerUp();
                return;
            }
        }

        // Powerup over. Back to your regular rage.
        public void EndPowerUp()
        {
            Destroy(base.gameObject);
        }

        // Token: 0x040007D8 RID: 2008
        public PowerUpMeter meter;

        // Token: 0x040007D9 RID: 2009
        public float juiceAmount;

        // Token: 0x040007DA RID: 2010
        public bool juiceGiven;

        // Token: 0x040007DD RID: 2013
        public float delay;
    }

    // Two of everything. Twice the fun, twice the ammo, twice the bugs.
    [HarmonyPatch]
    public static class DualPatch
    {
        // You died. It's fine. We've all been there. (Respawn handling.)
        [HarmonyPrefix]
        [HarmonyPatch(typeof(NewMovement), "Respawn")]
        public static void RespawnPatch()
        {
            foreach (EnrageWield ew in GameObject.FindObjectsOfType<EnrageWield>())
            {
                ew.EndPowerUp();
            }
        }
        // Two hands, two guns, zero chill.
        [HarmonyPrefix]
        [HarmonyPatch(typeof(DualWieldPickup), "PickedUp")]
        public static bool DualWieldPatch(DualWieldPickup __instance)
        {
            if(!MainCode.tcenabled) return true;
            if (PrefsManager.instance.GetInt("DualRageTut", 0) != 1)
            {
                PrefsManager.instance.SetInt("DualRageTut", 1);
                MainCode.SendHudMessage("<color=yellow>DUAL DAMAGE</color>: Double damage dealt by all weapons.", 0, false);
                MainCode.ClearHudMessage(5);
            }
            DualWieldPickup dw = __instance;
            if (MonoSingleton<GunControl>.Instance)
            {
                GameObject effect = UnityEngine.GameObject.Instantiate<GameObject>(dw.pickUpEffect, dw.transform.position, Quaternion.identity);
                effect.GetComponent<AudioSource>().clip = MainCode.FetchFromBundle<AudioClip>("Sounds/Rage.ogg", true);
                effect.GetComponent<AudioSource>().pitch = 1;
                effect.GetComponent<AudioSource>().Play();

                MonoSingleton<CameraController>.Instance.CameraShake(0.35f);
                if (!dw.infiniteUses)
                {
                    dw.gameObject.SetActive(false);
                }
                if (MonoSingleton<PlayerTracker>.Instance.playerType == PlayerType.Platformer)
                {
                    MonoSingleton<PlatformerMovement>.Instance.AddExtraHit(3);
                    return false;
                }
                GameObject gameObject = new GameObject();
                gameObject.transform.SetParent(MonoSingleton<GunControl>.Instance.transform, true);
                gameObject.transform.localRotation = Quaternion.identity;
                EnrageWield[] componentsInChildren = MonoSingleton<GunControl>.Instance.GetComponentsInChildren<EnrageWield>();
                EnrageWield dualWield = gameObject.AddComponent<EnrageWield>();
                dualWield.delay = 0.05f;
                dualWield.juiceAmount = dw.juiceAmount;
                if (componentsInChildren != null && componentsInChildren.Length != 0)
                {
                    dualWield.delay += (float)componentsInChildren.Length / 20f;
                }
            }
            return false;
        }
    }
}
