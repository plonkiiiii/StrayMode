// THE file. 6000 lines. Here be dragons, Minotaurs, and a lot of very justified swearing at Hakita.
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Logging;
using HarmonyLib;
using Straymode.IdentifierCode;
using Straymode.InGameCode.CustomProjectiles;
using Straymode.InGameCode;
using Straymode.WeaponCode;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TMPro;
using ULTRAKILL.Cheats;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Audio;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static SaveSlotMenu;
using static Straymode.SMPluginInfo;
using Sandbox;
using static Straymode.MainCode.EnemyPatches;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.Animations.Rigging;
using UnityEngine.ResourceManagement.ResourceProviders;
using static Straymode.IdentifierCode.MapModificationsLoaderProxy;
using UnityEngine.AI;
using System.Data;
using ULTRAKILL.Enemy;
using ULTRAKILL.Portal;

namespace Straymode
{
    // Name tag for BepInEx. 'Hi my name is STRAYMODE and I will be replacing your entire game today.'
    public static class SMPluginInfo
    {
        public const string guid = "plonk.straymode", modName = "Straymode2", ver = "3.5.0";
    }

    // The main event. Grab a snack, this class is longer than most novels.
    [BepInPlugin(guid, modName, ver)]
    public class MainCode : BaseUnityPlugin
    {

        public static MainCode Instance;

        public static bool tcenabled;

        public static /*AssetBundle*/ string tcbundle, tcscenes;

        public static GameObject bluearm, redarm;

        public static ManualLogSource Loge = new ManualLogSource("Straymode2");
        public static plog.Logger Loge2 = new plog.Logger("Straymode2");

        // Slides into the player's DMs, but on the HUD.
        public static void SendHudMessage(string msg, int delay = 0, bool silent = false)
        {
            MonoSingleton<HudMessageReceiver>.Instance.SendHudMessage(msg, "", "", delay, silent);
        }

        // Unsends the message. 'Sorry, wrong V1.'
        public static IEnumerator ClearHudMessage(float time)
        {
            yield return new WaitForSeconds(time);
            MonoSingleton<HudMessageReceiver>.Instance.ClearMessage();
        }

        public static Type Fetch<Type>(string name)
        {
            return Addressables.LoadAssetAsync<Type>(name).WaitForCompletion();
        }

        public static Type FetchFromBundle<Type>(string name, bool autofill = false) where Type : UnityEngine.Object
        {
            if (!autofill)
            {
                return Addressables.LoadAssetAsync<Type>(name).WaitForCompletion();
            }
            else
            {
                return Addressables.LoadAssetAsync<Type>("Assets/formods/straymode/" + name).WaitForCompletion();
            }
        }

        // Reaches into the 74 MB bundle and pulls out a rabbit. Usually.
        public static SceneInstance LoadFromBundle(string name, LoadSceneMode mode = LoadSceneMode.Additive, bool autofill = true)
        {
            return Addressables.LoadSceneAsync(autofill ? ("Assets/formods/straymode/" + name) : (name), mode).WaitForCompletion();
        }

        public static AsyncOperationHandle<Type> FetchFromBundleAsync<Type>(string name, bool autofill = false) where Type : UnityEngine.Object
        {
            if (!autofill)
            {
                return Addressables.LoadAssetAsync<Type>(name);
            }
            else
            {
                return Addressables.LoadAssetAsync<Type>("Assets/formods/straymode/" + name);
            }
        }

        // Sets the layer on everything, all the way down. Turtles all the way down.
        public static void SetLayerRecursive(GameObject gobject, string layername)
        {
            gobject.layer = LayerMask.NameToLayer(layername);
            foreach (Transform child in gobject.transform)
            {
                child.gameObject.layer = LayerMask.NameToLayer(layername);

                Transform _HasChildren = child.GetComponentInChildren<Transform>();
                if (_HasChildren != null)
                    SetLayerRecursive(child.gameObject, layername);

            }
        }

        // Have you seen my child? About this tall, Transform, answers to its name.
        public static GameObject FindChild(Transform parent, string objPath)
        {
            GameObject child2 = parent.Find(objPath).gameObject;
            return child2;
        }

        // Shake it like a Polaroid picture (the camera, that is).
        public Vector3 Shake(Vector3 originpos, Vector3 pos, float shakeamt)
        {
            Vector3 pos2 = Vector3.zero;
            pos2 = pos + new Vector3(UnityEngine.Random.Range(-shakeamt, shakeamt), UnityEngine.Random.Range(-shakeamt, shakeamt), UnityEngine.Random.Range(-shakeamt, shakeamt));
            pos2 = new Vector3(Mathf.Clamp(pos2.x, originpos.x - 0.01f, originpos.x + 0.01f),
                Mathf.Clamp(pos2.y, originpos.y - 0.01f, originpos.y + 0.01f),
                Mathf.Clamp(pos2.z, originpos.z - 0.01f, originpos.z + 0.01f));
            return pos2;
        }

        // Dear diary, today the mod did something.
        public static void Log(string log, int type = 1, bool plog = false)
        {
            if (!log.ToLower().StartsWith("[straymode] ")) log = "[Straymode] " + log;
            switch (type)
            {
                case 1:
                    if (plog) Loge2.Info(log);
                    Loge.LogInfo(log);
                    break;
                case 2:
                    if (plog) Loge2.Warning(log);
                    Loge.LogWarning(log);
                    break;
                case 3:
                    if (plog) Loge2.Error(log);
                    Loge.LogError(log);
                    break;
            }
        }

        // Layer vs layer. Fight!
        public static bool CompareLayer(LayerMask mask, int layer)
        {
            return mask == (mask | (1 << layer));
        }

        // Which slot is this weapon in? The eternal question.
        public static SlotData GetSlot(int slot)
        {
            int currentSlot = GameProgressSaver.currentSlot;
            GameProgressSaver.currentSlot = slot;
            string savePath = GameProgressSaver.SavePath;
            SlotData val = null;
            val = ((!Directory.Exists(savePath)) ? null : ((GameProgressSaver.ReadFile(GameProgressSaver.generalProgressPath) is GameProgressMoneyAndGear) ? GameProgressSaver.GetDirectorySlotData(savePath) : null));
            if (val == null)
            {
                val = new SlotData
                {
                    exists = false
                };
            }
            GameProgressSaver.currentSlot = currentSlot;
            return val;
        }

        // Is it even? Is it odd? Mathematicians HATE this one simple trick.
        public static bool IsEven(int value)
        {
            if ((float)value / 2 == Mathf.RoundToInt((float)value / 2) || value == 0)
            {
                return true;
            }
            return false;
        }

        // Checks if another mod showed up to the party.
        public static bool IsPluginLoaded(string guid)
        {
            if (!Chainloader.PluginInfos.ContainsKey(guid))
                return false;

            return Chainloader.PluginInfos[guid].Instance != null;
        }

        private static AudioMixerGroup mainMixer, SMMixer;

        private static Shader MainShader;
        // Experimental. Read: 'do not touch, might explode'.
        public static void RefreshCatalogExperimental()
        {
            Instance.StartCoroutine(RefreshCatalog());
        }
        // Refreshes the Addressables catalog. Addressables jank sold separately.
        public static IEnumerator RefreshCatalog()
        {
            string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            tcbundle = directoryName;
            if (tcbundle != null)
            {
                string str = "[Straymode] Got bundle ";
                Log(str + (tcbundle != null ? tcbundle.ToString() : null), 1, true);

                string catalogPath = Path.Combine(directoryName, "catalog.json");

                string settingsPath = Path.Combine(directoryName, "settings.json");

                AsyncOperationHandle<IResourceLocator> cat = Addressables.LoadContentCatalogAsync(catalogPath, true, null);
                cat.Completed += (_) =>
                {
                    foreach (string key in cat.Result.Keys)
                    {
                        if (key.StartsWith("Assets/formods/straymode/"))
                            Log(key, 1);
                    }
                    Log("Successfully Reloaded Content Catalog!", 2, true);
                };
                yield return cat;
            }
            else
            {
                Log("[Straymode] Failed to get bundles!", 3, true);
            }
            yield return null;
        }

        public static Dictionary<int, List<AssetReferenceSoundtrackSong>> Tracks = new()
        {
            {0, new() },
            {1, new() },
            {2, new() },
        };
        // Rise and shine, STRAYMODE. Time to replace everything.
        public void Awake()
        {
            if (gameObject != null && gameObject.hideFlags != HideFlags.HideAndDontSave)
            {
                gameObject.hideFlags = HideFlags.HideAndDontSave;
            }
            Loge = Logger;
            MainCode.Instance = this;
            MainShader = Fetch<Shader>("Assets/Shaders/MasterShader/ULTRAKILL-Standard.shader");
            if (tcbundle == null)
            {
                string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

                tcbundle = directoryName;
                if (tcbundle != null)
                {
                    string str = "[Straymode] Got bundle ";
                    Log(str + (tcbundle != null ? tcbundle.ToString() : null), 1);

                    string catalogPath = Path.Combine(directoryName, "catalog.json");

                    string settingsPath = Path.Combine(directoryName, "settings.json");

                    AsyncOperationHandle<IResourceLocator> cat = Addressables.LoadContentCatalogAsync(catalogPath, true, null);
                    cat.Completed += (_) =>
                    {
                        foreach (string key in cat.Result.Keys)
                        {
                            if (key.StartsWith("Assets/formods/straymode/"))
                            {
                                Log(key, 1);
                                string key2 = key.Replace("Assets/formods/straymode/", "");
                                if (key2.StartsWith("Music/SMA"))
                                {
                                    Tracks[key2.Contains("1") ? 0 : (key2.Contains("2") ? 1 : (key2.Contains("3") ? 2 : 3))].Add(new AssetReferenceSoundtrackSong(key.Clone() as string));
                                }
                            }
                        }
                        Log("Got Content Catalog!", 1);
                    };
                }
                else
                {
                    Log("[Straymode] Failed to get bundles!", 3);
                }
            }
            if (tcbundle != null)
            {
                Log("[Straymode] Got bundle");
            }
            SceneManager.sceneLoaded += OnSceneChange;
            Log("[Straymode] Added onscenechange");
            Log("Straymode loaded!");
        }

        private static GameObject[] arm, shotgun, lasergun, rail;

        public static Dictionary<string, GameObject[]> Weapons = new Dictionary<string, GameObject[]>(0);

        static bool GotWeapons;

        // Gotta catch 'em all.
        public static void GetWeapons()
        {
            GotWeapons = true;
            bluearm = FetchFromBundle<GameObject>("Weapons/Stray arm blue.prefab", true);
            Log("[Straymode] Got Bluearm ");
            redarm = FetchFromBundle<GameObject>("Weapons/Stray Arm Red.prefab", true);
            Log("[Straymode] Got Redarm ");
            GameObject[] arm_p = new GameObject[2]; arm_p[0] = FetchFromBundle<GameObject>("Weapons/Stray Pistol.prefab", true);
            Log("[Straymode] Got ArmPierce " + arm_p[0] + " : " + arm_p[1]);
            GameObject[] arm_m = new GameObject[2]; arm_m[0] = FetchFromBundle<GameObject>("Weapons/Stray Pistol Marksman.prefab", true);
            Log("[Straymode] Got ArmMarks " + arm_m[0] + " : " + arm_m[1]);
            GameObject[] arm_3 = new GameObject[2]; arm_3[0] = FetchFromBundle<GameObject>("Weapons/Unknown.prefab", true);
            Log("[Straymode] Got Arm3 " + arm_3[0] + " : " + arm_3[1]);
            if (GetWeapon("ArmPierce", false) == null) Weapons.Add("ArmPierce", arm_p);
            if (GetWeapon("ArmMarks", false) == null) Weapons.Add("ArmMarks", arm_m);
            if (GetWeapon("Arm3", false) == null) Weapons.Add("Arm3", arm_3);

            GameObject[] laser_c = new GameObject[2]; laser_c[0] = FetchFromBundle<GameObject>("Weapons/Stray Lasergun.prefab", true); laser_c[1] = FetchFromBundle<GameObject>("Weapons/Stray Sickle.prefab", true);
            Log("[Straymode] Got LaserCore " + laser_c[0] + " : " + laser_c[1]);
            GameObject[] laser_o = new GameObject[2]; laser_o[0] = FetchFromBundle<GameObject>("Weapons/Stray Lasergun Overcharge.prefab", true);
            Log("[Straymode] Got LaserOC " + laser_o[0] + " : " + laser_o[1]);
            GameObject[] laser_3 = new GameObject[2]; laser_3[0] = FetchFromBundle<GameObject>("Weapons/Unknown.prefab", true);
            Log("[Straymode] Got Laser3 " + laser_3[0] + " : " + laser_3[1]);
            if (GetWeapon("LaserCore", false) == null) Weapons.Add("LaserCore", laser_c);
            if (GetWeapon("LaserOC", false) == null) Weapons.Add("LaserOC", laser_o);
            if (GetWeapon("Laser3", false) == null) Weapons.Add("Laser3", laser_3);

            GameObject[] sword_c = new GameObject[2]; sword_c[0] = FetchFromBundle<GameObject>("Weapons/Stray Sword.prefab", true);
            Log("[Straymode] Got SwordC " + sword_c[0] + " : " + sword_c[1]);
            GameObject[] sword_t = new GameObject[2]; sword_t[0] = FetchFromBundle<GameObject>("Weapons/Stray Sword Telefrag.prefab", true);
            Log("[Straymode] Got SwordT " + sword_t[0] + " : " + sword_t[1]);
            GameObject[] sword_3 = new GameObject[2]; sword_3[0] = FetchFromBundle<GameObject>("Weapons/Stray Sword Red.prefab", true);
            Log("[Straymode] Got Sword3 " + sword_3[0] + " : " + sword_3[1]);
            if (GetWeapon("SwordC", false) == null) Weapons.Add("SwordC", sword_c);
            if (GetWeapon("SwordT", false) == null) Weapons.Add("SwordT", sword_t);
            if (GetWeapon("Sword3", false) == null) Weapons.Add("Sword3", sword_3);

            GameObject[] vdc = new GameObject[2]; vdc[0] = FetchFromBundle<GameObject>("Weapons/ShotgunWeapon.prefab", true);
            Log("[Straymode] Got V.D.C. " + vdc[0] + " : " + vdc[1]);
            GameObject[] dc2 = new GameObject[2]; dc2[0] = FetchFromBundle<GameObject>("Weapons/ShotgunWeapon Green.prefab", true);
            Log("[Straymode] Got M.D.C. " + dc2[0] + " : " + dc2[1]);
            GameObject[] dc3 = new GameObject[2]; dc3[0] = FetchFromBundle<GameObject>("Weapons/ShotgunWeapon Red.prefab", true);
            Log("[Straymode] Got DC3 " + dc3[0] + " : " + dc3[1]);
            if (GetWeapon("VDC", false) == null) Weapons.Add("VDC", vdc);
            if (GetWeapon("MDC", false) == null) Weapons.Add("MDC", dc2);
            if (GetWeapon("DC3", false) == null) Weapons.Add("DC3", dc3);

            GameObject[] anc = new GameObject[2]; anc[0] = FetchFromBundle<GameObject>("Weapons/Stray Anchor.prefab", true);
            Log("[Straymode] Got Anch " + anc[0] + " : " + anc[1]);
            GameObject[] anc2 = new GameObject[2]; anc2[0] = FetchFromBundle<GameObject>("Weapons/Stray Anchor Green.prefab", true);
            Log("[Straymode] Got Anch2 " + anc2[0] + " : " + anc2[1]);
            GameObject[] anc3 = new GameObject[2]; anc3[0] = FetchFromBundle<GameObject>("Weapons/Unknown.prefab", true);
            Log("[Straymode] Got Anch3 " + anc3[0] + " : " + anc3[1]);
            if (GetWeapon("Anch", false) == null) Weapons.Add("Anch", anc);
            if (GetWeapon("Anch2", false) == null) Weapons.Add("Anch2", anc2);
            if (GetWeapon("Anch3", false) == null) Weapons.Add("Anch3", anc3);

            Log("[Straymode] Got prefabs");
        }

        // Like GetWeapons, but commitment-phobic. Just one.
        public static GameObject[] GetWeapon(string key, bool reTry = true)
        {
            if (!Weapons.ContainsKey(key))
            {
                Log("[Straymode] Failed to find weapon " + key, 2);
                if (reTry) GetWeapons();
            }
            if (Weapons.TryGetValue(key, out GameObject[] weapon))
                return weapon;
            return null;
        }

        // Free weapon! No purchase necessary. Terms and Hell conditions apply.
        public static void GiveWeapon(string wep)
        {
            string pref = "";
            int slot = 0;
            int type = 0;
            if (wep.EndsWith("_Alt"))
            {
                wep.Replace("_Alt", "");
                type = 1;
            }
            switch (wep)
            {
                case "ArmPierce":
                    slot = 0;
                    pref = "rev0";
                    break;
                case "ArmMarks":
                    slot = 0;
                    pref = "rev2";
                    break;
            }
            bool flag = false;
            flag = (GameProgressSaver.CheckGear(pref) != 0 && MonoSingleton<PrefsManager>.Instance.GetInt("weapon." + pref, 0) != 0);
            if (!flag)
            {
                MonoSingleton<PrefsManager>.Instance.SetInt("weapon." + pref, 1);
                if (!SceneHelper.IsPlayingCustom)
                {
                    GameProgressSaver.AddGear(pref);
                }
            }
            GunControl.Instance.noWeapons = false;
            if (GunSetter.Instance != null)
            {
                GunSetter.Instance.enabled = true;
                GunSetter.Instance.ResetWeapons(false);
            }
            if (!flag)
            {
                for (int i = 0; i < MonoSingleton<GunControl>.Instance.slots[slot].Count; i++)
                {
                    if (MonoSingleton<GunControl>.Instance.slots[slot][i].name.Contains(GetWeapon(wep)[type].name))
                    {
                        flag = true;
                    }
                }
            }
            if (!flag)
            {
                GameObject item = Instantiate<GameObject>(GetWeapon(wep)[type], MonoSingleton<GunControl>.Instance.transform);
                MonoSingleton<GunControl>.Instance.slots[slot].Add(item);
                MonoSingleton<GunControl>.Instance.ForceWeapon(GetWeapon(wep)[type], true);
                MonoSingleton<GunControl>.Instance.noWeapons = false;
                MonoSingleton<GunControl>.Instance.UpdateWeaponList(false);
            }
            else if (SceneHelper.IsPlayingCustom)
            {
                for (int j = 0; j < MonoSingleton<GunControl>.Instance.slots[slot].Count; j++)
                {
                    if (MonoSingleton<GunControl>.Instance.slots[slot][j].name == GetWeapon(wep)[type].name + "(Clone)")
                    {
                        MonoSingleton<GunControl>.Instance.ForceWeapon(GetWeapon(wep)[type], true);
                        MonoSingleton<GunControl>.Instance.noWeapons = false;
                        MonoSingleton<GunControl>.Instance.UpdateWeaponList(false);
                    }
                }
            }
        }

        private static bool candoshit;

        // And so it begins.
        public void Start()
        {
            Harmony harmony = new Harmony("plonk.straymode");
            harmony.PatchAll();
        }

        public static bool overhealed;

        public static bool Debugging;

        public static GameObject beam;
        public static PlySCBeam bgbeam;

        public static List<StrayGun> armguns = new List<StrayGun>();
        public static List<StrayLaserGun> laserguns = new List<StrayLaserGun>();
        public static List<StraySword> swords = new List<StraySword>();
        public static List<Anchor> anchors = new List<Anchor>();
        public static List<StraySickles> sickles = new();
        public static Anchor_PhysicsSim curAnchProj;
        private static bool canTeleportPlayer;

        static bool replaced = false;
        public static void TheStupidFuckingFlashImageMethod() => NewMovement.Instance.transform.Find("Canvas/HurtScreen/Panel").GetComponent<FlashImage>().Flash(1);

        // 2-4 was too windy. Somebody close the window.
        public static void TurnOff24Wind()
        {
            GameObject m = GetMod("2-4 Mods");//GameObject.Find("2 -4 Mods(Clone)");
            if (m.GetComponentsInChildren<ParticleSystem>() != null && m.GetComponentsInChildren<ParticleSystem>().Length > 0)
                foreach (ParticleSystem s in m.GetComponentsInChildren<ParticleSystem>())
                {
                    s.emissionRate = 0;
                }
            m.transform.Find("WeatherEffect").gameObject.SetActive(false);
            m.transform.Find("WeatherEffect").GetComponent<AudioSource>().volume = 0;
            m.transform.Find("StencilApplier").GetComponent<StencilValuesByLayer>().masterShader = MainShader;
            m.transform.Find("StencilApplier").GetComponent<StencilValuesByLayer>().LateStart();
            m.transform.Find("StencilApplier").GetComponent<StencilValuesByLayer>().EnableRain(false);
        }
        //static bool replacedAssets = false;

        public static List<StraymodeTargetable> allTargetables = new List<StraymodeTargetable>();

        // New scene, who dis?
        private void OnSceneChange(Scene scene, LoadSceneMode mode)
        {
            if (!tcenabled) return;
            overhealed = false;
            telefragging = false;
            boosters.Clear();
            if (SceneHelper.CurrentScene != "Main Menu")
                Patches.ResetAllAmmos(true, true);
            allTargetables.Clear();
            if (!Debugging) return;
        }

        // Level replacement, part one: the polite wrapper.
        public static void ReplaceLevels()
        {
            if (!SceneHelper.IsPlayingCustom)
            {
                replaced = false;
                //if (!replacedAssets && candoshit) { (); replacedAssets = true; }
                Debug.Log("[Straymode] Scene Loaded");

                SceneInstance inst = LoadFromBundle("MapMods/Meshes_ActI-ActII.unity");
            }
        }

        // The ACTUAL level replacement. The other one was a decoy. 600 lines of home renovation.
        public static void RunActualLevelReplacement()
        {

            List<string> ThisIsWhatYouFuckingGetForDataminingGreaterAngelTyrosYouPiecesOfFuckingShit = new List<string>()
                {
                    "CreditsMuseum2",
                    "Level 6-2",
                };
            List<string> excludeObjects = new List<string>()
                    {
                        "EventSystem",
                        "StatsManager",
                        "FirstRoom",
                        "FirstRoom Prime",
                        "FirstRoom Secret",
                        "FirstRoom Encore",
                        "FinalRoom",
                        "Final Room",
                        "FinalRoom SecretExit",
                        "Level Info",
                        "Door Trigger",
                        "CausticVolumeManager",
                        "0-S Mods",
                        "Museum Mods",
                        "1-1 Construction",
                        "Player",
                        "Platformer",
                        "GameController",
                        "DryZoneController",
                        "OnLevelStart",
                        "ScreenDistortionController",
                        "Canvas",
                        "SuperDash Hud",
                        "'Loper",
                    };
            switch (SceneHelper.CurrentScene)
            {
                case "Main Menu":
                    FindObjectEvenIfDisabled("Canvas", "Main Menu (1)/LeftSide/Continue").GetComponent<Button>().onClick.AddListener(CheckVersion);

                    GameObject.Find("Pit (2)").SetActive(false);
                    GameObject newPit = Instantiate(FetchFromBundle<GameObject>("MapMods/Main Menu Mods.prefab", true));
                    FindObjectEvenIfDisabled("FallSound").GetComponent<AudioSource>().clip = newPit.transform.Find("Sound").GetComponent<AudioSource>().clip;
                    FindObjectEvenIfDisabled("FallSound").GetComponent<AudioSource>().Play();

                    FindObjectEvenIfDisabled("Canvas", "Main Menu (1)/LeftSide/Text (2)/Text (1)").GetComponent<TextMeshProUGUI>().text =
                        "SYSTEM INITIALIZED\r\nDIAGNOSTICS...OK\r\nSTANDBY - WAIT FOR WAKE";
                    FindObjectEvenIfDisabled("Canvas", "Main Menu (1)/LeftSide/Text (2)").GetComponent<TextMeshProUGUI>().text =
                        "<mark=#000000>SYSTEM INITALIZED\r\nDIAGNOSTICS...OK\r\nSTANDBY - WAIT FOR WAKE";
                    FindObjectEvenIfDisabled("Canvas", "Main Menu (1)/LeftSide/Text (3)/Text").GetComponent<TextMeshProUGUI>().text =
                        "SM_GREED READY";
                    FindObjectEvenIfDisabled("Canvas", "Main Menu (1)/LeftSide/Text (3)").GetComponent<TextMeshProUGUI>().text =
                        "<mark=#000000>SM_GREED READY";
                    FindObjectEvenIfDisabled("Canvas", "Main Menu (1)/LeftSide/Title").GetComponent<Image>().sprite = FetchFromBundle<Sprite>("mainmenu.png", true);
                    //FindObjectEvenIfDisabled("Canvas", "Main Menu (1)/BackgroundSwapper/CircuitBG (1)").GetComponent<RawImage>().color = new Color(1,1,1,0);

                    FindObjectEvenIfDisabled("Canvas", "Main Menu (1)/BackgroundSwapper/Text (TMP)/V1Text/Text (TMP)").GetComponent<TextMeshProUGUI>().text = "";
                    FindObjectEvenIfDisabled("Canvas", "Main Menu (1)/BackgroundSwapper/Text (TMP)/V1Text/Text (TMP) (1)").GetComponent<TextMeshProUGUI>().text = "<color=red>UNKNOWN MODULE";
                    FindObjectEvenIfDisabled("Canvas", "Main Menu (1)/BackgroundSwapper/Text (TMP)/V1Text/Text (TMP) (2)").GetComponent<TextMeshProUGUI>().text = "ARM MODULE (\"FEEDBACKER\")\r\nSTATUS CHECK...\r\n\r\n<color=red>ERROR: INCOMPATIBLE CONFIGURATION";
                    FindObjectEvenIfDisabled("Canvas", "Main Menu (1)/BackgroundSwapper/Text (TMP)/V1Text/Text (TMP) (3)").GetComponent<TextMeshProUGUI>().text =
                        "\r\n\r\n\r\n\r\n\r\n\r\n\r\n\r\n\r\nVISUAL CORTEXT MODULE\r\nSTATUS CHECK...\r\n\r\nTIME PROCESSING DILATION SYSTEM: OK\r\nVISUAL PROCESSING ACCURACY: MINIMAL";
                    FindObjectEvenIfDisabled("Canvas", "Main Menu (1)/BackgroundSwapper/Text (TMP)/V1Text/Text (TMP) (4)").GetComponent<TextMeshProUGUI>().text =
                        "LEG MODULE (FACTORY DEFAULT) (<color=red>1</color>)\r\nSTATUS CHECK...\r\n\r\n<color=red>MISSING LEG; SEEK REPAIR IMMEDIATELY</color>\r\nFALL IMPACT REDUCTION SYSTEM: OK\r\nWEIGHT REDISTRIBUTION SYSTEM: OK\r\nPOTENTIAL ENERGY STORAGE SYSTEM: OK";

                    FindObjectEvenIfDisabled("Canvas", "Main Menu (1)/V1").GetComponent<Image>().sprite = FetchFromBundle<Sprite>("StraymodeV1.png", true);
                    FindObjectEvenIfDisabled("Canvas", "Difficulty Select (1)/Background/V1").GetComponent<Image>().sprite = FetchFromBundle<Sprite>("StraymodeV1.png", true);
                    FindObjectEvenIfDisabled("Canvas", "Difficulty Select (1)/Info Background/V1").GetComponent<Image>().sprite = FetchFromBundle<Sprite>("StraymodeV1.png", true);

                    FindObjectEvenIfDisabled("Canvas", "Main Menu (1)/V1/Wings").GetComponent<Image>().color = new Color(0, 0, 0, 0);
                    FindObjectEvenIfDisabled("Canvas", "Difficulty Select (1)/Info Background/V1/Wings").GetComponent<Image>().color = new Color(0, 0, 0, 0);

                    FindObjectEvenIfDisabled("Canvas", "Main Menu (1)/V1/Knuckleblaster").GetComponent<Image>().sprite = FetchFromBundle<Sprite>("StraymodeV1KB.png", true);
                    FindObjectEvenIfDisabled("Canvas", "Difficulty Select (1)/Info Background/V1/Knuckleblaster").GetComponent<Image>().sprite = FetchFromBundle<Sprite>("StraymodeV1KB.png", true);

                    FindObjectEvenIfDisabled("Canvas", "Main Menu (1)/V1/Whiplash").GetComponent<Image>().sprite = FetchFromBundle<Sprite>("StraymodeV1Whip.png", true);
                    FindObjectEvenIfDisabled("Canvas", "Difficulty Select (1)/Info Background/V1/Whiplash").GetComponent<Image>().sprite = FetchFromBundle<Sprite>("StraymodeV1Whip.png", true);

                    FindObjectOfType<MainMenuAgony>().normalLights = newPit.transform.Find("Root/Lights").gameObject;
                    FindObjectOfType<MainMenuAgony>().agonyLights = newPit.transform.Find("Root/Agony Lights").gameObject;

                    break;
                case "Tutorial":
                    IntroTextController __instance = FindObjectOfType<IntroTextController>();

                    __instance.page1Screen.GetComponent<TextMeshProUGUI>().text =
                        FetchFromBundle<GameObject>("page 1 first.prefab", true)
                        .GetComponent<TextMeshProUGUI>().text;

                    __instance.page1SecondTimeScreen.GetComponent<TextMeshProUGUI>().text =
                        FetchFromBundle<GameObject>("page 1 second.prefab", true)
                        .GetComponent<TextMeshProUGUI>().text;

                    __instance.page2Screen.GetComponent<TextMeshProUGUI>().text =
                        FetchFromBundle<GameObject>("Page 2 Alternate.prefab", true)
                        .GetComponent<TextMeshProUGUI>().text;

                    __instance.page2NoFade.GetComponent<TextMeshProUGUI>().text =
                        FetchFromBundle<GameObject>("Page 2 NoFade Alternate.prefab", true)
                        .GetComponent<TextMeshProUGUI>().text;
                    break;
                case "Level 0-1":
                    canTeleportPlayer = true;

                    FindObjectEvenIfDisabled("3 - Gun Room", "RevolverPickUp/Revolver Heavy").SetActive(false);
                    FindObjectEvenIfDisabled("3 - Gun Room", "Pedestal").SetActive(false);

                    GameObject mods01 = GetMod("0-1 Mods"); mods01.SetActive(true);//Instantiate(FetchFromBundle<GameObject>("MapMods/0-1 Mods.prefab", true));

                    Transform bloodthing = mods01.transform.GetChild(0);

                    FindObjectEvenIfDisabled("3 - Gun Room", "RevolverPickUp").transform.localRotation = Quaternion.Euler(0, 90, 0);
                    FindObjectEvenIfDisabled("3 - Gun Room", "RevolverPickUp").GetComponent<BoxCollider>().size = new Vector3(4, 4, 4);

                    FindObjectEvenIfDisabled("3 - Gun Room", null, 1, true).SetActive(false);
                    GameObject cube = FindObjectEvenIfDisabled("3 - Gun Room", null, 10, true).transform.GetChild(0).gameObject;
                    cube.GetComponent<WeaponPickUp>().weapon = GetWeapon("ArmPierce")[0];

                    bloodthing.parent = FindObjectEvenIfDisabled("3 - Gun Room", "RevolverPickUp").transform;

                    UltrakillEvent uevent = FindObjectEvenIfDisabled("3 - Gun Room", "RevolverPickUp").GetComponent<ObjectActivator>().events;
                    GameObject[] newObjects = new GameObject[uevent.toActivateObjects.Length + 1];
                    Array.Copy(uevent.toActivateObjects, newObjects, uevent.toActivateObjects.Length);
                    newObjects[1] = bloodthing.GetChild(0).gameObject;
                    uevent.toActivateObjects = newObjects;
                    uevent.onActivate.AddListener(new UnityEngine.Events.UnityAction(SMUtils.EnableGunSetter));
                    uevent.onActivate.AddListener(new UnityEngine.Events.UnityAction(SMUtils.GiveArm1));
                    bloodthing.GetChild(0).parent = FindObjectEvenIfDisabled("3 - Gun Room").transform;

                    HudMessage msg = FindObjectEvenIfDisabled("5 - Glass Intro", "5 Nonstuff", 9, true).GetComponent<HudMessage>();
                    msg.actionReference = null;
                    msg.message = "<color=#40E7FF>STRAY ARM</color>:\n<color=orange>Alternative fire</color>: Cast a damaging beam that bounces.";
                    msg.message2 = "";
                    break;
                case "Level 0-2":
                    if (PrefsManager.instance.GetInt("ShoUseTut", 0) == 0)
                    {
                        GameObject obj = FindObjectEvenIfDisabled("ShopTutorialDoor", "", 0, false);
                        obj.GetComponent<GetPlayerPref>().enabled = false;
                        if (!obj.activeSelf)
                            obj.SetActive(true);

                        SendHudMessage("You can buy new variants of weapons you have in the <color=orange>Terminal</color>", 1, false);

                        PrefsManager.instance.SetInt("ShoUseTut", 1);
                    }
                    break;
                case "Level 0-3":
                    HudMessage[] array3 = Resources.FindObjectsOfTypeAll<HudMessage>();
                    foreach (HudMessage hudMessage in array3)
                    {
                        bool flag3 = hudMessage.gameObject.name == "Cube (3)";
                        if (flag3)
                        {
                            Log(hudMessage.message + " \n " + hudMessage.message2, 3);
                            hudMessage.message = "<color=#00ffff>MACHINESHOTGUN</color>: <color=orange>Primary Fire</color> projectiles pierce through weak enemies.";
                        }
                        else
                        {
                            bool flag4 = hudMessage.transform.parent.gameObject.name == "Spot Light";
                            if (flag4)
                            {
                                hudMessage.message = "<color=#00ffff>MACHINESHOTGUN</color>: Press '<color=orange>";
                                hudMessage.message2 = " </color>' to launch a barrage of grenades that can destroy obstacles.";
                                Log(hudMessage.message + " \n " + hudMessage.message2, 3);
                            }
                        }
                    }
                    break;
                case "Level 0-4":
                    break;
                case "Level 0-5":
                    break;
                case "Level 0-S":
                    GameObject mods0s = GetMod("0-S Mods"); mods0s.SetActive(true); //Instantiate(FetchFromBundle<GameObject>("MapMods/0-S Mods.prefab", true));
                    foreach (GameObject obj in SceneManager.GetActiveScene().GetRootGameObjects())
                    {
                        if (obj.hideFlags != HideFlags.HideAndDontSave)
                        {
                            bool flag = true;
                            excludeObjects.Remove("FirstRoom");
                            foreach (string str in excludeObjects)
                            {
                                if (obj.name.Contains(str)) { flag = false; break; }
                            }
                            if (flag)
                            {
                                obj.AddComponent<ForceDisable>();
                            }
                        }
                    }
                    mods0s.transform.Find("Hellgate Textless Variant/Opener").GetComponent<ObjectActivator>().events.toActivateObjects[0] = FindObjectEvenIfDisabled("FinalRoom SecretExit", "FinalDoor/FinalDoorOpener");
                    FindObjectEvenIfDisabled("FinalRoom SecretExit").SetActive(true);
                    break;
                case "Level 1-1":
                    Instantiate(FetchFromBundle<GameObject>("MapMods/Coin.prefab", true), FindObjectEvenIfDisabled("1 - First Field").transform).transform.
                        SetPositionAndRotation(new Vector3(-24.61f, -7.52f, 352.71f), Quaternion.Euler(270, 0, -180));
                    GetMod("1-1 Mods").SetActive(true);
                    FindObjectEvenIfDisabled("9 - Castle Hall", "9 Nonstuff/Weapon Pickup").SetActive(false);
                    FindObjectEvenIfDisabled("9 - Castle Hall", "9 Stuff/Enemies/EnemyTrigger").GetComponent<BoxCollider>().center = new Vector3(0, 0, -0.5f);
                    if (FindObjectEvenIfDisabled("9 - Castle Hall", "9 Stuff(Clone)")) FindObjectEvenIfDisabled("9 - Castle Hall", "9 Stuff(Clone)/Enemies/EnemyTrigger").GetComponent<BoxCollider>().center = new Vector3(0, 0, -0.5f);
                    HudMessage[] messages = new HudMessage[2];
                    messages[0] = FindObjectEvenIfDisabled("10 - Long Corridor", "10 Stuff(Clone)/Magnet Tutorial").GetComponent<HudMessage>();
                    if (FindObjectEvenIfDisabled("10 - Long Corridor", "10 Stuff(Clone)")) messages[1] = FindObjectEvenIfDisabled("10 - Long Corridor", "10 Stuff(Clone)/Magnet Tutorial").GetComponent<HudMessage>();
                    foreach (HudMessage msg11 in messages)
                    {
                        msg11.message = "<color=#40E7FF>CHAINSWORD</color>: <color=orange>Thrown Swords</color> pierce light enemies.";
                        msg11.actionReference = null;
                        msg11.message2 = null;
                    }
                    break;
                case "Level 1-3":
                    return;
                    GameObject mods13 = GetMod("1-3 Mods"); mods13.SetActive(true);
                    foreach (CheckPoint cp in FindObjectsOfType<CheckPoint>(true))
                    {
                        if (Vector3.Distance(cp.transform.position, new Vector3(-61f, 2.5f, 290.5f)) > 1f) continue;
                        int i = 0;
                        foreach (GameObject r in cp.roomsToInherit)
                        {
                            if (r.name == "S Stuff")
                            {
                                i = cp.roomsToInherit.IndexOf(r);
                                Destroy(r);
                            }
                        }
                        cp.roomsToInherit[i] = mods13.transform.Find("Stuff").gameObject;
                    }
                    break;
                case "Level 1-4":
                    GameObject mods14 = GetMod("1-4 Mods"); mods14.SetActive(true); //Instantiate(FetchFromBundle<GameObject>("MapMods/1-4 Mods.prefab", true));
                    FindObjectEvenIfDisabled("3 - Main Hall", "3 Nonstuff/Second Floor/Skeleton").SetActive(false);
                    FindObjectEvenIfDisabled("3 - Main Hall", "3 Nonstuff/Second Floor/Candle").SetActive(false);
                    FindObjectEvenIfDisabled("3 - Main Hall", "3 Nonstuff/Second Floor/Text").SetActive(false);
                    FindObjectEvenIfDisabled("3 - Main Hall", "3 Nonstuff/V2 Event").AddComponent<ForceDisable>();
                    FindObjectEvenIfDisabled("LimboSkybox").SetActive(false);
                    FindObjectEvenIfDisabled("V2 - Arena").SetActive(true);
                    FindObjectEvenIfDisabled("V2 - Arena").AddComponent<ForceDisable>();
                    FindObjectEvenIfDisabled("Checkpoint (1)").AddComponent<ForceDisable>();
                    AudioClip clairdelune = FindObjectEvenIfDisabled("Music - Clair de Lune").GetComponent<AudioSource>().clip;
                    Destroy(FindObjectEvenIfDisabled("Music - Clair de Lune"));
                    Destroy(FindObjectEvenIfDisabled("Music - Clair de Lune").transform.GetChild(0).GetComponent<Crossfade>());
                    MusicChanger mc = FindObjectEvenIfDisabled("Music - Clair de Lune").AddComponent<MusicChanger>();
                    FindObjectEvenIfDisabled("3DLS - Revolver Altar", "RevolverAltar/RevolverPickup").AddComponent<ForceDisable>();
                    FindObjectEvenIfDisabled("3DLS - Revolver Altar", "RevolverAltar/Altar").AddComponent<ForceDisable>();
                    FindObjectEvenIfDisabled("V2 - Arena", "V2 Nonstuff/Shop").transform.parent = null;
                    mc.oneTime = true;
                    mc.onEnable = true;
                    mc.forceOn = true;
                    mc.pitch = 1;
                    mc.clean = clairdelune;
                    mc.battle = clairdelune;
                    mc.boss = clairdelune;
                    break;
                case "Level 2-1":
                    foreach (GameObject obj in SceneManager.GetActiveScene().GetRootGameObjects())
                    {
                        if (obj.name.Contains("Mist")) obj.AddComponent<ForceDisable>();
                    }
                    FindObjectEvenIfDisabled("MinosBackground Variant").AddComponent<ForceDisable>();
                    GameObject mods21 = GetMod("2-1 Mods"); mods21.SetActive(true); //Instantiate(FetchFromBundle<GameObject>("MapMods/2-1 Mods.prefab", true));
                    mods21.GetComponentInChildren<StencilValuesByLayer>().masterShader = MainShader;
                    mods21.GetComponentInChildren<StencilValuesByLayer>().Start();
                    mods21.GetComponentInChildren<StencilValuesByLayer>().LateStart();
                    mods21.GetComponentInChildren<StencilValuesByLayer>().EnableRain(true);
                    break;
                case "Level 2-2":
                    FindObjectEvenIfDisabled("MinosBackground").AddComponent<ForceDisable>();
                    FindObjectEvenIfDisabled("4 - Railcannon Room").AddComponent<ForceDisable>();
                    GameObject mods22 = GetMod("2-2 Mods"); mods22.SetActive(true); //Instantiate(FetchFromBundle<GameObject>("MapMods/2-2 Mods.prefab", true));

                    foreach (CheckPoint cp in FindObjectsOfType<CheckPoint>())
                    {
                        if (cp.roomsToInherit.Count > 3)
                            cp.roomsToInherit[3] = mods22.transform.Find("4 - Railcannon Room (1)/4 Stuff").gameObject;
                    }

                    SetLayerRecursive(FindObjectEvenIfDisabled("5 - Second District", "5 Nonstuff/1 LOD/Forcefields (1)/Blockers"), "PlayerOnly");
                    SetLayerRecursive(FindObjectEvenIfDisabled("5 - Second District", "5 Nonstuff/Forcefields/Blockers"), "PlayerOnly");
                    SetLayerRecursive(FindObjectEvenIfDisabled("1 - First District", "1 Nonstuff/Forcefields/Blockers"), "PlayerOnly");

                    mods22.GetComponentInChildren<StencilValuesByLayer>().masterShader = MainShader;
                    mods22.GetComponentInChildren<StencilValuesByLayer>().LateStart();
                    mods22.GetComponentInChildren<StencilValuesByLayer>().EnableRain(true);
                    break;
                case "Level 2-3":
                    foreach (GameObject obj in SceneManager.GetActiveScene().GetRootGameObjects())
                    {
                        if (obj.name.Contains("Mist")) obj.AddComponent<ForceDisable>();
                    }
                    FindObjectEvenIfDisabled("MinosBackground").AddComponent<ForceDisable>();
                    GameObject mods23 = GetMod("2-3 Mods"); mods23.SetActive(true); //Instantiate(FetchFromBundle<GameObject>("MapMods/2-3 Mods.prefab", true));
                    break;
                case "Level 2-4":
                    GetMod("2-4 Mods").SetActive(true); //Instantiate(FetchFromBundle<GameObject>("MapMods/2-4 Mods.prefab", true));
                    foreach (CheckPoint cp in FindObjectsOfType<CheckPoint>())
                    {
                        cp.onRestart.AddListener(TurnOff24Wind);
                    }
                    break;
                case "Level 2-S":
                    foreach (SeasonalHats h in FindObjectEvenIfDisabled("Canvas", "PowerUpVignette/Panel/").GetComponentsInChildren<SeasonalHats>(true))
                    {
                        Destroy(h);
                    }
                    foreach (SpritePoses p in FindObjectEvenIfDisabled("Canvas", "PowerUpVignette/Panel/").GetComponentsInChildren<SpritePoses>(true))
                    {
                        foreach (Sprite spr in p.poses)
                        {
                            for (int i = 1; i < 8; i++)
                            {
                                if (spr.name.EndsWith("pose" + i))
                                {
                                    p.poses[p.poses.ToList().IndexOf(spr)] = FetchFromBundle<Sprite>("Textures/UI/pose" + i + ".png", true);
                                }
                            }
                        }
                        for (int i = 1; i < 8; i++)
                        {
                            if (p.GetComponent<Image>().sprite.name.EndsWith("pose" + i))
                            {
                                p.GetComponent<Image>().sprite = FetchFromBundle<Sprite>("Textures/UI/pose" + i + ".png", true);
                            }
                        }
                    }
                    foreach (Image i in FindObjectEvenIfDisabled("Canvas", "PowerUpVignette/Panel/").GetComponentsInChildren<Image>(true))
                    {
                        if (i.sprite.name.StartsWith("v1schoolbackgroundtest"))
                        {
                            if (!i.sprite.name.EndsWith("1"))
                                i.sprite = FetchFromBundle<Sprite>("Textures/UI/background.png", true);
                            else
                                i.sprite = FetchFromBundle<Sprite>("Textures/UI/background1.png", true);
                        }
                    }
                    FindObjectEvenIfDisabled("Canvas", "PowerUpVignette/Panel/Aspect Ratio Mask/Fallen/Panel (1)").GetComponent<Image>().sprite = FetchFromBundle<Sprite>("Textures/UI/vn-intro.png", true);
                    break;
                case "Level 3-2":
                    //Instantiate(FetchFromBundle<GameObject>("1-1 Construction.prefab", true));
                    GameObject mods32 = GetMod("3-2 Mods"); mods32.SetActive(true); //Instantiate(FetchFromBundle<GameObject>("MapMods/3-2 Mods.prefab", true));

                    FindObjectEvenIfDisabled("4 - Heart Chamber").AddComponent<ForceDisable>();

                    FindObjectEvenIfDisabled("Checkpoint").AddComponent<ForceDisable>();

                    GameObject gi = FindObjectEvenIfDisabled("gab_Intro2");
                    gi.AddComponent<ForceDisable>();

                    gi = FindObjectEvenIfDisabled("gab_Intro1");
                    gi.AddComponent<ForceDisable>();

                    FindObjectEvenIfDisabled("Music 1").GetComponent<AudioSource>().volume = 0;
                    FindObjectEvenIfDisabled("Music 2").GetComponent<AudioSource>().volume = 0;

                    gi.GetOrAddComponent<AudioDistortionFilter>().distortionLevel = 0.1f;

                    StatsManager.Instance.killRanks[0] = 0;
                    StatsManager.Instance.killRanks[1] = 1;
                    StatsManager.Instance.killRanks[2] = 1;
                    StatsManager.Instance.killRanks[3] = 1;

                    GameObject enemyless32 = Instantiate(FindObjectEvenIfDisabled("4 - Heart Chamber", "4 Stuff/EnemylessEnd"), mods32.transform);

                    FindObjectEvenIfDisabled("Player", "Main Camera/HUD Camera/HUD/FinishCanvas/Panel/Challenge/ChallengeText").GetComponent<TextMeshProUGUI>().text = "KILL LEPHANTIS IN LESS THAN 60 SECONDS";

                    break;
                case "Intermission1":
                    FindObjectEvenIfDisabled("Canvas", "PowerUpVignette/Panel/Skippables").SetActive(false);
                    FindObjectEvenIfDisabled("Canvas", "PowerUpVignette/Panel/Panel (1)").SetActive(false);
                    FindObjectEvenIfDisabled("Canvas", "PowerUpVignette/Panel/Panel").SetActive(false);
                    FindObjectEvenIfDisabled("Canvas", "PowerUpVignette/Panel/Act End Message").SetActive(false);
                    GetMod("Intermission1 Mods").SetActive(true);
                    break;
                case "Level 4-4":
                    GameObject mods44 = GetMod("4-4 Mods"); mods44.SetActive(true); //Instantiate(FetchFromBundle<GameObject>("MapMods/4-4 Mods.prefab", true));
                    mods44.SetActive(false);
                    List<GameObject> stuffs = new List<GameObject>();
                    if (FindObjectEvenIfDisabled("7 - Boss Arena 1", "7 Stuff") != null) stuffs.Add(FindObjectEvenIfDisabled("7 - Boss Arena 1", "7 Stuff"));
                    if (FindObjectEvenIfDisabled("7 - Boss Arena 1", "7 Stuff(Clone)") != null) stuffs.Add(FindObjectEvenIfDisabled("7 - Boss Arena 1", "7 Stuff(Clone)"));
                    List<GameObject> stuffs2 = new List<GameObject>();
                    if (FindObjectEvenIfDisabled("8 - Outro", "8 Stuff") != null) stuffs2.Add(FindObjectEvenIfDisabled("8 - Outro", "8 Stuff"));
                    if (FindObjectEvenIfDisabled("8 - Outro", "8 Stuff(Clone)") != null) stuffs2.Add(FindObjectEvenIfDisabled("8 - Outro", "8 Stuff(Clone)"));

                    foreach (GameObject stuff in stuffs)
                    {
                        stuff.transform.Find("BossIntro/v2_GreenArm").gameObject.SetActive(false);
                        stuff.transform.Find("BossIntro/Throne").gameObject.SetActive(false);
                        GameObject newIntro = Instantiate(mods44.transform.GetChild(0).gameObject);
                        newIntro.transform.parent = stuff.transform.Find("BossIntro");
                        stuff.transform.Find("Trigger").GetComponent<ObjectActivator>().events.onActivate.RemoveAllListeners();
                        stuff.transform.Find("Trigger").GetComponent<ObjectActivator>().events.toActivateObjects = new GameObject[]
                        {
                            stuff.transform.Find("BossIntro/VersusIntro").gameObject,
                            stuff.transform.Find("BossIntro/CleanerBossIntro(Clone)/Activator").gameObject
                        };

                        GameObject v22 = stuff.transform.Find("v2_GreenArm").gameObject;
                        for (int i = 0; i < v22.transform.childCount; i++)
                        {
                            v22.transform.GetChild(i).gameObject.SetActive(false);
                        }

                        GameObject newSlider = Instantiate(mods44.transform.GetChild(1).gameObject);
                        newSlider.transform.parent = stuff.transform.Find("v2_GreenArm");
                    }
                    foreach (GameObject stuff in stuffs2)
                    {
                        stuff.transform.Find("V2 Target/RedArmPickup/GreenArmFinal").gameObject.SetActive(false);
                        GameObject newArm = Instantiate(mods44.transform.GetChild(2).gameObject);
                        newArm.transform.parent = stuff.transform.Find("V2 Target/RedArmPickup");
                    }
                    Destroy(FindObjectEvenIfDisabled("3 - Ground Floor", "Super Secret/NailgunPickup"));
                    break;
                case "Level 4-S":
                    FindObjectEvenIfDisabled("End Teleport", "PlayerSizeExample/v1_combined").SetActive(false);
                    Transform parent = FindObjectEvenIfDisabled("End Teleport", "PlayerSizeExample").transform;
                    Instantiate(FetchFromBundle<GameObject>("Player/Clash/Dancer.prefab", true), parent.position, parent.rotation).transform.parent = parent;
                    break;
                case "Level 5-1":
                    FindObjectEvenIfDisabled("3 - Sentry Entry", "3 Stuff/Hint").GetComponent<HudMessage>().message =
                        "<color=green>INTERRUPTING SENTRIES</color>:$Piledriver (Red arm) <color=orange>//</color> Displacer <color=orange>//</color> Ground slam shockwave <color=orange>//</color> Stray Arm Orb to the antenna";
                    if (FindObjectEvenIfDisabled("3 - Sentry Entry", "3 Stuff(Clone)") != null)
                        FindObjectEvenIfDisabled("3 - Sentry Entry", "3 Stuff(Clone)/Hint").GetComponent<HudMessage>().message =
                            "<color=green>INTERRUPTING SENTRIES</color>:$Piledriver (Red arm) <color=orange>//</color> Displacer <color=orange>//</color> Ground slam shockwave <color=orange>//</color> Stray Arm Orb to the antenna";
                    break;
                case "Level 5-2":
                    GameObject e = FindObjectEvenIfDisabled("8 - Ship");
                    SkinnedMeshRenderer[] meshrenderers = e.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                    for (int i1 = 0; i1 < meshrenderers.Length; i1++)
                    {
                        meshrenderers[i1].gameObject.AddComponent<FuckingFerrymanMaterialSetter>();
                    }
                    FindObjectEvenIfDisabled("3 - Ferryman's Cabin", "3 Nonstuff/Interior/Book with Stand/Book").GetComponent<Readable>().content =
                        "<b>TEXT SCANNED - LEGIBLE SCRIPT:</b>\r\n\r\n" +
                        "<b>FIRST EXCERPT FROM TEXT</b>\r\n\r\n" +
                        "I have found this long abandoned cabin of the previous Ferryman. It has fallen into a state of disrepair. Me and my group will soon attempt to call his ship." +
                        "\r\nThough from what we have heard from the few sane sinners left may be troubling; We were told that a Machine had taken the ship. We will arm up here for some time before taking it on." +
                        "\r\n\r\n<b>REMAINING TEXT: IRRELEVANT.</b>";
                    GetMod("5-2 Mods").SetActive(true);//Instantiate(FetchFromBundle<GameObject>("MapMods/5-2 Mods.prefab", true));
                    FindObjectEvenIfDisabled("3 - Ferryman's Cabin", "3 Nonstuff/Interior/CeilingLantern (1)/Lantern/Fire").SetActive(false);
                    FindObjectEvenIfDisabled("3 - Ferryman's Cabin", "3 Nonstuff/Interior/Point Light").SetActive(false);
                    FindObjectEvenIfDisabled("3 - Ferryman's Cabin", "3 Nonstuff/Interior/Furnace/Fire").SetActive(false);
                    FindObjectEvenIfDisabled("3 - Ferryman's Cabin", "3 Nonstuff/Interior/Furnace/FireSimple").SetActive(false);
                    FindObjectEvenIfDisabled("3 - Ferryman's Cabin", "3 Nonstuff/Interior/Furnace/FireSimple (1)").SetActive(false);
                    FindObjectEvenIfDisabled("3 - Ferryman's Cabin", "3 Nonstuff/Interior/Painting").SetActive(false);
                    break;
                case "Level 5-3":
                    GameObject mods53 = GetMod("5-3 Mods"); mods53.SetActive(true); //Instantiate(FetchFromBundle<GameObject>("MapMods/5-3 Mods.prefab", true));
                    FindObjectEvenIfDisabled("Unrotated", "2 - Hall/2 Nonstuff/Decorations/Ferryman Battle Statue").SetActive(false);
                    FindObjectEvenIfDisabled("Unrotated", "2B1 - Lounge Bar/2B1 Nonstuff/Decorations/Gabriel Statue").SetActive(false);
                    FindObjectEvenIfDisabled("Unrotated", "4 - Staircase/4 Stuff/GabrielStatue").SetActive(false);
                    if (FindObjectEvenIfDisabled("Unrotated", "4 - Staircase/4 Stuff(Clone)") != null)
                        FindObjectEvenIfDisabled("Unrotated", "4 - Staircase/4 Stuff(Clone)/GabrielStatue").SetActive(false);
                    FindObjectEvenIfDisabled("Unrotated", "5 - Hologram Room/5 Nonstuff/Decorations/Hologram").AddComponent<ForceDisable>();
                    FindObjectEvenIfDisabled("7 - Rocket Launcher Hallway", "7 Stuff/Skeleton Altar/WeaponPickUp").SetActive(false);
                    Transform t2 = FindObjectEvenIfDisabled("7 - Rocket Launcher Hallway", "7 Stuff").transform;
                    t2.Find("Skeleton Altar").gameObject.SetActive(false);
                    GameObject tr = Instantiate(mods53.transform.Find("RLOBAC")).gameObject;
                    tr.transform.parent = t2;
                    tr.GetComponent<ObjectActivator>().events.toActivateObjects = new GameObject[3];
                    tr.GetComponent<ObjectActivator>().events.toActivateObjects[0] = t2.Find("Ominous Bump 2").gameObject;
                    tr.GetComponent<ObjectActivator>().events.toActivateObjects[1] = FindObjectEvenIfDisabled("Rotated", "6 - Dual Wield Arena (Sunken)");
                    tr.GetComponent<ObjectActivator>().events.toActivateObjects[2] = mods53.transform.Find("FallbackPortal").gameObject;
                    tr.SetActive(true);
                    if (GameProgressSaver.CheckGear("rock0") > 0) t2.Find("Ominous Bump 2").gameObject.SetActive(true);
                    if (FindObjectEvenIfDisabled("7 - Rocket Launcher Hallway", "7 Stuff(Clone)") != null)
                    {
                        FindObjectEvenIfDisabled("7 - Rocket Launcher Hallway", "7 Stuff(Clone)/Skeleton Altar/WeaponPickUp").SetActive(false);
                        Transform t = FindObjectEvenIfDisabled("7 - Rocket Launcher Hallway", "7 Stuff(Clone)").transform;
                        GameObject tr2 = Instantiate(mods53.transform.Find("RLOBAC")).gameObject;
                        tr2.transform.parent = t;
                        tr2.GetComponent<ObjectActivator>().events.toActivateObjects = new GameObject[3];
                        tr2.GetComponent<ObjectActivator>().events.toActivateObjects[0] = t.Find("Ominous Bump 2").gameObject;
                        tr2.GetComponent<ObjectActivator>().events.toActivateObjects[1] = FindObjectEvenIfDisabled("Rotated", "6 - Dual Wield Arena (Sunken)");
                        tr2.GetComponent<ObjectActivator>().events.toActivateObjects[2] = mods53.transform.Find("FallbackPortal").gameObject;
                        tr2.SetActive(true);
                        t.Find("Skeleton Altar").gameObject.SetActive(false);
                        if (GameProgressSaver.CheckGear("rock0") > 0) t.Find("Ominous Bump 2").gameObject.SetActive(true);
                    }
                    mods53.transform.Find("FallbackPortal/Trigger").GetComponent<ObjectActivator>().events.toActivateObjects = new GameObject[2];
                    mods53.transform.Find("FallbackPortal/Trigger").GetComponent<ObjectActivator>().events.toActivateObjects[0] = FindObjectEvenIfDisabled("Rotated");
                    mods53.transform.Find("FallbackPortal/Trigger").GetComponent<ObjectActivator>().events.toActivateObjects[1] = FindObjectEvenIfDisabled("Rotated", "6 - Dual Wield Arena (Sunken)");
                    FindObjectEvenIfDisabled("Rotated", "6 - Dual Wield Arena (Sunken)/6 Stuff/Hint 1").GetComponent<HudMessage>().message =
                        "<color=#40E7FF>ANCHOR</color>: " +
                        "<color=orange>DIRECT</color> hits <color=red>DONT</color> cause explosions.$Indirect hits will launch enemies.";
                    if (FindObjectEvenIfDisabled("Rotated", "6 - Dual Wield Arena (Sunken)/6 Stuff(Clone)") != null)
                        FindObjectEvenIfDisabled("Rotated", "6 - Dual Wield Arena (Sunken)/6 Stuff(Clone)/Hint 1").GetComponent<HudMessage>().message =
                            "<color=#40E7FF>ANCHOR</color>: " +
                            "<color=orange>DIRECT</color> hits <color=red>DONT</color> cause explosions.$Indirect hits will launch enemies.";

                    FindObjectEvenIfDisabled("Rotated", "6 - Dual Wield Arena (Sunken)/6 Stuff/Hint 2").GetComponent<HudMessage>().message =
                        "<color=#40E7FF>ANCHOR</color>: Direct hits on <color=orange>FALLING</color> enemies will cause an <color=orange>EXPLOSION</color>.";
                    if (FindObjectEvenIfDisabled("Rotated", "6 - Dual Wield Arena (Sunken)/6 Stuff(Clone)") != null)
                        FindObjectEvenIfDisabled("Rotated", "6 - Dual Wield Arena (Sunken)/6 Stuff(Clone)/Hint 2").GetComponent<HudMessage>().message =
                            "<color=#40E7FF>ANCHOR</color>: Direct hits on <color=orange>FALLING</color> enemies will cause an <color=orange>EXPLOSION</color>.";

                    FindObjectEvenIfDisabled("Rotated", "4 - Staircase (Sunken)/4 Stuff/Message").GetComponent<HudMessage>().message =
                        "Soldiers <color=orange>CANNOT</color> block the anchor while in the <color=orange>AIR</color>.$Throw the anchor <color=orange>NEAR</color> them to launch them.";
                    if (FindObjectEvenIfDisabled("Rotated", "4 - Staircase (Sunken)/4 Stuff(Clone)") != null)
                        FindObjectEvenIfDisabled("Rotated", "4 - Staircase (Sunken)/4 Stuff(Clone)/Message").GetComponent<HudMessage>().message =
                            "Soldiers <color=orange>CANNOT</color> block the anchor while in the <color=orange>AIR</color>.$Throw the anchor <color=orange>NEAR</color> them to launch them.";


                    break;
                case "Level 5-4":
                    List<GameObject> leviathans = new List<GameObject>();
                    if (FindObjectEvenIfDisabled("Surface", "Stuff/Boss/Leviathan") != null) leviathans.Add(FindObjectEvenIfDisabled("Surface", "Stuff/Boss/Leviathan"));
                    if (FindObjectEvenIfDisabled("Surface", "Stuff(Clone)/Boss/Leviathan") != null) leviathans.Add(FindObjectEvenIfDisabled("Surface", "Stuff(Clone)/Boss/Leviathan"));
                    foreach (GameObject leviathan in leviathans)
                    {
                        ///LeviathanHead/Leviathan_SplineHook_Basic/ArmR
                        //leviathan.transform.Find("LeviathanHead/Leviathan_SplineHook_Basic/ArmR").GetComponent<SkinnedMeshRenderer>().sharedMesh = FetchFromBundle<Mesh>("Enemies/Leviathan_HeadFix.fbx", true);
                        SkinnedMeshRenderer smr = leviathan.transform.Find("LeviathanHead/Leviathan_SplineHook_Basic/ArmR").GetComponent<SkinnedMeshRenderer>();
                        Material[] materials = new Material[] { smr.materials[0] };
                        Material[] smaterials = new Material[] { smr.sharedMaterials[0] };
                        smr.materials = materials;
                        smr.sharedMaterials = smaterials;
                        leviathan.transform.Find("LeviathanHead/Leviathan_SplineHook_Basic/Armature/Bone043/Bone001/WeakpointBone").gameObject.SetActive(false);
                        leviathan.transform.Find("LeviathanHead/Leviathan_SplineHook_Basic/Armature/Bone043/Bone001/Heart").gameObject.SetActive(false);
                        leviathan.transform.Find("LeviathanHead/Leviathan_SplineHook_Basic/Armature/Bone043/Bone001/Spot Light").gameObject.SetActive(false);
                    }
                    break;
                case "Level 6-1":
                    FindObjectEvenIfDisabled("GabrielVoice2").GetComponent<AudioSource>().volume = 0;
                    FindObjectEvenIfDisabled("GabrielVoice2").GetComponent<SubtitledAudioSource>().enabled = false;
                    FindObjectEvenIfDisabled("GabrielVoice1").GetComponent<AudioSource>().volume = 0;
                    FindObjectEvenIfDisabled("GabrielVoice1").GetComponent<SubtitledAudioSource>().enabled = false;
                    break;
                case "Level 7-1":
                    FindObjectEvenIfDisabled("MinotaurIntroMusic").GetComponent<AudioSource>().clip = FetchFromBundle<AudioClip>("Music/strayminotaur intro.ogg", true);
                    FindObjectEvenIfDisabled("MinotaurPhase1Music").GetComponent<AudioSource>().clip = FetchFromBundle<AudioClip>("Music/strayminotaur.ogg", true);
                    FindObjectEvenIfDisabled("MinotaurPhase2Music").GetComponent<AudioSource>().clip = FetchFromBundle<AudioClip>("Music/strayminotaur_2.ogg", true);
                    FindObjectEvenIfDisabled("MinotaurTeaseTease", "Audio Source").GetComponent<AudioSource>().clip = FetchFromBundle<AudioClip>("Enemies/Excav/AudioPapkin/Distant.ogg", true);
                    FindObjectEvenIfDisabled("MinotaurTeaseTease", "Audio Source").AddComponent<AudioDistortionFilter>().distortionLevel = 0.4f;
                    List<GameObject> stuff3s = new List<GameObject>();
                    stuff3s.Add(FindObjectEvenIfDisabled("Third Section/3 - Fight Segment", "3 Stuff"));
                    if (FindObjectEvenIfDisabled("Third Section/3 - Fight Segment", "3 Stuff(Clone)")) stuff3s.Add(FindObjectEvenIfDisabled("3 - Fight Segment", "3 Stuff(Clone)"));
                    foreach (GameObject stuff in stuff3s)
                    {
                        if (stuff != null)
                            if (stuff.transform.Find("MinotaurChase") != null)
                                if(stuff.transform.Find("MinotaurChase/Roar") != null)
                                    if(stuff.transform.Find("MinotaurChase/Roar").TryGetComponent<AudioSource>(out AudioSource src))
                                        src.clip = FetchFromBundle<GameObject>("Enemies/Excav/AudioPapkin/roar1.prefab", true).GetComponent<AudioSource>().clip;
                    }
                    FindObjectEvenIfDisabled("Second Section", "1 - Pillar Hall/1 Nonstuff/Minotaur Event/MinotaurActivate/Minotaur/Minotaur_Rigging02/Minotaur").gameObject.SetActive(false);
                    FindObjectEvenIfDisabled("Second Section", "1 - Pillar Hall/1 Nonstuff/Minotaur Event/MinotaurActivate/Minotaur/Minotaur_Rigging02/Minotaur_Staff").gameObject.SetActive(false);
                    FindObjectEvenIfDisabled("Second Section", "1 - Pillar Hall/1 Nonstuff/Minotaur Event/MinotaurActivate/Minotaur/Minotaur_Rigging02").GetComponent<Footsteps>().enabled = false;
                    FindObjectEvenIfDisabled("Second Section", "1 - Pillar Hall/1 Nonstuff/Minotaur Event/MinotaurActivate/Roar").GetComponent<AudioSource>().clip = FetchFromBundle<GameObject>("Enemies/Excav/AudioPapkin/roar2.prefab", true).GetComponent<AudioSource>().clip;
                    GameObject oldMinotaur = FindObjectEvenIfDisabled("Second Section", "1 - Pillar Hall/1 Nonstuff/Minotaur Event/MinotaurActivate/Minotaur/Minotaur_Rigging02");
                    GameObject newMinotaur = Instantiate(FetchFromBundle<GameObject>("Enemies/Excav/MinotaurChase Tease Variant.prefab", true));
                    newMinotaur.transform.position = oldMinotaur.transform.position;
                    newMinotaur.transform.rotation = oldMinotaur.transform.rotation;
                    newMinotaur.transform.parent = oldMinotaur.transform.parent;
                    break;
                case "CreditsMuseum2":
                    GameObject mods1 = Instantiate(FetchFromBundle<GameObject>("MapMods/Museum Mods.prefab", true));
                    foreach (GameObject obj in SceneManager.GetActiveScene().GetRootGameObjects())
                    {
                        if (obj.hideFlags != HideFlags.HideAndDontSave)
                        {
                            bool flag = true;
                            foreach (string str in excludeObjects)
                            {
                                if (obj.name.Contains(str)) { flag = false; break; }
                            }
                            if (flag)
                            {
                                obj.AddComponent<ForceDisable>();
                            }
                        }
                    }
                    break;
                case string a when ThisIsWhatYouFuckingGetForDataminingGreaterAngelTyrosYouPiecesOfFuckingShit.Contains(a):
                    if (a == "Level 6-2")
                    {
                        Instantiate(FetchFromBundle<GameObject>("1-1 Construction.prefab", true));
                    }

                    foreach (GameObject obj in SceneManager.GetActiveScene().GetRootGameObjects())
                    {
                        if (obj.hideFlags != HideFlags.HideAndDontSave && !obj.TryGetComponent<FinalRoom>(out FinalRoom fr))
                        {
                            bool flag = true;
                            foreach (string str in excludeObjects)
                            {
                                if (obj.name.Contains(str)) { flag = false; break; }
                            }
                            if (flag)
                            {
                                obj.AddComponent<ForceDisable>();
                            }
                        }
                    }
                    break;
            }
        }

        // Hide and seek champion. You can disable yourself all you want, I WILL find you.
        public static GameObject FindObjectEvenIfDisabled(string rootName, string objPath = null, int childNum = 0, bool useChildNum = false)
        {
            GameObject obj = null;
            GameObject[] objs = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
            bool gotRoot = false;
            foreach (GameObject obj1 in objs)
            {
                if (obj1.name == rootName)
                {
                    obj = obj1;
                    gotRoot = true;
                }
            }
            if (!gotRoot)
                goto returnObject;
            else
            {
                GameObject obj2 = obj;
                if (objPath != null)
                {
                    if (obj.transform.Find(objPath) != null)
                        obj2 = obj.transform.Find(objPath).gameObject;
                    else return null;
                    if (!useChildNum)
                    {
                        obj = obj2;
                    }
                }
                if (useChildNum)
                {
                    GameObject obj3 = obj2.transform.GetChild(childNum).gameObject;
                    obj = obj3;
                }
            }
        returnObject:
            return obj;
        }

        //   CD VARIABLES AND SUCH


        public static bool DisplayMenuPopup = false;

        // Phones home to ask 'am I out of date?' Like checking your hair in a window.
        public static IEnumerator CheckLatestVersionOnline()
        {
            UnityWebRequest infoReq = new UnityWebRequest("https://raw.githubusercontent.com/plonkiiiii/StraymodeData/main/data");
            infoReq.downloadHandler = new DownloadHandlerBuffer();

            yield return infoReq.SendWebRequest();

            if (infoReq.result != UnityWebRequest.Result.Success && infoReq.result != UnityWebRequest.Result.InProgress)
            {
                Log("Could not download plugin data", 3);
                infoReq.Dispose();
                GameObject txt = Instantiate(FetchFromBundle<GameObject>("Menu Popup/Straymode Version Check.prefab", true));
                txt.GetComponentInChildren<TextMeshProUGUI>().text = "<color=red>Could not get latest Straymode version data from GitHub. You may have an unstable or non-existant internet connection. \n[SMFUNCCHECK] The current mod version cannot be checked if it functions or not.";
            }
            else
            {
                string text = infoReq.downloadHandler.text;
                string msg = "";

                string rawServerVersion = text;
                rawServerVersion = rawServerVersion.Replace("f", "");
                rawServerVersion = rawServerVersion.Replace("r", "");
                rawServerVersion = rawServerVersion.Replace("n", "");
                rawServerVersion = rawServerVersion.Replace("\r", "");
                rawServerVersion = rawServerVersion.Replace("\n", "");

                int curVer = 0;
                int serVer = 0;

                string[] splits = ver.Split(".".ToCharArray()[0]);
                curVer = int.Parse(ver.Replace(".", ""));

                string[] splits1 = rawServerVersion.Split(".".ToCharArray()[0]);
                serVer = int.Parse(rawServerVersion.Replace(".", ""));

                bool flag = false;
                string upToDateText = "";
                string funcText = text.Contains("f") ? "" : "<color=red>Latest Straymode mod's latest version is non-functional. Please switch off the save slot.</color>";
                if (funcText != "")
                {
                    flag = true;
                }
                else
                {
                    switch (serVer)
                    {
                        case int a when a > curVer:
                            upToDateText = $"<color=red>Straymode mod is not up to date. Please update to version {rawServerVersion}.</color>";
                            flag = true;
                            break;
                    }
                }
                msg += upToDateText;
                if (funcText != "")
                {
                    msg += (upToDateText == "" ? "" : "\n") + funcText;
                }
                if (flag)
                {
                    GameObject txt = Instantiate(FetchFromBundle<GameObject>("Menu Popup/Straymode Version Check.prefab", true));
                    txt.GetComponentInChildren<TextMeshProUGUI>().text = msg;
                }
                Log($"[Straymode] Version check:\n--Client ver: {curVer}\n--Server ver: {serVer}");
            }
        }
        public static bool spawnedPopup = false;
        static Sprite dwsprite;
        // Is STRAYMODE on? (It's always on in our hearts.)
        public static void CheckSMEnabled(bool makePopupmakePopup = false)
        {
            if (dwsprite == null)
                dwsprite = Fetch<GameObject>("Assets/Prefabs/Levels/DualWieldPowerup.prefab").GetComponentInChildren<SpriteRenderer>().sprite;
            int save = MonoSingleton<PrefsManager>.Instance.GetInt("selectedSaveSlot", 0);
            if (MonoSingleton<PrefsManager>.Instance != null)
            {
                if (save == 1015064006 && !tcenabled)
                {
                    if (!tcenabled && Debugging)
                    {
                        Debug.Log("[Straymode] Disabled mod. :(");
                    }
                    tcenabled = true;
                    if (SceneHelper.CurrentScene == "Main Menu" & !spawnedPopup)
                    {
                        spawnedPopup = true;
                    }
                    else
                    {
                        spawnedPopup = false;
                    }
                }
                if (save != 1015064006 && tcenabled)
                {
                    if (tcenabled && Debugging)
                    {
                        Debug.Log("[Straymode] Enabled mod.");
                    }
                    tcenabled = false;
                    spawnedPopup = false;
                }
            }
        }
        static bool updatedMenu = false;

        public static void CheckVersion() => MainCode.Instance.StartCoroutine(CheckLatestVersionOnline());

        public GameObject superDashHud;

        // Every frame. Every. Single. Frame.
        public void Update()
        {
            if (!candoshit && SceneHelper.CurrentScene == "Main Menu" && SceneHelper.PendingScene != "Main Menu")
            {
                if (tcbundle != null)
                {
                    candoshit = true;

                    GameConsole.Console.Instance.RegisterCommand(new DebugLog());
                    GameConsole.Console.Instance.RegisterCommand(new RefreshCat());

                    GetWeapons();
                    Log("[Straymode] Got weapons");
                }
                else
                {

                }
            }

            if (candoshit && SceneHelper.CurrentScene == "Main Menu" && SceneHelper.PendingScene != "Main Menu")
            {
                if (DisplayMenuPopup)
                {
                    if (GameObject.Find("Straymode Menu Popup(Clone)") == null)
                        Instantiate(FetchFromBundle<GameObject>("Menu Popup/Straymode Menu Popup.prefab", true));
                    DisplayMenuPopup = false;
                }
                CheckSMEnabled(true);
                if (!tcenabled)
                {
                    updatedMenu = true;
                    if (GameObject.Find("Straymode Site Links(Clone)") == null)
                        Instantiate(FetchFromBundle<GameObject>("Menu Popup/Straymode Site Links.prefab", true));
                    return;
                }
                if (NewMovement.Instance)
                {
                    NewMovement.Instance.rb.velocity = new Vector3(0, -25, 0);
                }
                if (!updatedMenu)
                {
                    updatedMenu = true;

                    if (GameObject.Find("Straymode Site Links(Clone)") == null)
                        Instantiate(FetchFromBundle<GameObject>("Menu Popup/Straymode Site Links.prefab", true));
                }
            }
            if (!tcenabled) return;
            if (candoshit && SceneHelper.CurrentScene != "Main Menu" && SceneHelper.PendingScene != "Main Menu")
            {
                /*if (HookArm.Instance != null && !HookArm.Instance.equipped && SceneHelper.IsPlayingCustom && tcenabled)
                {
                    HookArm.Instance.equipped = true;
                    SendHudMessage("You can use the Whiplash in Custom Levels.");
                }*/
                //if (SceneHelper.CurrentScene == "Intermission1" && tcenabled) SceneHelper.LoadScene("Main Menu");
                if (!replaced)
                {
                    CheckSMEnabled(true);
                    replaced = true;
                }
                updatedMenu = false;
                DisplayMenuPopup = false;
                if (beam == null)
                {
                    beam = Instantiate(new GameObject(),
                        MonoSingleton<CameraController>.instance.transform.position,
                        MonoSingleton<CameraController>.instance.transform.rotation,
                        MonoSingleton<CameraController>.instance.transform);
                    bgbeam = beam.AddComponent<PlySCBeam>();
                }

                Vector2 movement = new Vector2();
                if (MonoSingleton<InputManager>.instance != null)
                {
                    movement = MonoSingleton<InputManager>.instance.InputSource.Move.ReadValue<Vector2>();
                }
                NewMovement nmov = MonoSingleton<NewMovement>.instance;
                Rigidbody rb = null;
                if (nmov != null)
                {
                    rb = nmov.rb;
                }

                if (nmov != null && rb != null && MonoSingleton<InputManager>.instance != null &&
                    MonoSingleton<FistControl>.instance != null && MonoSingleton<CameraController>.instance != null)
                {
                    if (beam == null)
                    {
                        beam = Instantiate(new GameObject(),
                            MonoSingleton<CameraController>.instance.transform.position,
                            MonoSingleton<CameraController>.instance.transform.rotation,
                            MonoSingleton<CameraController>.instance.transform);
                        bgbeam = beam.AddComponent<PlySCBeam>();
                        beam.AddComponent<PlayableStreetcleanerPatchID>();
                    }
                }

                if (Debugging)
                {
                }
            }

            if (NewMovement.Instance.boostCharge >= 200)
            {
                NewMovement.Instance.boostCharge = 200;
            }
        }
        public static void CheckSuperDash1Equipped() => CheckSuperDashEquipped(0);
        // Are you super? Let's check.
        public static void CheckSuperDashEquipped(int var = 0)
        {
            switch (var)
            {
                case 0:
                    if (GameProgressSaver.CheckGear("beam0") == 0) return;
                    int int1 = PrefsManager.Instance.GetInt("weapon.beam0", 0);
                    if (Instance.superDashHud == null && int1 != 0)
                    {
                        if (SuperDash.Instance != null) Destroy(SuperDash.Instance.gameObject);
                        Instance.superDashHud = new GameObject(typeof(SuperDash).FullName);//Instantiate(FetchFromBundle<GameObject>("Weapons/SuperDash Hud.prefab", true));
                        Instance.superDashHud.GetOrAddComponent<SuperDash>();
                    }
                    if(Instance.superDashHud != null && int1 == 0)
                    {
                        if(SuperDash.Instance != null) Destroy(SuperDash.Instance.gameObject);
                    }
                    break;
            }
        }

        public static Dictionary<string, Charge> charges = new Dictionary<string, Charge>(0);
        // Charge! (Battery, not cavalry.)
        [Serializable]
        public class Charge
        {
            public float amt;
            public float target;
            public float speed;
            public bool autoRegen;
            public bool resetToZero;
            public float resetTo;

            public Charge cannotAutoWithout;
            // Trust the process.
            public Charge(float amt, float target, float speed, bool autoRegen, bool resetToZero = false, float resetTo = -1)
            {
                this.amt = amt;
                this.target = target;
                this.speed = speed;
                this.autoRegen = autoRegen;
                this.resetToZero = resetToZero;
                this.resetTo = resetTo;
            }
            // Set it and forget it.
            public void SetTo(float percentage)
            {
                amt = Mathf.Lerp(0, target, percentage / 100);
            }

            // Set it to a value and slightly remember it.
            public void SetToValue(float val)
            {
                amt = val;
            }
            // Run, Forrest, run.
            public void Run()
            {
                if (cannotAutoWithout != null && cannotAutoWithout.GetPercentage() < 95f) return;
                if (autoRegen)
                    amt = Mathf.MoveTowards(amt, target, Time.deltaTime * speed);
            }
            // Math class finally paying off.
            public float GetPercentage()
            {
                return Mathf.Abs(amt / target) * 100;
            }

            // Have you tried turning it off and on again?
            public void Reset(bool noCooldown = false)
            {
                if (resetTo == -1)
                {
                    if (resetToZero && !noCooldown) SetTo(0);
                    else SetTo(100);
                }
                else
                {
                    SetToValue(resetTo);
                }
            }
        }
        public static List<BlackHole> curHoles = new List<BlackHole>();
        public static SwordDrill curSword;
        public static bool telefragging = false;
        public static List<int> boosters = new List<int>();
        static float changeScaleCd = 0;
        public static int rageCount;
        static AudioSource enSnd;

        public static float tfTimer;

        public static bool freezeAnchors;

        public static GameObject clockNoise;

        // Physics time. 50 times a second, the universe is recalculated just for you.
        public void FixedUpdate()
        {
            if (SceneHelper.CurrentScene == "Main Menu" || SceneHelper.PendingScene == "Main Menu")
                return;
            if (!tcenabled) return;
            WeaponCharges.Instance.rocketFrozen = freezeAnchors;
            if (charges.ContainsKey("anc1charge"))
            {
                if (freezeAnchors && charges["anc1charge"].target != 0)
                {
                    charges["anc1charge"].target = 0;
                    charges["anc1charge"].speed = 1;
                    if (NoWeaponCooldown.NoCooldown) charges["anc1charge"].amt = 6;
                    Instantiate(Fetch<GameObject>("Assets/Particles/SoundBubbles/RocketLauncherFreeze.prefab"));
                }
                if (!freezeAnchors && charges["anc1charge"].target == 0)
                {
                    charges["anc1charge"].target = 6;
                    charges["anc1charge"].speed = 1.5f;
                    Instantiate(Fetch<GameObject>("Assets/Particles/SoundBubbles/RocketLauncherUnfreeze.prefab"));
                }
                if (freezeAnchors && charges["anc1charge"].amt <= 0f && !NoWeaponCooldown.NoCooldown)
                {
                    freezeAnchors = false;
                }

                if (freezeAnchors)
                {
                    if (clockNoise == null)
                    {
                        clockNoise = Instantiate(Fetch<GameObject>("Assets/Particles/SoundBubbles/RocketLauncherTicker.prefab"));
                    }
                    else
                    {
                        clockNoise.GetComponent<AudioSource>().pitch = charges["anc1charge"].amt / 12f + 0.5f;
                    }
                }
                else
                {
                    if (clockNoise != null)
                    {
                        Destroy(clockNoise);
                    }
                }
            }
            tfTimer = Mathf.MoveTowards(tfTimer, 0, Time.deltaTime);
            if (telefragging && tfTimer <= 0)
            {
                telefragging = false;
            }
            if (enSnd == null && rageCount > 0)
            {
                enSnd = new GameObject().GetOrAddComponent<AudioSource>();
                enSnd.loop = true;
                enSnd.outputAudioMixerGroup = Addressables.LoadAssetAsync<AudioMixer>("AllAudio").WaitForCompletion().outputAudioMixerGroup;
                enSnd.clip = FetchFromBundle<AudioClip>("Sounds/RageSound.ogg", true);
                enSnd.volume = 0;
                enSnd.Play();
            }
            if (enSnd != null)
            {
                enSnd.pitch = 1;
                if (enSnd.volume < 0.5f)
                    enSnd.volume += Time.deltaTime * 2f;
                if (rageCount <= 0)
                {
                    Destroy(enSnd);
                    AudioSource snd = new GameObject().GetOrAddComponent<AudioSource>();
                    snd.outputAudioMixerGroup = Addressables.LoadAssetAsync<AudioMixer>("AllAudio").WaitForCompletion().outputAudioMixerGroup;
                    snd.clip = FetchFromBundle<AudioClip>("Sounds/RageEnd.ogg", true);
                    snd.Play();
                    snd.GetOrAddComponent<RemoveOnTime>().useAudioLength = true;
                }
            }
            foreach (KeyValuePair<string, Charge> charge in charges)
            {
                charge.Value.Run();
                if (NoWeaponCooldown.NoCooldown) charge.Value.SetTo(100);
            }

            NewMovement nmov = MonoSingleton<NewMovement>.instance;
            Rigidbody rb = null;
            if (nmov != null)
            {
                rb = nmov.rb;
            }

            if (nmov != null && rb != null && MonoSingleton<InputManager>.instance != null &&
                MonoSingleton<FistControl>.instance != null && MonoSingleton<CameraController>.instance != null)
            {
                /*if (nmov.gc.onGround && boosters.Count <= 0)
                {
                    nmov.walkSpeed = 650;
                }
                else
                {
                    nmov.walkSpeed = 750;
                }*/
                if (PrefsManager.Instance.GetInt("difficulty", 2) > 0)
                {
                    nmov.antiHp = overhealed ? Mathf.Clamp(100 - nmov.hp, 0, 100) : Mathf.Clamp(nmov.antiHp, 20, 80);
                    if (nmov.hp > 80 && !overhealed)
                    {
                        nmov.hp = 80;
                    }
                }
                else
                {
                    nmov.antiHp = 0;
                    if (nmov.hp > 160) nmov.hp = 160;
                    overhealed = true;
                }
                if (overhealed && nmov.hp <= 80)
                {
                    overhealed = false;
                }
                float target = 1;
                /*
                changeScaleCd -= Time.deltaTime;
                if (nmov.crouching || nmov.sliding || (FistControl.Instance != null && FistControl.Instance.shopping))
                    target = 1f;
                else
                    target = 1.3f;
                if (changeScaleCd <= 0 && nmov.transform.localScale != Vector3.one * target)
                {
                    nmov.transform.localScale = Vector3.one * target;
                    changeScaleCd = 0.1f;
                }
                */
            }
        }

        public static List<string> weaponNames = new List<string>
        {
            {
            "Revolver"
            },
            {
            "Shotgun"
            },
            {
            "Hammer"
            },
            {
            "Nailgun"
            },
            {
            "Railcannon"
            },
            {
            "Rocket Launcher"
            }
        };
        public static List<string> weaponShortNames = new List<string>
        {
            {
            "rev"
            },
            {
            "sho"
            },
            {
            "arm"
            },
            {
            "nai"
            },
            {
            "rai"
            },
            {
            "rock"
            }
        };

        // What's your name, weapon? ...It's a string. Neat.
        public static bool GetWeaponName(string name, bool shortname = false, bool lookForOverride = false)
        {
            if (!shortname)
            {

                foreach (string str in weaponNames)
                {
                    if (name.Contains(str))
                    {
                        return true;
                    }
                }

            }
            else
            {
                foreach (string str in weaponShortNames)
                {
                    if (name.Contains(str))
                    {
                        return true;
                    }
                }
            }
            if (name.Contains("Stray"))
            {
                return true;
            }
            return false;
        }

        // Blue, green or red? The real ULTRAKILL personality test.
        public static int GetWeaponVariation(int slot, string weaponName, bool strayGun = false, GameObject weapon = null)
        {
            int var = 1;
            if (!strayGun)
            {
                if (slot == 1)
                {
                    if (weaponName.Contains("Pierce"))
                    {
                        var = 1;
                    }
                    else if (weaponName.Contains("Ricochet"))
                    {
                        var = 2;
                    }
                    //else if (weaponName.Contains("Twirl"))
                    //{
                    //    var = 3;
                    //}
                }
                if (slot == 2)
                {
                    if (weaponName.Contains("Grenade"))
                    {
                        var = 1;
                    }
                    else if (weaponName.Contains("Pump"))
                    {
                        var = 2;
                    }
                    //else if (weaponName.Contains("Saw"))
                    //{
                    //    var = 3;
                    //}
                }
                if (slot == 3)
                {
                    if (weaponName.Contains("Magnet"))
                    {
                        var = 1;
                    }
                    else if (weaponName.Contains("Overheat"))
                    {
                        var = 2;
                    }
                    //else if (weaponName.Contains("Zapper"))
                    //{
                    //    var = 3;
                    //}
                }
                if (slot == 4)
                {
                    if (weaponName.Contains("Electric"))
                    {
                        var = 1;
                    }
                    else if (weaponName.Contains("Malicious"))
                    {
                        var = 2;
                    }
                    else if (weaponName.Contains("Harpoon"))
                    {
                        var = 3;
                    }
                }
            }
            else
            {
                if (slot == 1 && weapon.TryGetComponent<StrayGun>(out StrayGun sg))
                {
                    var = sg.variant;
                }
                if (slot == 2 && weapon.TryGetComponent<StrayLaserGun>(out StrayLaserGun slg))
                {
                    var = slg.variant;
                }
                if (slot == 3 && weapon.TryGetComponent<StraySword>(out StraySword swr))
                {
                    var = swr.variant;
                }
            }
            return var;
        }

        // Harmony patches, AKA politely duct-taping Hakita's code.
        [HarmonyPatch]
        public class Patches
        {
            // Mmmmmm. Let's not. The only correct response to most game code.
            [HarmonyPrefix, HarmonyPatch(typeof(Flammable), nameof(Flammable.Update))]
            public static void MmmmmmLetsNotDoThatBuddy(Flammable __instance)
            {
                if (tcenabled && !__instance.burning && __instance.fuel > 0)
                {
                    __instance.fuel -= Time.deltaTime;
                }
            }

            // Boing.
            [HarmonyPostfix, HarmonyPatch(typeof(Cannonball), nameof(Cannonball.Bounce))]
            public static void BouncePatch(Cannonball __instance)
            {
                if (!tcenabled) return;
                Vector3 dir = new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f)).normalized;
                __instance.rb.angularVelocity = dir * 5f;
                __instance.transform.GetChild(0).GetComponent<AudioSource>().pitch += 1;
            }
            // To infinity and beyond! (The beyond is a wall.)
            [HarmonyPostfix, HarmonyPatch(typeof(Cannonball), nameof(Cannonball.Launch))]
            public static void LaunchPatch(Cannonball __instance)
            {
                if (!tcenabled) return;
                __instance.rb.angularVelocity = Vector3.zero;
            }

            // I-frames: the closest thing V1 has to a nap.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(NewMovement), "GetHurt")]
            public static bool DashIFrames(NewMovement __instance, bool invincible, float scoreLossMultiplier = 1f, bool explosion = false, bool instablack = false, float hardDamageMultiplier = 0.35f, bool ignoreInvincibility = false)
            {
                if (!tcenabled) return true;
                if (ignoreInvincibility) return true;
                if (telefragging) return false;
                return true;
            }
            // New dual wield icon. The old one was fine but this one has DRIP.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(AlwaysLookAtCamera), "LateUpdate")]
            public static void ReplacedualWieldIcon(AlwaysLookAtCamera __instance)
            {
                if (!tcenabled) return;
                AlwaysLookAtCamera s = __instance;
                if (s.transform.TryGetComponent<SpriteRenderer>(out SpriteRenderer sr) && !s.transform.TryGetComponent<DualWieldNewIcon>(out DualWieldNewIcon d))
                {
                    if (sr.sprite != null)
                    {
                        if (sr.sprite.name == "dualwieldpowerup")
                        {
                            sr.sprite = FetchFromBundle<Sprite>("Textures/dualwieldpowerup.png", true);
                            s.gameObject.AddComponent<DualWieldNewIcon>();
                        }
                    }
                }
                else
                {
                    if (s.transform.childCount > 0)
                        if (s.transform.GetChild(0).TryGetComponent<SpriteRenderer>(out SpriteRenderer sr1) && !s.transform.GetChild(0).TryGetComponent<DualWieldNewIcon>(out DualWieldNewIcon d1))
                        {
                            if (sr1.sprite != null)
                            {
                                if (sr1.sprite.name == "dualwieldpowerup")
                                {
                                    sr1.sprite = FetchFromBundle<Sprite>("Textures/dualwieldpowerup.png", true);
                                    s.transform.GetChild(0).gameObject.AddComponent<DualWieldNewIcon>();
                                }
                            }
                        }
                }
            }
            // Fresh paint for the dual wield powerup.
            public class DualWieldNewIcon : MonoBehaviour { }

            // New difficulty just dropped: STRAYMODE. Somewhere between Violent and 'why'.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(DifficultyTitle), "Check")]
            public static bool addStrayModeToDifficulty(DifficultyTitle __instance)
            {
                if (!tcenabled) return true;
                DifficultyTitle s = __instance;
                int @int = MonoSingleton<PrefsManager>.Instance.GetInt("difficulty", 0);
                string text = "";
                if (s.lines)
                {
                    text += "-- ";
                }
                if (@int < 5)
                    text += "<color=yellow>STRAYMODE</color> ";
                switch (@int)
                {
                    case 0:
                        text += "HARMLESS";
                        break;
                    case 1:
                        text += "LENIENT";
                        break;
                    case 2:
                        text += "STANDARD";
                        break;
                    case 3:
                        text += "VIOLENT";
                        break;
                    case 4:
                        text += "BRUTAL";
                        break;
                    case 5:
                        text += "<color=yellow>STRAYMODE</color> MUST DIE";
                        break;
                }
                if (s.lines)
                {
                    text += " --";
                }
                if (!s.txt2)
                {
                    s.txt2 = s.GetComponent<TMP_Text>();
                }
                if (s.txt2)
                {
                    s.txt2.text = text;
                    return false;
                }
                return false;
            }
            // Level icons, now with 100% more Stray.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(LevelSelectPanel), "Setup")]
            public static void SetLevelIcons(LevelSelectPanel __instance)
            {
                if (!tcenabled) return;
                LevelSelectPanel s = __instance;
                bool flag = false;
                if (s.origSprite == null)
                {
                    s.origSprite = s.transform.Find("Image").GetComponent<Image>().sprite;
                }
                switch (s.origSprite.name)
                {
                    case "4-4 Clair de Soleil":
                        flag = true;
                        break;
                    case "2-4 Court of the Corpse King":
                        flag = true;
                        break;
                    case "1-4 Clair de Lune":
                        flag = true;
                        break;
                }
                if (flag)
                {
                    s.origSprite = FetchFromBundle<Sprite>($"MapMods/MapIcons/{s.origSprite.name}.png", true);
                }
            }

            // Menu reset. Back to square one. The square is the main menu.
            [HarmonyPostfix]
            [HarmonyPatch(typeof(SaveSlotMenu), "ReloadMenu")]
            [HarmonyPatch(typeof(SaveSlotMenu), "SelectSlot")]
            [HarmonyPatch(typeof(SaveSlotMenu), "ConfirmReload")]
            [HarmonyPatch(typeof(SaveSlotMenu), "ConfirmWipe")]
            [HarmonyPatch(typeof(SaveSlotMenu), "OnEnable")]
            static void ResetMenu()
            {
                updatedMenu = false;
                DisplayMenuPopup = false;
            }

            // Gabe would like a word about this save slot. THY END IS NOW (for the old save slot UI).
            [HarmonyPostfix]
            [HarmonyPatch(typeof(SaveSlotMenu), "OnEnable")]
            static void GabeSlotMaker(SaveSlotMenu __instance)
            {
                updatedMenu = false;
                DisplayMenuPopup = false;

                bool flag = false;

                for (int i = 0; i < __instance.slots.Length; i++)
                {
                    if (__instance.slots[i].slotNumberLabel.text == "STRAYMODE")
                    {
                        flag = true;
                    }
                }
                if (flag) return;
                SlotRowPanel newRow = GameObject.Instantiate(__instance.templateRow, __instance.templateRow.transform.parent);
                newRow.slotIndex = 1015064006;
                newRow.gameObject.SetActive(value: true);
                __instance.UpdateSlotState(newRow, GetSlot(1015064006));
                newRow.selectButton.onClick.AddListener(delegate
                {
                    __instance.SelectSlot(newRow.slotIndex);
                });
                newRow.deleteButton.onClick.AddListener(delegate
                {
                    __instance.ClearSlot(newRow.slotIndex);
                });

                newRow.slotNumberLabel.color = Color.yellow;
                newRow.slotNumberLabel.text = "STRAYMODE";

                List<SlotRowPanel> slots = new List<SlotRowPanel>();
                slots.AddRange(__instance.slots);
                slots.Add(newRow);
                __instance.slots = slots.ToArray();
            }

            // Footsteps. Stray has a different walk. Very sassy.
            [HarmonyPostfix]
            [HarmonyPatch(typeof(NewMovement), "Start")]
            private static void MovementSoundPatch(NewMovement __instance)
            {
                if (MonoSingleton<PrefsManager>.Instance.GetInt("selectedSaveSlot", 0) != 1015064006) return;
                //__instance.transform.localScale *= 1.3f;
                GameProgressMoneyAndGear generalProgress = GameProgressSaver.GetGeneralProgress();
                generalProgress.revalt = 0;
                //generalProgress.rev3 = 0;
                generalProgress.sho2 = 0;

                generalProgress.rev1 = 0;

                //generalProgress.nai2 = 0;
                //generalProgress.nai3 = 0;
                generalProgress.naialt = 0;

                //if (Debugging) generalProgress.beam0 = 0;
                generalProgress.beam1 = 0;
                generalProgress.beam2 = 0;
                generalProgress.beam3 = 0;

                //generalProgress.rai0 = 0;
                //generalProgress.rai1 = 0;
                generalProgress.rai3 = 0;

                //generalProgress.rock0 = 1;
                //generalProgress.rock1 = 0;
                generalProgress.rock2 = 0;
                generalProgress.rock3 = 0;
                //generalProgress.arm2 = 0;
                //generalProgress.arm3 = 0;

                GameProgressSaver.WriteFile(GameProgressSaver.generalProgressPath, generalProgress);


                switch (SceneHelper.CurrentScene)
                {
                    case "Level 0-S":
                        __instance.cc.cam.useOcclusionCulling = false;
                        break;
                    case "Level 1-4":
                        __instance.cc.cam.useOcclusionCulling = false;
                        break;
                    case "CreditsMuseum2":
                        __instance.cc.cam.useOcclusionCulling = false;
                        break;
                }

                __instance.transform.Find("Main Camera/HUD Camera/HUD/GunCanvas/StatsPanel/Filler/Panel (2)/Filler/Health Slider").GetComponent<Slider>()
                .maxValue = 80;
                __instance.transform.Find("Main Camera/HUD Camera/HUD/GunCanvas/StatsPanel/Filler/Panel (2)/Filler/AntiHealth Slider").GetComponent<Slider>()
                .minValue = 19;
                __instance.transform.Find("Main Camera/HUD Camera/HUD/GunCanvas/StatsPanel/Filler/Panel (2)/Filler/Supercharge Slider").GetComponent<Slider>()
                .minValue = 80;
                __instance.transform.Find("Main Camera/HUD Camera/HUD/GunCanvas/StatsPanel/Filler/Panel (2)/Filler/Supercharge Slider").GetComponent<Slider>()
                .maxValue = 160;
                __instance.transform.Find("Main Camera/HUD Camera/HUD/GunCanvas/StatsPanel/Filler/Panel (3)/Stamina Slider 3").gameObject.SetActive(false);
                __instance.transform.Find("Main Camera/HUD Camera/HUD/GunCanvas/StatsPanel/Filler/Panel (3)/Stamina Slider 2/Fill Area/Fill").GetComponent<Image>().sprite =
                    __instance.transform.Find("Main Camera/HUD Camera/HUD/GunCanvas/StatsPanel/Filler/Panel (3)/Stamina Slider 3/Fill Area/Fill").GetComponent<Image>().sprite;

                __instance.transform.Find("Main Camera/HUD Camera/HUD/GunCanvas/StatsPanel/Filler/Panel (3)/Stamina Slider 2/Fill Area/Fill/ReadyFlash").GetComponent<Image>().sprite =
                    __instance.transform.Find("Main Camera/HUD Camera/HUD/GunCanvas/StatsPanel/Filler/Panel (3)/Stamina Slider 3/Fill Area/Fill").GetComponent<Image>().sprite;

                __instance.transform.Find("Main Camera/HUD Camera/HUD/GunCanvas/StatsPanel/Filler/Panel (3)/Stamina Slider 2/Background").GetComponent<Image>().sprite =
                    __instance.transform.Find("Main Camera/HUD Camera/HUD/GunCanvas/StatsPanel/Filler/Panel (3)/Stamina Slider 3/Fill Area/Fill").GetComponent<Image>().sprite;

                __instance.transform.Find("Main Camera/HUD Camera/HUD/GunCanvas/StatsPanel/Filler/Panel (3)/Stamina Slider 2/Fill Area/Fill").GetComponent<Image>().pixelsPerUnitMultiplier = 5.4f;
                __instance.transform.Find("Main Camera/HUD Camera/HUD/GunCanvas/StatsPanel/Filler/Panel (3)/Stamina Slider 2/Fill Area/Fill").GetComponent<Image>().type = Image.Type.Sliced;
                __instance.transform.Find("Main Camera/HUD Camera/HUD/GunCanvas/StatsPanel/Filler/Panel (3)/Stamina Slider 2/Fill Area/Fill").GetComponent<Image>().fillCenter = true;

                __instance.transform.Find("Main Camera/HUD Camera/HUD/GunCanvas/StatsPanel/Filler/Panel (3)").localPosition = new Vector3(46.6357f, -18f, 0f);
                __instance.transform.Find("Main Camera/HUD Camera/HUD/GunCanvas/StatsPanel/Filler/Panel (3)").localScale = new Vector3(1.5f, 1f, 1f);
                __instance.transform.Find("Main Camera/HUD Camera/HUD/GunCanvas/StatsPanel/Filler/Panel (3)").GetComponent<Image>().enabled = false;

                __instance.transform.Find("Main Camera/HUD Camera/HUD/GunCanvas/StatsPanel/RailcannonChargePanel/Panel").GetComponent<Image>().sprite = FetchFromBundle<Sprite>("Textures/UI/lightningboltbigvector.png", true);
                __instance.transform.Find("Main Camera/HUD Camera/HUD/GunCanvas/StatsPanel/RailcannonChargePanel/Panel (2)").GetComponent<Image>().sprite = FetchFromBundle<Sprite>("Textures/UI/lightningboltbigvector.png", true);

                ReplaceLevels();
                CheckSuperDashEquipped();
            }

            // Health bar go up, health bar go down.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(HealthBar), "Update")]
            static bool HealthBarUpdate(HealthBar __instance)
            {
                if (!tcenabled) return true;
                if (!__instance.nmov) return true;
                if (__instance.hp < (float)__instance.nmov.hp)
                {
                    __instance.hp = Mathf.MoveTowards(__instance.hp, (float)__instance.nmov.hp, Time.deltaTime * (((float)__instance.nmov.hp - __instance.hp) * 5f + 5f));
                }
                else if (__instance.hp > (float)__instance.nmov.hp)
                {
                    __instance.hp = (float)__instance.nmov.hp;
                }
                if (__instance.hpSliders.Length != 0)
                {
                    foreach (Slider slider in __instance.hpSliders)
                    {
                        if (slider.value != __instance.hp)
                        {
                            slider.value = __instance.hp;
                        }
                    }
                }
                if (__instance.afterImageSliders != null)
                {
                    foreach (Slider slider2 in __instance.afterImageSliders)
                    {
                        if (slider2.value < __instance.hp)
                        {
                            slider2.value = __instance.hp;
                        }
                        else if (slider2.value > __instance.hp)
                        {
                            slider2.value = Mathf.MoveTowards(slider2.value, __instance.hp, Time.deltaTime * ((slider2.value - __instance.hp) * 5f + 5f));
                        }
                    }
                }
                if (__instance.antiHpSlider != null)
                {
                    if (__instance.antiHpSlider.value != __instance.nmov.antiHp)
                    {
                        __instance.antiHpSlider.value = Mathf.MoveTowards(__instance.antiHpSlider.value, __instance.nmov.antiHp, Time.deltaTime * (Mathf.Abs(__instance.antiHpSlider.value - __instance.nmov.antiHp) * 5f + 5f));
                    }
                    if (__instance.antiHpSliderFill != null)
                    {
                        __instance.antiHpSliderFill.enabled = (__instance.antiHpSlider.value > 0f);
                    }
                }
                if (__instance.hpText != null)
                {
                    if (!__instance.antiHpText)
                    {
                        if (__instance.lastHP != __instance.hp)
                        {
                            __instance.hpText.text = __instance.hp.ToString("F0");
                            __instance.lastHP = __instance.hp;
                        }
                        if (__instance.changeTextColor)
                        {
                            if (__instance.hp <= 30f)
                            {
                                __instance.hpText.color = Color.red;
                                return false;
                            }
                            if (__instance.hp <= 50f && __instance.yellowColor)
                            {
                                __instance.hpText.color = Color.yellow;
                                return false;
                            }
                            __instance.hpText.color = __instance.normalTextColor;
                            return false;
                        }
                        else if (__instance.normalTextColor == Color.white)
                        {
                            if (__instance.hp <= 40f)
                            {
                                __instance.hpText.color = Color.red;
                                return false;
                            }
                            __instance.hpText.color = __instance.colorBlindSettings.GetHudColor(HudColorType.healthText);
                            return false;
                        }
                    }
                    else
                    {
                        if (__instance.difficulty == 0)
                        {
                            __instance.hpText.text = "/160";
                            return false;
                        }
                        __instance.antiHp = Mathf.MoveTowards(__instance.antiHp, __instance.nmov.antiHp, Time.deltaTime * (Mathf.Abs(__instance.antiHp - __instance.nmov.antiHp) * 5f + 5f));
                        __instance.antiHp = Mathf.Clamp(__instance.antiHp, 20, 80);
                        float num = 100 - __instance.antiHp;
                        if (__instance.lastAntiHP != num)
                        {
                            __instance.hpText.text = "/" + num.ToString("F0");
                            __instance.lastAntiHP = num;
                        }
                    }
                }
                return false;
            }

            // Parry this, you filthy casual.
            [HarmonyPostfix]
            [HarmonyPatch(typeof(Punch), "ParryProjectile")]
            private static void CustomParries(Punch __instance, Projectile proj)
            {
                if (proj.TryGetComponent<CustomParryProjectile>(out CustomParryProjectile cp))
                {
                    cp.GetParried();
                }
            }

            // Pickups were broken. Now they're less broken. Progress!
            [HarmonyPrefix]
            [HarmonyPatch(typeof(WeaponPickUp), "GotActivated")]
            public static void FixPickups(WeaponPickUp __instance)
            {
                if (!tcenabled) return;
                GameObject[] wep = null;
                GameObject weapon = null;
                if (__instance.weapon != null)
                    switch (__instance.weapon.name)
                    {
                        case string a when a.Contains("Shotgun") && !a.Contains("ShotgunWeapon"):
                            switch (__instance.weapon.name.Replace("Shotgun ", ""))
                            {
                                case string a1 when a1.Contains("Grenade"):
                                    wep = GetWeapon("LaserCore");
                                    break;
                                case string a1 when a1.Contains("Pump"):
                                    wep = GetWeapon("LaserOC");
                                    break;
                            }
                            break;
                        case string a when a.Contains("Nailgun"):
                            switch (__instance.weapon.name.Replace("Nailgun ", ""))
                            {
                                case string a1 when a1.Contains("Magnet"):
                                    wep = GetWeapon("SwordC");
                                    break;
                                case string a1 when a1.Contains("Overheat"):
                                    wep = GetWeapon("SwordT");
                                    break;
                            }
                            break;
                        case string a when a.Contains("ShotgunWeapon"):
                            wep = GetWeapon("VDC");
                            break;
                        case string a when a.Contains("Railcannon"):
                            switch (__instance.weapon.name.Replace("Railcannon ", ""))
                            {
                                case string a1 when a1.Contains("Electric"):
                                    wep = GetWeapon("VDC");
                                    break;
                                case string a1 when a1.Contains("Malicious"):
                                    wep = GetWeapon("MDC");
                                    break;
                            }
                            break;
                        case string a when a.Contains("Revolver") && SceneHelper.CurrentScene != "Level 0-1":
                            switch (__instance.weapon.name.Replace("Revolver ", ""))
                            {
                                case string a1 when a1.Contains("Pierce"):
                                    wep = GetWeapon("ArmPierce");
                                    break;
                                case string a1 when a1.Contains("Ricochet"):
                                    wep = GetWeapon("ArmMarks");
                                    break;
                            }
                            break;
                    }
                if (wep != null)
                {
                    switch (__instance.weapon.name.Contains("Alter"))
                    {
                        case true:
                            weapon = wep[1];
                            break;
                        case false:
                            weapon = wep[0];
                            break;
                    }
                    if (weapon != null)
                        __instance.weapon = weapon;
                }
            }

            // Too much health is a real problem. Nobody believes you when you say it, though.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(Bonus), "OnTriggerEnter")]
            public static bool FixOverheal(Bonus __instance, Collider other)
            {
                if (!tcenabled) return true;
                if (other.gameObject.CompareTag("Player") && !__instance.activated)
                {
                    if (!__instance.ghost)
                    {
                        __instance.activated = true;
                        MonoSingleton<TimeController>.Instance.ParryFlash();
                        StyleHUD instance = MonoSingleton<StyleHUD>.Instance;
                        StatsManager instance2 = MonoSingleton<StatsManager>.Instance;
                        Instantiate<GameObject>(__instance.breakEffect, __instance.transform.position, Quaternion.identity);
                        instance.AddPoints(0, "ultrakill.secret", null, null, -1, "", "");
                        instance2.secrets++;
                        instance2.SecretFound(__instance.secretNumber);
                        Destroy(__instance.gameObject);
                    }
                    else
                    {
                        if (__instance.tutorial)
                        {
                            MonoSingleton<TimeController>.Instance.ParryFlash();
                        }
                        Instantiate<GameObject>(__instance.breakEffect, __instance.transform.position, Quaternion.identity);
                        Destroy(__instance.gameObject);
                    }
                    if (__instance.superCharge)
                    {
                        if (MonoSingleton<PlayerTracker>.Instance.playerType == PlayerType.FPS)
                        {
                            //MonoSingleton<NewMovement>.Instance.SuperCharge();
                            overhealed = true;
                            MonoSingleton<NewMovement>.Instance.hp = 160;
                        }
                        else
                        {
                            MonoSingleton<PlatformerMovement>.Instance.AddExtraHit(2);
                        }
                        if (!MonoSingleton<PrefsManager>.Instance.GetBool("hideSuperChargePopup", false))
                        {
                            MonoSingleton<PrefsManager>.Instance.SetBool("hideSuperChargePopup", true);
                            MonoSingleton<HudMessageReceiver>.Instance.SendHudMessage("<color=red>RED SOUL ORBS</color> give <color=green>200 HEALTH</color>. \nOverheal cannot be regained with blood.", "", "", 1, false);
                        }
                    }
                    else if (MonoSingleton<PlayerTracker>.Instance.playerType == PlayerType.Platformer)
                    {
                        MonoSingleton<PlatformerMovement>.Instance.AddExtraHit(1);
                    }
                }
                return false;
            }

            // Hostile takeover of the weapon department.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(GunSetter), "ResetWeapons")]
            public static bool WeaponOverride(GunSetter __instance, bool firstTime = false)
            {
                if (!tcenabled) return true;
                if (__instance.gunc == null)
                {
                    __instance.gunc = __instance.GetComponent<GunControl>();
                }
                int b = 5;
                for (int i = 0; i < Mathf.Min(__instance.gunc.slots.Count, b); i++)
                {
                    List<GameObject> list = __instance.gunc.slots[i];
                    foreach (GameObject obj in list)
                    {
                        Destroy(obj);
                    }
                    list.Clear();
                }
                List<int> list2 = __instance.CheckWeaponOrder("rev");
                for (int j = 1; j < 5; j++)
                {
                    switch (list2.IndexOf(j))
                    {
                        case 0:
                            __instance.CheckWeapon("rev0", __instance.gunc.slot1, GetWeapon("ArmPierce"));
                            break;
                        case 2:
                            __instance.CheckWeapon("rev2", __instance.gunc.slot1, GetWeapon("ArmMarks"));
                            break;
                        case 1:
                            __instance.CheckWeapon("rev1", __instance.gunc.slot1, GetWeapon("Arm3"));
                            break;
                    }
                }
                list2 = __instance.CheckWeaponOrder("sho");
                for (int k = 1; k < 5; k++)
                {
                    switch (list2.IndexOf(k))
                    {
                        case 0:
                            __instance.CheckWeapon("sho0", __instance.gunc.slot2, GetWeapon("LaserCore"));
                            break;
                        case 1:
                            __instance.CheckWeapon("sho1", __instance.gunc.slot2, GetWeapon("LaserOC"));
                            break;
                        case 2:
                            __instance.CheckWeapon("sho2", __instance.gunc.slot2, GetWeapon("Laser3"));
                            break;
                    }
                }
                list2 = __instance.CheckWeaponOrder("nai");
                for (int l = 1; l < 5; l++)
                {
                    switch (list2.IndexOf(l))
                    {
                        case 0:
                            __instance.CheckWeapon("nai0", __instance.gunc.slot3, GetWeapon("SwordC"));
                            break;
                        case 1:
                            __instance.CheckWeapon("nai1", __instance.gunc.slot3, GetWeapon("SwordT"));
                            break;
                        case 2:
                            __instance.CheckWeapon("nai2", __instance.gunc.slot3, GetWeapon("Sword3"));
                            break;
                    }
                }
                list2 = __instance.CheckWeaponOrder("rai");
                for (int m = 1; m < 5; m++)
                {
                    switch (list2.IndexOf(m))
                    {
                        case 0:
                            __instance.CheckWeapon("rai0", __instance.gunc.slot4, GetWeapon("VDC"));
                            break;
                        case 1:
                            __instance.CheckWeapon("rai1", __instance.gunc.slot4, GetWeapon("DC3"));
                            break;
                        case 2:
                            __instance.CheckWeapon("rai2", __instance.gunc.slot4, GetWeapon("MDC"));
                            break;
                    }
                }
                list2 = __instance.CheckWeaponOrder("rock");
                for (int n = 1; n < 5; n++)
                {
                    switch (list2.IndexOf(n))
                    {
                        case 0:
                            __instance.CheckWeapon("rock0", __instance.gunc.slot5, GetWeapon("Anch"));
                            break;
                        case 1:
                            __instance.CheckWeapon("rock1", __instance.gunc.slot5, GetWeapon("Anch2"));
                            break;
                        case 2:
                            __instance.CheckWeapon("rock2", __instance.gunc.slot5, __instance.rocketRed.ToAssets());
                            break;
                    }
                }
                __instance.gunc.UpdateWeaponList(firstTime);
                if (__instance.gunc.currentWeapon == null && __instance.gunc.transform.childCount > 0 && !FistControl.Instance.shopping)
                {
                    __instance.gunc.ForceWeapon(__instance.gunc.transform.GetChild(0).gameObject);
                    __instance.gunc.UpdateWeaponIcon(false);
                }
                return false;
            }

            // Freshness was null. Like the milk in my fridge.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(StyleHUD), "Update")]
            public static void NullFreshnessFix(StyleHUD __instance)
            {
                if (!tcenabled) return;
                Dictionary<GameObject, float> dict = new Dictionary<GameObject, float>();
                foreach (KeyValuePair<GameObject, float> pair in __instance.weaponFreshness)
                {
                    if (pair.Key == null) dict.Add(pair.Key, pair.Value);
                }
                foreach (KeyValuePair<GameObject, float> pair in dict)
                {
                    __instance.weaponFreshness.Remove(pair.Key);
                }
            }

            // WeaponOverride, but this time it's personal.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(GunSetter), "ForceWeapon")]
            public static bool ForceWeaponOverride(GunSetter __instance, string weaponName)
            {
                if (!tcenabled)
                    return true;
                if (__instance.gunc == null)
                {
                    __instance.gunc = __instance.GetComponent<GunControl>();
                }
                int num = 0;
                if (MonoSingleton<PrefsManager>.Instance.GetInt("weapon." + weaponName, 0) == 2)
                {
                    num = 1;
                }
                switch (weaponName)
                {
                    case "rev0":
                        __instance.gunc.ForceWeapon(GetWeapon("ArmPierce")[num]);
                        break;
                    case "rev2":
                        __instance.gunc.ForceWeapon(GetWeapon("ArmMarks")[num]);
                        break;
                    case "rev1":
                        __instance.gunc.ForceWeapon(__instance.revolverTwirl[num].ToAsset());
                        break;
                    case "sho0":
                        __instance.gunc.ForceWeapon(GetWeapon("LaserCore")[num]);
                        break;
                    case "sho1":
                        __instance.gunc.ForceWeapon(GetWeapon("LaserOC")[num]);
                        break;
                    case "sho2":
                        __instance.gunc.ForceWeapon(__instance.shotgunRed[num].ToAsset());
                        break;
                    case "nai0":
                        __instance.gunc.ForceWeapon(GetWeapon("SwordC")[num]);
                        break;
                    case "nai1":
                        __instance.gunc.ForceWeapon(GetWeapon("SwordT")[num]);
                        break;
                    case "nai2":
                        __instance.gunc.ForceWeapon(GetWeapon("Sword3")[num]);
                        break;
                    case "rai0":
                        __instance.gunc.ForceWeapon(GetWeapon("VDC")[num]);
                        break;
                    case "rai1":
                        __instance.gunc.ForceWeapon(GetWeapon("DC3")[num]);
                        break;
                    case "rai2":
                        __instance.gunc.ForceWeapon(GetWeapon("MDC")[num]);
                        break;
                    case "rock0":
                        __instance.gunc.ForceWeapon(GetWeapon("Anch")[num]);
                        break;
                    case "rock1":
                        __instance.gunc.ForceWeapon(GetWeapon("Anch2")[num]);
                        break;
                    case "rock2":
                        __instance.gunc.ForceWeapon(__instance.rocketRed[num].ToAsset());
                        break;
                }
                return false;
            }

            // The Revolver Anomaly: sounds like a Bond film, is actually a bug.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(ShopZone), "TurnOff")]
            public static void FixRevolverAnomaly()
            {
                if (tcenabled && GunSetter.Instance)
                    GunSetter.Instance.ResetWeapons();
            }

            // Fists, reset. Knuckles cracked. Ready.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(FistControl), "ResetFists")]
            public static bool resetFistsPatch(FistControl __instance)
            {
                if (!tcenabled) return true;
                if (__instance.spawnedArms.Count > 0)
                {
                    for (int i = 0; i < __instance.spawnedArms.Count; i++)
                    {
                        Destroy(__instance.spawnedArms[i]);
                    }
                    __instance.spawnedArms.Clear();
                    __instance.spawnedArmNums.Clear();
                }
                if ((MonoSingleton<PrefsManager>.Instance.GetInt("weapon.arm0", 1) == 1 && (__instance.forcedLoadout == null || __instance.forcedLoadout.arm.blueVariant == VariantOption.IfEquipped)) || (__instance.forcedLoadout != null && __instance.forcedLoadout.arm.blueVariant == VariantOption.ForceOn))
                {
                    GameObject item = Instantiate<GameObject>(bluearm, __instance.transform);
                    __instance.spawnedArms.Add(item);
                    __instance.spawnedArmNums.Add(0);
                }
                __instance.CheckFist("arm1");
                __instance.CheckFist("arm2");
                __instance.CheckFist("arm3");
                if (__instance.spawnedArms.Count <= 1 || !MonoSingleton<PrefsManager>.Instance.GetBool("armIcons", false))
                {
                    GameObject[] array = __instance.fistPanels;
                    for (int j = 0; j < array.Length; j++)
                    {
                        array[j].SetActive(false);
                    }
                }
                else
                {
                    GameObject[] array = __instance.fistPanels;
                    for (int j = 0; j < array.Length; j++)
                    {
                        array[j].SetActive(true);
                    }
                }
                __instance.ForceArm(__instance.currentVarNum, false);
                __instance.UpdateFistIcon();
                return false;
            }
            // Checking for fists. Yep, still two.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(FistControl), "CheckFist")]
            public static bool checkFistsPatch(FistControl __instance, string name)
            {
                if (!tcenabled) return true;
                if (__instance.forcedLoadout != null)
                {
                    switch (name)
                    {
                        case "arm2":
                            if (__instance.forcedLoadout.arm.greenVariant == VariantOption.ForceOn)
                            {
                                MonoSingleton<HookArm>.Instance.equipped = true;
                                return false;
                            }
                            if (__instance.forcedLoadout.arm.greenVariant == VariantOption.ForceOff)
                            {
                                return false;
                            }
                            break;
                        case "arm1":
                            if (__instance.forcedLoadout.arm.redVariant == VariantOption.ForceOn)
                            {
                                __instance.spawnedArmNums.Add(1);
                                GameObject gameObject = Instantiate<GameObject>(redarm, __instance.transform);
                                gameObject.AddComponent<StraymodeWeaponID>();
                                __instance.spawnedArms.Add(gameObject);
                                return false;
                            }
                            if (__instance.forcedLoadout.arm.redVariant == VariantOption.ForceOff)
                            {
                                return false;
                            }
                            break;
                    }
                }
                if (MonoSingleton<PrefsManager>.Instance.GetInt("weapon." + name, 1) == 1 && GameProgressSaver.CheckGear(name) == 1)
                {
                    GameObject gameObject = null;
                    switch (name)
                    {
                        case "arm1":
                            gameObject = Instantiate<GameObject>(redarm, __instance.transform);
                            gameObject.AddComponent<StraymodeWeaponID>();
                            __instance.spawnedArmNums.Add(1);
                            break;
                        case "arm2":
                            MonoSingleton<HookArm>.Instance.equipped = true;
                            break;
                        case "arm3":
                            gameObject = Instantiate<GameObject>(__instance.goldArm.ToAsset(), __instance.transform);
                            __instance.spawnedArmNums.Add(3);
                            break;
                    }
                    if (gameObject != null)
                    {
                        __instance.spawnedArms.Add(gameObject);
                    }
                }
                return false;
            }

            // Encore! Encore! (Unlocked for free, don't tell anyone.)
            [HarmonyPrefix]
            [HarmonyPatch(typeof(MenuActSelect), nameof(MenuActSelect.OnEnable))]
            public static void UnlockEncores(MenuActSelect __instance)
            {
                if (!tcenabled) return;
                if (__instance.transform.name == "Act II" && SceneHelper.CurrentScene == "Main Menu")
                {
                    __instance.requiredLevels = 14;
                }
                if (__instance.transform.name == "Act III")
                {
                    __instance.forceOff = true;
                }
                if (!__instance.transform.name.ToLower().Contains("encore")) return;
                __instance.requiredLevels = 20;
            }

            // HERESY DETECTED. Purging. For the Emperor. Wrong game, same energy.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(LayerSelect), "Awake")]
            public static void RemoveHeresy(LayerSelect __instance)
            {
                if (!tcenabled) return;
                if (__instance.transform.name == "Layer 6 Heresy" && SceneHelper.CurrentScene == "Main Menu")
                {
                    __instance.transform.Find("Level Row/1-2 Panel").gameObject.SetActive(false);
                    if (__instance.childLeaderboards != null && __instance.childLeaderboards.Length > 0)
                        __instance.childLeaderboards = new LevelSelectLeaderboard[] { __instance.childLeaderboards[0] };
                    __instance.levelAmount = 1;
                }
            }

            [HarmonyPrefix]
            [HarmonyPatch(typeof(LeaderboardController), nameof(LeaderboardController.SubmitLevelScore))]
            [HarmonyPatch(typeof(LeaderboardController), nameof(LeaderboardController.SubmitCyberGrindScore))]
            static bool DisableLeaderboardSubmissions() => false;

            [HarmonyPostfix]
            [HarmonyPatch(typeof(NewMovement), "Respawn")]
            //[HarmonyPatch(typeof(WeaponCharges), "MaxCharges")]
            // Resets weapon stuff. 'Stuff' is a technical term.
            public static void ResetWeaponsStuff()
            {
                if (!tcenabled) return;
                ResetAllAmmos(true, true);
            }
            [HarmonyPostfix]
            //[HarmonyPatch(typeof(NewMovement), "Respawn")]
            // ResetWeaponsStuff 2: Electric Boogaloo.
            [HarmonyPatch(typeof(WeaponCharges), "MaxCharges")]
            public static void ResetWeaponsStuff2()
            {
                if (!tcenabled) return;
                ResetAllAmmos(false, false);
            }

            // Ammos. Plural of ammo. The English language trembles.
            public static void ResetAllAmmos(bool ResetWeaponsToo = true, bool resetShoCharge = false)
            {
                if (charges.ContainsKey("anc1charge") && !NoWeaponCooldown.NoCooldown)
                {
                    charges["anc1charge"].amt = 6;
                    freezeAnchors = false;
                }
                foreach (KeyValuePair<string, Charge> chr in charges)
                {
                    chr.Value.Reset(NoWeaponCooldown.NoCooldown);
                }
                if (ResetWeaponsToo)
                {
                    foreach (StrayGun gun in armguns)
                    {
                        gun.Reset();
                    }
                    foreach (StrayLaserGun gun in laserguns)
                    {
                        gun.Reset();
                    }
                    foreach (Anchor gun in anchors)
                    {
                        gun.Reset();
                    }
                    foreach (StraySickles gun in sickles)
                    {
                        gun.Reset();
                    }
                    if (FindObjectsOfType<Anchor_PhysicsSim>() != null)
                    {
                        foreach (Anchor_PhysicsSim anch in FindObjectsOfType<Anchor_PhysicsSim>())
                            anch.Pull();
                    }
                }
            }

            // The 0-1 Thing. We don't talk about the 0-1 Thing.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(PlayerActivator), "OnTriggerEnter")]
            public static void Skip01Thing(PlayerActivator __instance, Collider other)
            {
                if (!tcenabled) return;
                if (other.gameObject.CompareTag("Player"))
                {
                    if (SceneHelper.CurrentScene == "Level 0-1" && !__instance.activated && canTeleportPlayer)
                    {
                        NewMovement.instance.transform.position = new Vector3(40, 0, 380);
                        canTeleportPlayer = false;
                    }
                    if (SceneHelper.CurrentScene == "Tutorial" && !__instance.activated)
                    {
                        PrefsManager.instance.SetInt("ShoUseTut", 0);
                    }
                    if (SceneHelper.CurrentScene == "Level 4-1" && !__instance.activated)
                    {
                        PrefsManager.instance.SetInt("DualRageTut", 0);
                    }
                }
            }

            // Click. Fixed. Click. Still fixed? Nice.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(RevolverAnimationReceiver), "Click")]
            public static bool ClickFix(RevolverAnimationReceiver __instance)
            {
                if (!tcenabled) return true;
                if (__instance.TryGetComponent<StraymodeWeaponID>(out StraymodeWeaponID id))
                {
                    if (__instance.click)
                    {
                        GameObject click = Instantiate<GameObject>(__instance.click);
                        click.GetComponent<AudioSource>().pitch += UnityEngine.Random.Range(-0.075f, 0.075f);
                    }
                    return false;
                }
                return true;
            }

            // Adds weapon scripts. Hands out weapons like candy at Halloween.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(GunControl), "ForceWeapon")]
            public static bool WeaponScriptsAdder(GunControl __instance, GameObject weapon, bool setActive = true)
            {
                if (!tcenabled)
                    return true;
                new List<GameObject>();
                foreach (List<GameObject> list in __instance.slots)
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        if (list[i].name == weapon.name + "(Clone)" || list[i].name == weapon.name)
                        {
                            if (__instance.currentWeapon != null)
                            {
                                __instance.currentWeapon.SetActive(false);
                            }
                            __instance.currentSlotIndex = __instance.slots.IndexOf(list) + 1;
                            __instance.currentVariationIndex = i;
                            __instance.RetainVariation(__instance.currentSlotIndex - 1, __instance.currentVariationIndex);
                            __instance.currentWeapon = list[__instance.currentVariationIndex];
                            if (setActive)
                            {
                                __instance.currentWeapon.SetActive(true);
                            }
                            __instance.aud.Play();
                            break;
                        }
                    }
                }
                return false;
            }
            // And this is the 1-1 Thing. Every level gets a Thing.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(CoinActivated), "OnTriggerEnter")]
            public static void Fix11Thing(CoinActivated __instance, Collider other)
            {
                if (tcenabled)
                {
                    if (other.transform.name.Contains("Coin") && other.TryGetComponent<ItemIdentifier>(out ItemIdentifier iid))
                    {
                        __instance.events.Invoke("");
                        other.gameObject.SetActive(false);
                        __instance.GetComponent<Collider>().enabled = false;
                    }
                }
            }
        }

        // The shop terminal gets a makeover. Same prices, new vibes.
        [HarmonyPatch]
        public class TerminalPatches
        {
            // New icon, new description, same old violence.
            public static void ReplaceWeaponIconAndDesc(Transform t, string name, string desc, WeaponDescriptor icon, int var, float newFontSize = -1)
            {
                TextMeshProUGUI nameText = t.GetChild(2).GetComponent<TextMeshProUGUI>();
                Transform thing = t.GetChild(1);
                Transform varInfoHolder = t.parent.parent.parent;

                /*
                MAKE SURE TO PUT ALL OF THE STUFF FROM ChangeWeaponDescriptions(VariationInfo __instance)
                INTO HERE SO YOU CAN EASILY FIX THE CODE USED IDIOT
                */
                //Log("[Straymode -> ReplaceWeaponIconAndDesc] Replacing sprite for " + t.gameObject + " : " + varInfoHolder.gameObject);
                thing.GetComponent<Image>().sprite = icon.icon;
                string v = "";
                switch (var)
                {
                    case 0:
                        v = "Blue";
                        break;
                    case 1:
                        v = "Green";
                        break;
                    case 2:
                        v = "Red";
                        break;
                }
                Transform panel = varInfoHolder.Find("Variation Info (" + v + ")").Find("Panel");
                varInfoHolder.Find("Variation Info (" + v + ")/Title").GetComponent<TextMeshProUGUI>().text = name;
                panel.Find("Name").GetComponent<TextMeshProUGUI>().text = name;
                panel.Find("Description").GetComponent<TextMeshProUGUI>().text = desc;
                if (newFontSize != -1)
                    panel.Find("Description").GetComponent<TextMeshProUGUI>().fontSize = newFontSize;
                panel.Find("Icon Inset/Icon").GetComponent<Image>().sprite = thing.GetComponent<Image>().sprite;

            }

            // Fake ID for weapons.
            public static void ReplaceWeaponInfo(Transform t, string name, string desc, GameObject newModel = null)
            {
                Transform varInfoHolder = t.parent.parent.parent;

                Transform infoPanel = varInfoHolder.Find("Info Screen");
                Transform varPanel = varInfoHolder.Find("Variation Screen");

                infoPanel.Find("Title").GetComponent<TextMeshProUGUI>().text = name + " Info";
                varPanel.Find("Title").GetComponent<TextMeshProUGUI>().text = name;

                Transform mainWindow = infoPanel.Find("Main Window");

                mainWindow.Find("Name").GetComponent<TextMeshProUGUI>().text = name;
                mainWindow.Find("Scroll View/Viewport/Text").GetComponent<TextMeshProUGUI>().text = desc;

                mainWindow.Find("Preview Window/Weapon Model").gameObject.SetActive(false);
            }

            // Photoshop, but in C#.
            public static void ApplyModificationToIcon(Transform t, string name = "???", Transform descTransform = null, Sprite icon = null, string desc = "")
            {
                t.Find("Equipment").GetComponent<RectTransform>().offsetMax = new Vector2(-255, -10);
                t.Find("Equipment").GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 70);
                t.Find("Variation Name").GetComponent<TextMeshProUGUI>().text = name;
                t.Find("Weapon Icon").gameObject.SetActive(false);

                descTransform.GetComponent<RectTransform>().offsetMin = new Vector2(212.5f, 0);

                descTransform.Find("Panel/Icon Inset").gameObject.SetActive(false);
                descTransform.Find("Panel/Name").GetComponent<RectTransform>().offsetMin = new Vector2(0, -10f);
                descTransform.Find("Panel/Description").GetComponent<RectTransform>().offsetMin = new Vector2(0, -10f);
                descTransform.Find("Panel/Description").GetComponent<RectTransform>().offsetMax = new Vector2(0, -65f);

                descTransform.Find("Panel/Name").GetComponent<TextMeshProUGUI>().text = name;
                descTransform.Find("Title").GetComponent<TextMeshProUGUI>().text = name;
                descTransform.Find("Panel/Description").GetComponent<TextMeshProUGUI>().text = desc;

                descTransform.Find("Panel/Purchase Button").gameObject.SetActive(false);
            }

            // Got some rare things on sale, stranger!
            [HarmonyPrefix, HarmonyPatch(typeof(ShopZone), nameof(ShopZone.Start))]
            public static void WaresPatch(ShopZone __instance)
            {
                if (!tcenabled) return;
                if (GameProgressSaver.CheckGear("beam0") == 0) return;
                ShopZone s = __instance;
                GameObject armButton = s.transform.Find("Canvas/Background/Main Panel/Weapons/Weapons Panel/Buttons/ArmButton")?.gameObject;
                if (!armButton) return;
                RectTransform buttonRect = s.transform.Find("Canvas/Background/Main Panel/Weapons/Weapons Panel/Buttons").GetComponent<RectTransform>();
                ShopButton newButton = Instantiate(armButton, armButton.transform.parent).GetComponent<ShopButton>();
                Destroy(newButton.GetComponent<ShopCategory>());
                newButton.gameObject.SetActive(true);
                RectTransform rect = newButton.GetComponent<RectTransform>();
                buttonRect.offsetMax = new Vector2(-10f, -95f);
                rect.anchoredPosition = new Vector2(0, -210f);
                newButton.GetComponentInChildren<TextMeshProUGUI>().text = "Wares";

                GameObject armWindow = s.transform.Find("Canvas/Background/Main Panel/Weapons/Arm Window").gameObject;

                GameObject newArmWindow = Instantiate(armWindow, armWindow.transform.parent);

                foreach (ShopButton button in buttonRect.GetComponentsInChildren<ShopButton>(true))
                {
                    if (button == newButton) continue;
                    List<GameObject> newList = button.toDeactivate.ToList();
                    newList.Add(newArmWindow);
                    button.toDeactivate = newList.ToArray();
                }

                newButton.toActivate[0] = newArmWindow;

                newArmWindow.transform.Find("Variation Screen/Variations/Arm Panel (Blue)").name = "Ware Panel (Blue)";
                newArmWindow.transform.Find("Variation Screen/Variations/Arm Panel (Red)").name = "Ware Panel (Red)";
                newArmWindow.transform.Find("Variation Screen/Variations/Arm Panel (Green)").name = "Ware Panel (Green)";
                newArmWindow.transform.Find("Variation Screen/Variations/Arm Panel (Gold)").gameObject.SetActive(false);

                newArmWindow.transform.Find("Variation Screen/Variations/Ware Panel (Blue)").GetComponent<VariationInfo>().weaponName = "beam0";
                newArmWindow.transform.Find("Variation Screen/Variations/Ware Panel (Blue)/Equipment/Equipment Status").GetComponent<ControllerPointer>().onPressed.AddListener(CheckSuperDash1Equipped);
                newArmWindow.transform.Find("Variation Screen/Variations/Ware Panel (Blue)/Equipment/Buttons/Previous Button").GetComponent<ControllerPointer>().onPressed.AddListener(CheckSuperDash1Equipped);
                newArmWindow.transform.Find("Variation Screen/Variations/Ware Panel (Blue)/Equipment/Buttons/Next Button").GetComponent<ControllerPointer>().onPressed.AddListener(CheckSuperDash1Equipped);
                newArmWindow.transform.Find("Variation Screen/Variations/Ware Panel (Red)").GetComponent<VariationInfo>().weaponName = "beam1";
                newArmWindow.transform.Find("Variation Screen/Variations/Ware Panel (Green)").GetComponent<VariationInfo>().weaponName = "beam2";

                ApplyModificationToIcon(newArmWindow.transform.Find("Variation Screen/Variations/Ware Panel (Blue)"), "Withered Cloak", newArmWindow.transform.Find("Arm Info (Blue)"), default, "Jump once mid-air, and gain 1 second of Wind state. Refreshes when grounded, wall-jumping or Anchor riding.");
                ApplyModificationToIcon(newArmWindow.transform.Find("Variation Screen/Variations/Ware Panel (Green)"), "???", newArmWindow.transform.Find("Arm Info (Green)"));
                ApplyModificationToIcon(newArmWindow.transform.Find("Variation Screen/Variations/Ware Panel (Red)"), "???", newArmWindow.transform.Find("Arm Info (Red)"));

            }

            // 200+ lines of flavor text. Somebody's a writer.
            [HarmonyPostfix]
            [HarmonyPatch(typeof(VariationInfo), "Start")]
            public static void ChangeWeaponDescriptions(VariationInfo __instance)
            {
                List<string> allowedWeapons = new List<string>() { "rev", "sho", "nai", "rai", "rock", "arm" };
                if (!allowedWeapons.Contains(__instance.weaponName.Replace("0", "").Replace("1", "").Replace("2", "").Replace("3", ""))) return;
                if (!tcenabled) return;
                TextMeshProUGUI nameText = __instance.transform.GetChild(2).GetComponent<TextMeshProUGUI>();
                ReplaceWeaponName(nameText);
                ReplaceWeaponName(__instance.transform.parent.parent.Find("Title").GetComponent<TextMeshProUGUI>());

                if (__instance.weaponName.Contains("rev"))
                {
                    //Transform thing1 = __instance.transform.Find("EquipmentStuffs").Find("Order").GetChild(4);
                    switch (__instance.weaponName)
                    {
                        case string a when a.Contains("0"):
                            ReplaceWeaponIconAndDesc(__instance.transform, "PIERCING", "<color=orange>Primary fire</color>: Hold to fire. \r\n<color=orange>Alt fire</color>: Fire a bouncy, penetrating beam.", FetchFromBundle<WeaponDescriptor>("Weapons/Descriptors/StrayPistol.asset", true), 0);
                            break;
                        case string a when a.Contains("2"):
                            ReplaceWeaponIconAndDesc(__instance.transform, "REFLECTOR", "<color=orange>Alt fire</color> to charge the last fired orb to make it reflect and boost projectiles shot into it. Charged orbs becomes <color=red>supercharged</color> for a short time, allowing for more combo potential.", FetchFromBundle<WeaponDescriptor>("Weapons/Descriptors/StrayPistol Electric.asset", true), 1);
                            break;
                        case string a when a.Contains("1"):
                            if (GameProgressSaver.CheckGear(__instance.weaponName) > 0)
                            {
                                __instance.ChangeEquipment(0);
                                GunControl.Instance.UpdateWeaponList();
                            }
                            __instance.gameObject.SetActive(false);
                            break;
                    }
                    Log("Replaced Revolver Image!");
                }
                if (__instance.weaponName.Contains("sho"))
                {
                    //Transform thing1 = __instance.transform.Find("EquipmentStuffs").Find("Order").GetChild(4);
                    switch (__instance.weaponName)
                    {
                        case string a when a.Contains("0"):
                            ReplaceWeaponIconAndDesc(__instance.transform, "ENERGY GRENADE", "<color=orange>PRIMARY FIRE</color>: Fire shotgun pellets in a triangular pattern." + "\r\n<color=orange>ALTERNATE FIRE</color>: Launch a volley of three grenades using 75 ammo.", FetchFromBundle<WeaponDescriptor>("Weapons/Descriptors/StrayLaserGun Alt.asset", true), 0);
                            break;
                        case string a when a.Contains("1"):
                            ReplaceWeaponIconAndDesc(__instance.transform, "OVERCHARGE", "Shoot to slowly charge <color=orange>Alt fire</color>." +
                                "\n<color=orange>Alt fire</color> fires a powerful, penetrating electricity beam.", FetchFromBundle<WeaponDescriptor>("Weapons/Descriptors/StrayLaserGun Green Alt.asset", true), 1);
                            break;
                        case string a when a.Contains("2"):
                            if (GameProgressSaver.CheckGear(__instance.weaponName) > 0)
                            {
                                __instance.ChangeEquipment(0);
                                GunControl.Instance.UpdateWeaponList();
                            }
                            __instance.gameObject.SetActive(false);
                            break;
                    }
                    Log("Replaced Shotgun Image!");


                }
                if (__instance.weaponName.Contains("nai"))
                {
                    //Transform thing1 = __instance.transform.Find("EquipmentStuffs").Find("Order").GetChild(4);
                    switch (__instance.weaponName)
                    {
                        case string a when a.Contains("0"):
                            ReplaceWeaponIconAndDesc(__instance.transform, "CHAINSWORD", "<color=orange>Primary fire</color>: Slash enemies.\r\nDamage is higher with your speed when hitting an enemy." +
                                "\n<color=orange>Secondary fire</color>: Throw the sword. Thrown swords get stuck in <color=orange>Heavy enemies</color>.", FetchFromBundle<WeaponDescriptor>("Weapons/Descriptors/StraySword.asset", true), 0);
                            break;
                        case string a when a.Contains("1"):
                            ReplaceWeaponIconAndDesc(__instance.transform, "TELEFRAG", "<color=orange>Alt Fire (While looking at an enemy)</color>:" +
                                " Teleport into the enemy and slash them, dealing damage.", FetchFromBundle<WeaponDescriptor>("Weapons/Descriptors/StraySword Tele.asset", true), 1);
                            break;
                        case string a when a.Contains("2"):
                            ReplaceWeaponIconAndDesc(__instance.transform, "HEAT BLADE", "<color=orange>Alt Fire</color>:" +
                                " Hold to charge, release to swing a wide attack that burns enemies and deals damage. Can destroy projectiles.", FetchFromBundle<WeaponDescriptor>("Weapons/Descriptors/StraySword R.asset", true), 2);
                            break;
                    }
                    Log("Replaced Sword Image!");
                }
                if (__instance.weaponName.Contains("rai"))
                {
                    //Transform thing1 = __instance.transform.Find("EquipmentStuffs").Find("Order").GetChild(4);
                    switch (__instance.weaponName)
                    {
                        case string a when a.Contains("0"):
                            ReplaceWeaponIconAndDesc(__instance.transform, "ELECTRIC", "<color=orange>Primary fire</color>: Fire a powerful ball of energy. Projectile explodes on contact with terrain. Recharges even when not equipped.", FetchFromBundle<WeaponDescriptor>("Weapons/Descriptors/StrayCannon.asset", true), 0);
                            break;
                        case string a when a.Contains("2"):
                            ReplaceWeaponIconAndDesc(__instance.transform, "EXPLOSIVE", "<color=orange>Primary fire</color>: Fire a powerful, explosive ball of energy. Projectile explodes on contact with objects. Recharges even when not equipped.", FetchFromBundle<WeaponDescriptor>("Weapons/Descriptors/StrayCannon Green.asset", true), 2);
                            break;
                        case string a when a.Contains("1"):
                            ReplaceWeaponIconAndDesc(__instance.transform, "PULL", "<color=orange>Primary fire</color>: Fire a glob of Hell mass. Projectile sticks on contact with the environment and enemies, then starts pulling in nearby enemies. Recharges even when not equipped.", FetchFromBundle<WeaponDescriptor>("Weapons/Descriptors/StrayCannon Red.asset", true), 1);
                            break;
                    }
                    Log("Replaced Rail Image!");
                }
                if (__instance.weaponName.Contains("rock"))
                {
                    switch (__instance.weaponName)
                    {
                        case string a when a.Contains("0"):
                            ReplaceWeaponIconAndDesc(__instance.transform, "FREEZEFRAME", "<color=orange>Primary fire</color>: Throw the Anchor. " +
                                "<color=orange>Hold</color> to charge for more velocity. Indirect hits launch enemies. " +
                                "Explodes <color=red>only</color> on contact with airborne enemies." +
                                "\r\n<color=orange>Secondary fire</color>: Freeze the Anchor. <color=orange>Multiple frozen Anchors can be active at once</color>.", FetchFromBundle<WeaponDescriptor>("Weapons/Descriptors/StrayAnchor.asset", true), 0, 18);
                            break;
                        case string a when a.Contains("1"):
                            ReplaceWeaponIconAndDesc(__instance.transform, "S.C.S.", "<color=orange>Secondary fire</color>: <color=orange>Hold</color> to charge. <color=orange>Release</color> to throw a supercharged anchor.", FetchFromBundle<WeaponDescriptor>("Weapons/Descriptors/StrayAnchor Green.asset", true), 1);
                            break;
                        case string a when a.Contains("2"):
                            if (GameProgressSaver.CheckGear(__instance.weaponName) > 0)
                            {
                                __instance.ChangeEquipment(0);
                                GunControl.Instance.UpdateWeaponList();
                            }
                            __instance.gameObject.SetActive(false);
                            break;
                    }
                    Log("Replaced Rock Image!");
                }
                if (__instance.weaponName.Contains("arm"))
                {
                    switch (__instance.weaponName)
                    {
                        case string a when a.Contains("0"):
                            break;
                        case string a when a.Contains("1"):
                            __instance.transform.parent.parent.parent.Find("Arm Info (Red)").Find("Panel/Description").GetComponent<TextMeshProUGUI>().text = "Slow punch with high damage and knockback." +
                                "\r\n\r\n<color=orange>Hold Punch</color> to launch the hammer forward, causing a <color=orange>shockwave</color> that knocks surrounding enemies away.";
                            __instance.transform.parent.parent.parent.Find("Arm Info (Red)").Find("Panel/Name").GetComponent<TextMeshProUGUI>().text = "PILEDRIVER";
                            __instance.transform.parent.parent.parent.Find("Arm Info (Red)").Find("Title").GetComponent<TextMeshProUGUI>().text = "PILEDRIVER";
                            __instance.transform.Find("Variation Name").GetComponent<TextMeshProUGUI>().text = "PILEDRIVER";
                            break;
                        case string a when a.Contains("2"):
                            break;
                    }
                    Log("Replaced Arms Image!");
                }
                bool flag = false;
                if (!GetWeaponName(__instance.weaponName, true))
                    flag = true;
                if (__instance.weaponName.Contains("rev") && __instance.weaponName.Contains("1"))
                    flag = true;
                if (!__instance.weaponName.Contains("rev") && !__instance.weaponName.Contains("nai") && !__instance.weaponName.Contains("rai") && !__instance.weaponName.Contains("arm") && __instance.weaponName.Contains("2"))
                    flag = true;

                if (flag && !Debugging)
                {
                    if (GameProgressSaver.CheckGear(__instance.weaponName) > 0)
                    {
                        __instance.ChangeEquipment(0);
                        GunControl.Instance.UpdateWeaponList();
                    }
                    __instance.gameObject.SetActive(false);
                }
                if (!__instance.weaponName.Contains("arm"))
                    __instance.transform.parent.Find("Info and Color Panel/ColorButton").gameObject.SetActive(false);

                switch (__instance.weaponName.Replace("0", "").Replace("1", "").Replace("2", "").Replace("3", ""))
                {
                    case "rev":
                        string armString =
                              "<color=#FF4343>DATA:</color>\r\n" + "The arm of a Stray, with cybernetically modified internals as to allow for carrying more weight. Due to prolonged contact with Hell energy, the flesh on the hand has withered away over time, revealing the bone.\r\n"
                            + "<color=#FF4343>STRATEGY:</color>\r\n" +
                            "- Primary fire throws fast orbs which pierce up to 3 enemies\r\n" +
                            "- <b>Primary fire orbs can be projectile boosted, turning them into a hitscan beam</b>\r\n" +
                            "<color=#00ffff>PIERCING:</color>\r\n" +
                            "- Alt fire throws a multi-hit beam which can pierce enemies infinitely and bounces off the environment\r\n" +
                            "<color=#00ff00>REFLECTOR</color>\r\n" +
                            "- Alt fire requires at least one primary fire orb to currently be active\r\n" +
                            "- Charges the last fired orb, turning it into a stationary <b>Reflector orb</b>, with similar mechanics to a <b>Coin</b>\r\n" +
                            "- Reflector orbs briefly <b>flash</b>, indicating their <b>Split window</b>, during which shooting at them will <b>split orbs</b> or <b>increase the damage of powerful projectiles</b>";
                        ReplaceWeaponInfo(__instance.transform, "Stray Arm", armString, null);
                        break;
                    case "sho":
                        string shoString =
                              "<color=#FF4343>DATA:</color>\r\n" + "A crude device created from the corpses of Sentries, left by Machines who were only seeking their legs. Due to being salvaged from damaged parts, combined with parts of old War weapons, the weapon's batteries do not hold enough charge to continuously fire like the Revolvers can.\r\n"
                            + "<color=#FF4343>STRATEGY:</color>\r\n" +
                            "- Fires projectiles in a triangular spread, dealing a maximum of 2 damage per shot\r\n" +
                            "- Has a limited ammo pool, which recharges over time when not firing, even when not equipped\r\n" +
                            "<color=#00ffff>ENERGY GRENADE</color>\r\n" +
                            "- Alt fire fires a burst of three grenades, drawing from the ammo pool\r\n" +
                            "- Grenades can be shot with any hitscan attack\r\n" +
                            "- Grenades can be used in combos with the Reflector\r\n<color=#00ff00>OVERCHARGE</color>\r\n" +
                            "- Primary fire does not draw from ammo pool, but fires slower if Alt fire is ready to be used\r\n" +
                            "- Alt fire charged by firing <color=#00ff00>6 shots</color> <b>or</b> <color=#00ffff>3 shots</color>\r\n" +
                            "- Alt fire, when used, expends one battery\r\n" +
                            "- Two batteries are available, both of which recharge over time\r\n" +
                            "- Alt fire fires a piercing, multi-hit <b>electric</b> beam\r\n"+
                            "- Alt fire gives 0.75s of Wind";
                        ReplaceWeaponInfo(__instance.transform, "Machineshotgun", shoString, null);
                        break;
                    case "nai":
                        string naiString =
                              "<color=#FF4343>DATA:</color>\r\n" + "Chainsaw sword created by an unknown scraphead, and modified by the <b>Swordscleaner</b> to allow for it to teleport back into its arsenal during and after combat. Through unknown means, it was reprogrammed to instead recall to <b>The Stray</b>.\r\n";
                        if (BestiaryData.Instance?.GetEnemy(EnemyType.V2) <= 0)
                            naiString = "<color=#FF4343>DATA:</color>\r\n" + "<color=red>UNKNOWN. NO DATA</color>\r\n";

                        naiString += "<color=#FF4343>STRATEGY:</color>\r\n" + "<color=#00ffff>CHAINSWORD:</color>\r\n- Primary fire does damage depending on speed, but has a cooldown to match; <b>2.5:5:7.5</b> at <b>20:40:60</b> u/s, with a cooldown of <b>0:3.5:7</b> seconds.\r\n- Secondary fire throws the sword forward, with a 7 second cooldown.\r\n- Thrown swords pierce <b>LIGHT</b> enemies, and embed into <b>HEAVY</b> enemies.\r\n- Embedded swords do <b>7</b> damage over 7 seconds in intervals of 0.1 seconds, add oil to enemies, and can be manually recalled for an extra <b>2</b> damage.\r\n" +
                            "<color=green>TELEFRAG:</color>\r\n- Secondary fire teleports into the enemy you are aiming at, doing <b>2</b> damage plus <b>1</b> damage for every 10 units of initial distance to the enemy.\r\n"
                            + "<color=#FF4343>ADVANCED STRATEGY:</color>\r\n" + "<color=green>TELEFRAG:</color>\r\n- Teleporting into enemies can be used to get out of sticky situations, such as if falling off the Cybergrind arena.\r\n- Teleporting into enemies can <color=orange>PARRY</color> them.";

                        naiString += "\r\n<color=red>HEAT BLADE:</color>\r\n- Secondary fire throws a wide blade which pierces enemies and objects, does <b>6</b> damage and <b>burns enemies</b>. Explodes burning and oiled enemies at full charge. Cooldown is 3-6 seconds depending on charge.";

                        ReplaceWeaponInfo(__instance.transform, "Sword", naiString, null);
                        break;
                    case "rai":
                        string raiString =
                              "<color=#FF4343>DATA:</color>\r\n" + "<color=#FF4343>TYPE:</color> Lesser Demon\r\nUnlike most demons, the Displacer acts as a 'parasite'. It enters the host's nervous system and manipulates it into drawing Hell energy, which it leeches for itself to grow." +
                              "\r\nIt 'stores' extra Hell energy in its stomach, which can be abused by the host, as squeezing the creature from the inside of its back orifice causes it to concentrate and fire stored Hell energy from its front orifice as a defense mechanism." +
                              "\r\nThe creature appears to be entirely docile towards its host, even if threatened or hurt." +
                              "\r\nIt has not been observed to be capable of higher thought, instead only reacting to basic stimuli, such as pain.\r\n"
                            + "<color=#FF4343>STRATEGY:</color>\r\n" + "- 16 second cooldown for firing.\r\n(<color=#00ffff>ELECTRIC</color> and <color=#ff0000>EXPLOSIVE</color>):\r\n- Primary fire shoots a powerful <color=#00ffff>PIERCING</color>/<color=red>EXPLOSIVE</color> projectile, dealing <b>10</b> damage.\r\n" +
                            "(<color=#00ff00>PULL</color>):\r\n- Primary fire shoots an evil tentacle monster that attaches itself on enemies and the environment, pulling in nearby enemies.\r\n- Pulled in enemies take 50% more damage, and are considerably slowed down.\r\n"
                            + "<color=#FF4343>ADVANCED STRATEGY:</color>\r\n" + "- Projectile can be shot into <color=green>REFLECTOR</color> orbs, <color=#00ffff>REFLECTING FOR MORE DAMAGE</color> or <color=red>CREATING AN <b>11</b> DAMAGE EXPLOSION</color>";

                        ReplaceWeaponInfo(__instance.transform, "Displacer", raiString, null);
                        break;
                    case "rock":
                        string rocString =
                              "<color=#FF4343>DATA:</color>\r\n" + "Anchor, wrapped with leather for a stronger grip, wielded by the Young Ferryman and his group. Appears heavily worn from years of combat.\r\n"
                            + "<color=#FF4343>STRATEGY:</color>\r\n" + "<color=#00ffff>FREEZEFRAME:</color>\r\nHold Primary fire to charge for higher velocity. Release to fire for <b>4</b> damage. Alt fire freezes all active Anchors, and allows for throwing multiple. Frozen anchors get <b>supercharged</b>, dealing a <b>5</b> damage red explosion upon hitting enemies.\r\nAnchors that hit the ground <b>launch</b> enemies into the air. Anchors that hit falling enemies create a <b>5</b> damage red explosion.\r\n" +
                            "<color=green>S.C.S:</color>\r\n Hold Alt fire to charge for higher velocity. Release to fire an <color=yellow>ENERGY</color> anchor for <b>6</b> damage. Energy anchors are destroyed when hitting the environment, and bounce off enemies.\r\n"
                            + "<color=#FF4343>ADVANCED STRATEGY:</color>\r\n" + "Anchor riding - Thrown anchors and frozen anchors can be whiplashed towards. Disengaging from Anchor rides gives 0.5s of Wind.\r\n<color=green>S.C.S</color>' Energy anchors can be shot with hitscans to create an explosion or whiplashed to pull them towards you. Energy anchors can be whiplashed or punched after bouncing off an enemy, allowing for <b>6</b> more damage.";

                        ReplaceWeaponInfo(__instance.transform, "Anchor", rocString, null);
                        break;
                }
            }

            // What's in a name? A weapon by any other name would still explode you.
            public static void ReplaceWeaponName(TextMeshProUGUI nameText)
            {
                if (!tcenabled) return;
                switch (nameText.text)
                {
                    case "PIERCER":
                        nameText.text = "PIERCING";
                        break;
                    case "MARKSMAN":
                        nameText.text = "REFLECTOR";
                        break;
                    case "SHARPSHOOTER":
                        nameText.text = "INDEV";
                        break;

                    case "CORE EJECT":
                        nameText.text = "ENERGY GRENADE";
                        break;
                    case "PUMP CHARGE":
                        nameText.text = "OVERCHARGE";
                        break;
                    case "SAWED-ON":
                        nameText.text = "INDEV";
                        break;

                    case "ATTRACTOR":
                        nameText.text = "CHAINSWORD";
                        break;
                    case "OVERHEAT":
                        nameText.text = "TELEFRAG";
                        break;
                    case "JUMPSTART":
                        nameText.text = "HEAT BLADE";
                        break;

                    case "ELECTRIC":
                        nameText.text = "ELECTRIC";
                        break;
                    case "MALICIOUS":
                        nameText.text = "EXPLOSIVE";
                        break;
                    case "SCREWDRIVER":
                        nameText.text = "PULL";
                        break;

                    case "FREEZEFRAME":
                        nameText.text = "FREEZEFRAME";
                        break;
                    case "S.R.S. CANNON":
                        nameText.text = "S.C.S. ANCHOR";
                        break;
                    case "FIRESTARTER":
                        nameText.text = "INDEV";
                        break;
                }
            }

            // Renaming categories. Marie Kondo would be proud.
            [HarmonyPostfix]
            [HarmonyPatch(typeof(ShopCategory), "CheckGear")]
            public static void ChangeCategoryNames(ShopCategory __instance)
            {
                if (!tcenabled) return;
                if (!GetWeaponName(__instance.weaponName, true))
                {
                    if (!Debugging)
                        __instance.gameObject.SetActive(false);
                }
                else
                {
                    if (__instance.weaponName.Contains("rev"))
                        __instance.GetComponentInChildren<TextMeshProUGUI>().text = "STRAY ARM";
                    else if (__instance.weaponName.Contains("sho"))
                        __instance.GetComponentInChildren<TextMeshProUGUI>().text = "MACHINE SHOTGUN";
                    else if (__instance.weaponName.Contains("nai"))
                        __instance.GetComponentInChildren<TextMeshProUGUI>().text = "SWORD";
                    else if (__instance.weaponName.Contains("rai"))
                        __instance.GetComponentInChildren<TextMeshProUGUI>().text = "DISPLACER";
                    else if (__instance.weaponName.Contains("rock"))
                        __instance.GetComponentInChildren<TextMeshProUGUI>().text = "ANCHOR";
                }
            }

            // The info thingy. Updated. Thingily.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(EnemyInfoPage), "Start")]
            public static void UpdateInfoThingy(EnemyInfoPage __instance)
            {
                SpawnableObjectsDatabase ___objects = __instance.objects;
                bool flag = true;
                foreach (SpawnableObject sobject in ___objects.enemies)
                {
                    if (sobject == FetchFromBundle<SpawnableObject>("PlayerStray_Terminal.asset", true))
                    {
                        flag = false;
                    }
                }
                if (flag)
                {
                    SpawnableObject[] newEnemies = new SpawnableObject[___objects.enemies.Length + 1];
                    for (int i = 0; i < newEnemies.Length; i++)
                    {
                        if (i < 2)
                        {
                            newEnemies[i] = ___objects.enemies[i];
                        }
                        if (i == 2)
                        {
                            newEnemies[i] = FetchFromBundle<SpawnableObject>("PlayerStray_Terminal.asset", true);
                        }
                        if (i > 2)
                        {
                            newEnemies[i] = ___objects.enemies[i - 1];
                        }
                    }
                    ___objects.enemies = newEnemies;
                    Log("Injected the Stray into Terminal!");
                }
                if (!tcenabled) return;
                List<SpawnableObject> obs = ___objects.enemies.ToList<SpawnableObject>();
                for (int i = 0; i < ___objects.enemies.Length; i++)
                {
                    SpawnableObject obj = ___objects.enemies[i];
                    switch (obj.identifier)
                    {
                        case "ultrakill.v2":
                            ___objects.enemies[i] = FetchFromBundle<SpawnableObject>("Enemies/Swordscleaner/V2Straymode.asset", true);
                            break;
                        case "ultrakill.v2_2":
                            ___objects.enemies[i] = FetchFromBundle<SpawnableObject>("Enemies/Swordscleaner/V2StraymodeSecond.asset", true);
                            break;
                        case "ultrakill.gabriel":
                            ___objects.enemies[i] = FetchFromBundle<SpawnableObject>("Enemies/Leph/leph.asset", true);
                            break;
                    }

                }
            }
            public static int gabrielsPlaceInTheSpawnerArmMenu;
            public static SpawnableObject gabe;
            // Replaces things. Which things? Yes.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(SpawnMenu), "CreateButtons")]
            public static void ReplaceThings(SpawnMenu __instance, ref SpawnableObject[] list)
            {
                if (!candoshit) return;
                SpawnMenu sm = __instance;
                bool flag = false;
                int i3 = 0;
                for (int i = 0; i < list.Length; i++)
                {
                    SpawnableObject obj = list[i];
                    if (obj == null) continue;
                    if (tcenabled)
                    {
                        if (obj.identifier == "ultrakill.v2")
                        {
                            list[i] = FetchFromBundle<SpawnableObject>("Enemies/Swordscleaner/V2Straymode.asset", true);
                            flag = true;
                        }
                        if (obj.identifier == "ultrakill.v2_2")
                        {
                            list[i] = FetchFromBundle<SpawnableObject>("Enemies/Swordscleaner/V2StraymodeSecond.asset", true);
                            flag = true;
                        }
                    }
                    else
                    {
                        if (obj.identifier == "straymode.swordscleaner")
                        {
                            list[i] = Fetch<SpawnableObject>("Assets/Data/Sandbox/Enemies/Machine/V2.asset");
                            flag = true;
                        }
                        if (obj.identifier == "straymode.swordscleaner2")
                        {
                            list[i] = Fetch<SpawnableObject>("Assets/Data/Sandbox/Enemies/Machine/V2 2nd.asset");
                            flag = true;
                        }
                    }
                    if (obj.identifier == "ultrakill.gabriel")
                    {
                        i3 = i;
                        gabrielsPlaceInTheSpawnerArmMenu = i3;
                        gabe = obj;
                        flag = true;
                    }
                }
                if (!flag) return;
                List<SpawnableObject> list3 = list.ToList();
                if (Debugging)
                    Log("pre List: " + string.Join("\r\n    ", list3.Select(obj => $"{list3.IndexOf(obj)}: identifier: {obj.identifier}")));
                if (tcenabled)
                    list3.RemoveAt(i3);
                if (Debugging)
                    Log("post List: " + string.Join("\r\n    ", list3.Select(obj => $"{list3.IndexOf(obj)}: identifier: {obj.identifier}")));
                if (!tcenabled)
                {
                    list3.Add(FetchFromBundle<SpawnableObject>("Enemies/Swordscleaner/V2StraymodeSecond.asset", true));
                    list3.Add(FetchFromBundle<SpawnableObject>("Enemies/Swordscleaner/V2Straymode.asset", true));
                    if (!list3.Contains(gabe) && gabe != null)
                        list3.Insert(gabrielsPlaceInTheSpawnerArmMenu, gabe);
                }
                list = list3.ToArray();
            }
        }

        // Tip of the day: the Stray does not need to eat. You, however, do. Go eat.
        [HarmonyPatch]
        public class TipsOfTheDay
        {
            public static Dictionary<string, string> newTexts = new Dictionary<string, string>()
            {
                { "Level 0-2","The <color=#40E7FF>Piercing</color> arm deals <color=orange>locational damage</color>.\r\n\r\nA <color=orange>headshot</color> deals <color=orange>2x</color> damage.\r\n" },
                { "Level 0-4","<color=orange>Machine Shotgun mobility</color>:\nThe Machine Shotguns knock you back when firing.\nUse it to your advantage." },
                { "Level 1-2","Shooting <color=#40E7FF>SHOTGUN CORES</color> at <color=red>SUPERCHARGED</color> <color=green>REFLECTOR PROJECTILES</color> makes them explode."},
                { "Level 1-4","<color=#40E7FF>THROWN SWORDS</color> can get <color=orange>STUCK</color> in <color=orange>Heavy Enemies</color>."},
                { "Level 4-1","The <color=#00ffff>Machine shotgun</color>'s grenade attack can be cancelled by swapping weapons, wasting less ammo."},
                { "Level 4-4","<color=#ff4343>HITSCAN</color> attacks can hit <color=#ff4343>ENEMY COINS</color>."},
                { "Level 2-3","<color=#FF4343>DISPLACER</color> variations all share the same cooldown. Choose wisely which variation best fits the situation."},
                { "Level 6-1","You can hit <color=#FF4343>THROWN ANCHORS</color> with the Whiplash to ride them."},
                { "Endless","If blown too far off the arena, <color=#44FF45>OVERCHARGE</color>'s alt-fire or whiplashing thrown <color=#00ffff>ANCHOR</color>s are good ways to get back."},
            };

            // The tips were broken. Tip: fix the tips.
            [HarmonyPostfix]
            [HarmonyPatch(typeof(ShopZone), "Start")]
            public static void TipsFix(ShopZone __instance)
            {
                if (!tcenabled) return;
                if (__instance.transform.Find("Canvas/Background/Main Panel/Tip of the Day/Panel/Text Inset/TipText") != null)
                {
                    TextMeshProUGUI text = __instance.transform.Find("Canvas/Background/Main Panel/Tip of the Day/Panel/Text Inset/TipText").GetComponent<TextMeshProUGUI>();
                    
                    if (newTexts.ContainsKey(SceneHelper.CurrentScene))
                    {
                        text.text = newTexts[SceneHelper.CurrentScene];
                    }
                }
            }
        }

        // Puts a big 'SHOOT ME' sign on stuff.
        public class StraymodeTargetable : MonoBehaviour
        {
            public EnemyIdentifier eid;
            public BlackHole hole;
            public Grenade gren;
            public Collider col;
            public bool targetable = true;
            public bool onlyCertainWeapons = false;
            public List<string> targetableWeapons = new List<string>();

            CameraController cc;

            // 50 times a second, like clockwork.
            public void FixedUpdate()
            {
                bool flag = true;
                if (onlyCertainWeapons)
                {
                    if (targetableWeapons.Contains(GunControl.Instance.currentWeapon.name.ToLower().Replace("(clone)", "")))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                    }
                }
                else
                {
                    flag = true;
                }
                if (!flag) { targetable = false;  return; }
                Transform aimAt = transform;
                if (eid != null)
                {
                    if (eid.weakPoint != null)
                        aimAt = eid.weakPoint.transform;
                    else aimAt = eid.GetCenter();
                }
                if (col == null)
                {
                    if (!aimAt.TryGetComponent<Collider>(out col))
                    {
                        if (aimAt.GetComponentInChildren<Collider>() != null)
                        {
                            col = aimAt.GetComponentInChildren<Collider>();
                        }
                        else
                        {
                            if (aimAt.transform.parent != null)
                            {
                                if (aimAt.GetComponentInParent<Collider>() != null)
                                    col = aimAt.GetComponentInParent<Collider>();
                            }
                        }
                    }
                }
                if (Physics.Raycast(cc.transform.position, (aimAt.position - cc.transform.position).normalized, out RaycastHit hit, Vector3.Distance(cc.transform.position, aimAt.position), LayerMaskDefaults.Get(LMD.Environment)))
                {
                    //this.GetOrAddComponent<LineRenderer>().SetPositions(new Vector3[] { cc.transform.position, hit.point });
                    if (hit.transform == this.transform || hit.transform == aimAt.transform)
                    {
                        targetable = true;
                    }
                    else
                    {
                        targetable = false;
                    }
                }
                else
                {
                    targetable = true;
                }
            }

            // Welcome to the hit list!
            public void AddToTargetables()
            {
                if (!allTargetables.Contains(this)) allTargetables.Add(this);
            }
            // Taken off the hit list. Witness protection.
            public void RemoveFromTargetables()
            {
                if (allTargetables.Contains(this)) allTargetables.Remove(this);
            }

            // Hello world.
            public void OnEnable()
            {
                cc = CameraController.Instance;
                AddToTargetables();
            }
            // Once upon a time...
            public void Start()
            {
                AddToTargetables();
            }
            // Goodbye world. (Temporarily.)
            public void OnDisable()
            {
                AddToTargetables();
            }
            // Goodbye world. (Permanently.)
            public void OnDestroy()
            {
                AddToTargetables();
            }
        }

        // Auto aim, for the 'I can't aim but I can vibe' players.
        [HarmonyPatch]
        public class AutoAimPatches
        {
            // Types of targets. Enemy, also enemy, and orb (which auto-aim ignores, see README).
            public enum TargetType
            {
                None = 0,
                BlackHole = 1,
                Enemy = 2,
                Grenade = 3,
            }

            // CFT. Nobody knows what CFT stands for. It is ancient knowledge.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(CameraFrustumTargeter), "Update")]
            public static bool CFTUpdate(CameraFrustumTargeter __instance)
            {
                if (!tcenabled) return true;
                CameraFrustumTargeter s = __instance;

                if (!CameraFrustumTargeter.isEnabled || s.maxHorAim == 0f || s.CurrentTarget == null || allTargetables.Count <= 0)
                {
                    s.CurrentTarget = null;
                    s.IsAutoAimed = false;
                    return false;
                }
                Collider currentTarget = null;
                TargetType type = TargetType.None;
                float angle = 999f;
                float holeAngle = 999f;
                float fov = CameraController.Instance.defaultFov;
                foreach (StraymodeTargetable t in allTargetables)
                {
                    if (!t.targetable) continue;
                    if (t.col == null) continue;
                    Transform targetable = t.col.transform;
                    float curAngle = Vector3.Angle((targetable.position - s.camera.transform.position), s.camera.transform.forward);
                    if (t.hole != null)
                    {
                        if (curAngle < holeAngle && curAngle < s.maxHorAim * fov)
                        {
                            angle = curAngle;
                            holeAngle = curAngle;
                            currentTarget = t.col;
                            type = TargetType.BlackHole;
                        }
                    }
                    if (type == TargetType.BlackHole) continue;
                    if (t.eid != null && !t.eid.dead)
                    {
                        if (curAngle < angle && curAngle < s.maxHorAim * fov)
                        {
                            angle = curAngle;
                            currentTarget = t.col;
                            type = TargetType.Enemy;
                        }
                    }
                    if (type == TargetType.Enemy) continue;
                    if (t.gren != null)
                    {
                        if (curAngle < angle && curAngle < s.maxHorAim * fov)
                        {
                            angle = curAngle;
                            currentTarget = t.col;
                            type = TargetType.Grenade;
                        }
                    }
                }

                s.CurrentTarget = currentTarget;
                s.IsAutoAimed = true;
                return false;
            }
            // The auto aim thing. Aims automatically. Thingily.
            [HarmonyPrefix, HarmonyPatch(typeof(EnemyIdentifier), nameof(EnemyIdentifier.Start))]
            public static void AutoAimThing(EnemyIdentifier __instance)
            {
                if (!tcenabled) return;
                __instance.GetOrAddComponent<StraymodeTargetable>().eid = __instance;
                if (__instance.weaknesses != null && __instance.weaknesses.Length > 0)
                {
                    List<string> newWeaknesses = __instance.weaknesses.ToList();
                    List<float> newWeakMults = __instance.weaknessMultipliers.ToList();
                    for (int i = 0; i < newWeaknesses.Count; i++)
                    {
                        switch (newWeaknesses[i])
                        {
                            case "nail":
                                newWeaknesses[i] = "straydrill";
                                break;
                            case "railcannon":
                                newWeaknesses[i] = "vdcBall";
                                break;
                            /*case "cannonball":
                                newWeaknesses[i] = "straycannonball";
                                break;*/
                            case "hammer":
                                newWeaknesses[i] = "straysword";
                                break;
                            case "hammerzone":
                                if (!newWeaknesses.Contains("shotgunzone"))
                                {
                                    newWeaknesses[i] = "shotgunzone";
                                }
                                else
                                {
                                    newWeaknesses[i] = "there's already a fucking shotgunzone weakness lmao fuck you";
                                }
                                break;
                        }
                    }
                }
            }
            // Magic happens here.
            [HarmonyPrefix, HarmonyPatch(typeof(Grenade), nameof(Grenade.Start))]
            public static void AutoAimThing(Grenade __instance)
            {
                if (!tcenabled) return;
                __instance.GetOrAddComponent<StraymodeTargetable>().gren = __instance;
            }

            // Pooop. Three o's. A method name for the ages. Do not rename.
            [HarmonyPrefix, HarmonyPatch(typeof(EnemyIdentifier), nameof(EnemyIdentifier.Death))]
            [HarmonyPatch(new Type[1] { typeof(bool) })]
            public static void Pooop(EnemyIdentifier __instance)
            {
                if (!tcenabled) return;
                if (__instance.GetComponentInChildren<Anchor_PhysicsSim>() != null && !__instance.dead)
                {
                    __instance.GetComponentInChildren<Anchor_PhysicsSim>().Pull();
                }
                if (__instance.TryGetComponent<StraymodeTargetable>(out StraymodeTargetable st)) Destroy(st);
            }
        }

        // Enemies, but now they've been to the STRAYMODE gym.
        [HarmonyPatch]
        public class EnemyPatches
        {
            // A heartfelt message to the Zap. Read the name. Feel the history.
            [HarmonyPrefix, HarmonyPatch(typeof(EnemyIdentifier), nameof(EnemyIdentifier.Zap))]
            public static bool FuckYouZap(ref Vector3 position, ref float damage, ref List<GameObject> alreadyHitObjects, ref GameObject sourceWeapon, ref EnemyIdentifier sourceEid, ref Water sourceWater, ref bool waterOnly)
            {
                if (!tcenabled) return true;
                bool flag = false;
                if (sourceWater && sourceWater.isPlayerTouchingWater)
                {
                    flag = true;
                }
                else if (sourceEid && sourceEid.touchingWaters.Count > 0)
                {
                    foreach (Water water in sourceEid.touchingWaters)
                    {
                        if (water && water.isPlayerTouchingWater)
                        {
                            flag = true;
                            break;
                        }
                    }
                }
                if (flag)
                {
                    MonoSingleton<NewMovement>.Instance.GetHurt(30, true, 1f, false, false, 0.5f, false);
                    LineRenderer lineRenderer = Instantiate<LineRenderer>(MonoSingleton<DefaultReferenceManager>.Instance.electricLine, Vector3.Lerp(position, MonoSingleton<NewMovement>.Instance.transform.position, 0.5f), Quaternion.identity);
                    lineRenderer.SetPosition(0, position);
                    lineRenderer.SetPosition(1, MonoSingleton<NewMovement>.Instance.transform.position);
                    Instantiate<GameObject>(MonoSingleton<DefaultReferenceManager>.Instance.zapImpactParticle, MonoSingleton<NewMovement>.Instance.transform.position, Quaternion.identity);
                }
                foreach (EnemyIdentifier enemyIdentifier in MonoSingleton<EnemyTracker>.Instance.GetCurrentEnemies())
                {
                    if (alreadyHitObjects == null || !alreadyHitObjects.Contains(enemyIdentifier.gameObject))
                    {
                        bool flag2 = false;
                        if (!enemyIdentifier.flying || ((sourceWater || sourceEid) && enemyIdentifier.touchingWaters.Count != 0))
                        {
                            if (enemyIdentifier.touchingWaters.Count > 0)
                            {
                                if (sourceWater != null)
                                {
                                    flag2 = enemyIdentifier.touchingWaters.Contains(sourceWater);
                                }
                                if (!flag2 && sourceEid != null && sourceEid.touchingWaters.Count > 0)
                                {
                                    foreach (Water water2 in enemyIdentifier.touchingWaters)
                                    {
                                        if (!(water2 == null) && sourceEid.touchingWaters.Contains(water2))
                                        {
                                            flag2 = true;
                                            break;
                                        }
                                    }
                                }
                                if (enemyIdentifier.flying && !flag2)
                                {
                                    continue;
                                }
                            }
                            Vector3 vector = (enemyIdentifier.overrideCenter ? enemyIdentifier.overrideCenter.position : enemyIdentifier.transform.position);
                            if ((flag2 && (!waterOnly || !enemyIdentifier.hasBeenZapped || enemyIdentifier.lastZapped > 1f)) || (!waterOnly && (Vector3.Distance(position, vector) < 30f || (position.y > vector.y && position.y - vector.y < 60f && Vector3.Distance(position, new Vector3(vector.x, position.y, vector.z)) < 30f)) && !Physics.Raycast(position, vector - position, Vector3.Distance(position, vector), LayerMaskDefaults.Get(LMD.Environment))))
                            {
                                enemyIdentifier.hitter = "zap";
                                enemyIdentifier.hitterAttributes.Add(HitterAttribute.Electricity);
                                float num = Mathf.Max((enemyIdentifier.hasBeenZapped && enemyIdentifier.lastZapped < 5f) ? 0.5f : 2f, damage);
                                enemyIdentifier.DeliverDamage(enemyIdentifier.gameObject, Vector3.zero, vector, num, true, 0f, sourceWeapon, false, false);
                                enemyIdentifier.lastZapped = 0f;
                                enemyIdentifier.hasBeenZapped = true;
                                LineRenderer lineRenderer2 = Instantiate<LineRenderer>(MonoSingleton<DefaultReferenceManager>.Instance.electricLine, Vector3.Lerp(position, vector, 0.5f), Quaternion.identity);
                                lineRenderer2.SetPosition(0, position);
                                lineRenderer2.SetPosition(1, vector);
                                Instantiate<GameObject>(MonoSingleton<DefaultReferenceManager>.Instance.zapImpactParticle, vector, Quaternion.identity);
                            }
                        }
                    }
                }
                if (waterOnly)
                {
                    return false;
                }
                foreach (Magnet magnet in MonoSingleton<ObjectTracker>.Instance.magnetList)
                {
                    if (!(magnet == null) && !alreadyHitObjects.Contains(magnet.gameObject) && (!(magnet.onEnemy != null) || !alreadyHitObjects.Contains(magnet.onEnemy.gameObject)) && Vector3.Distance(position, magnet.transform.position) < 30f && !Physics.Raycast(position, magnet.transform.position - position, Vector3.Distance(position, magnet.transform.position), LayerMaskDefaults.Get(LMD.Environment)))
                    {
                        magnet.StartCoroutine(magnet.Zap(alreadyHitObjects, Mathf.Max(0.5f, damage), sourceWeapon));
                        LineRenderer lineRenderer3 = Instantiate<LineRenderer>(MonoSingleton<DefaultReferenceManager>.Instance.electricLine, Vector3.Lerp(position, magnet.transform.position, 0.5f), Quaternion.identity);
                        lineRenderer3.SetPosition(0, position);
                        lineRenderer3.SetPosition(1, magnet.transform.position);
                    }
                }
                foreach (Zappable zappable in MonoSingleton<ObjectTracker>.Instance.zappablesList)
                {
                    RaycastHit raycastHit;
                    if (zappable && !alreadyHitObjects.Contains(zappable.gameObject) && Vector3.Distance(position, zappable.transform.position) < 30f && (!Physics.Raycast(position, zappable.transform.position - position, out raycastHit, Vector3.Distance(position, zappable.transform.position), LayerMaskDefaults.Get(LMD.Environment)) || raycastHit.transform.gameObject == zappable.gameObject))
                    {
                        zappable.StartCoroutine(zappable.Zap(alreadyHitObjects, Mathf.Max(0.5f, damage), sourceWeapon));
                        LineRenderer lineRenderer4 = Instantiate<LineRenderer>(MonoSingleton<DefaultReferenceManager>.Instance.electricLine, Vector3.Lerp(position, zappable.transform.position, 0.5f), Quaternion.identity);
                        lineRenderer4.SetPosition(0, position);
                        lineRenderer4.SetPosition(1, zappable.transform.position);
                    }
                }
                return false;
            }
            // Double the guns, double the... fixes.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(EnemyIdentifier), "DeliverDamage")]
            public static void DualDamageFix(EnemyIdentifier __instance, ref GameObject target, ref Vector3 force, ref Vector3 hitPoint, ref float multiplier, ref bool tryForExplode, ref float critMultiplier, ref GameObject sourceWeapon, ref bool ignoreTotalDamageTakenMultiplier,ref bool fromExplosion)
            {
                if (!tcenabled) return;
                //Log(multiplier+"", 3);
                //multiplier += multiplier * rageCount;
                EnemyIdentifier s = __instance;
                multiplier *= (float)rageCount + 1f;
                if (s.TryGetComponent<PulledEnemyID>(out PulledEnemyID pei) && pei.beingPulled && !pei.isBoss)
                {
                    multiplier *= 1.5f;
                }
            }
            // VITTU
            // LateUpdate was late. Fixed it. Now it's fashionably late.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(V2), "LateUpdate")]
            private static bool LateUpdateFix(V2 __instance)
            {
                bool flag = __instance.transform.name.Contains("Streetcleaner Enemy Nonboss Variant") || __instance.transform.name.Contains("Streetcleaner Enemy Second Nonboss");
                if (!tcenabled && !flag) return true;
                if (!__instance.eid) return true;
                if (__instance.eid.overrideFullName != "SWORDSCLEANER") return true;
                if (__instance.target == null)
                {
                    return false;
                }
                if ((__instance.active && __instance.aiming) || __instance.escaping)
                {
                    if (__instance.difficulty <= 1)
                    {
                        __instance.predictAmount = 0f;
                    }
                    Vector3 position = __instance.target.position;
                    if (__instance.target.isPlayer) position = CameraController.Instance.transform.position;
                    Rigidbody rigidbody = __instance.eid.target.rigidbody;
                    if (__instance.escaping)
                    {
                        __instance.predictAmount = 0f;
                        position = __instance.escapeTarget.position;
                    }
                    else if (__instance.overrideTarget)
                    {
                        __instance.predictAmount = 0.05f * (Vector3.Distance(__instance.overrideTarget.position, __instance.transform.position) / 20f);
                        position = __instance.overrideTarget.position;
                        rigidbody = __instance.overrideTargetRb;
                    }
                    else if (Vector3.Distance(__instance.transform.position, __instance.targetPos) < 8f)
                    {
                        __instance.predictAmount *= 0.2f;
                    }
                    try
                    {
                        if (__instance.aimAtTarget.Length == 1 && __instance.aimAtGround)
                        {
                            __instance.aimAtTarget[0].LookAt(position + rigidbody.velocity * (Vector3.Distance(position, __instance.aimAtTarget[0].position) * (__instance.predictAmount / 10f)));
                        }
                        else
                        {
                            __instance.aimAtTarget[0].LookAt(position + rigidbody.velocity * (Vector3.Distance(position, __instance.aimAtTarget[0].position) * (__instance.predictAmount / 10f)));
                        }
                    }
                    catch
                    {
                        Debug.Log("aaa");
                        throw;
                    }
                    //__instance.aimAtTarget[0].Rotate(Vector3.right, 10f, Space.Self);
                    if (__instance.aimAtTarget.Length > 1)
                    {
                        Quaternion rotation;
                        if (__instance.aimAtGround)
                        {
                            rotation = Quaternion.LookRotation(rigidbody.transform.position + rigidbody.velocity * __instance.predictAmount - __instance.aimAtTarget[1].position, Vector3.up);
                        }
                        else
                        {
                            rotation = Quaternion.LookRotation(position + rigidbody.velocity * __instance.predictAmount - __instance.aimAtTarget[1].position, Vector3.up);
                        }
                        //rotation = Quaternion.Euler(rotation.eulerAngles.x + 90f, rotation.eulerAngles.y, rotation.eulerAngles.z);
                        __instance.aimAtTarget[1].rotation = rotation;
                        //__instance.aimAtTarget[1].Rotate(Vector3.up, 180f, Space.Self);
                    }
                }
                return false;
            }

            // Swordsy got too strong. Swordsy has been put on a diet.
            [HarmonyPrefix, HarmonyPatch(typeof(V2), nameof(V2.SetSpeed))]
            public static bool NerfSwordsy(V2 __instance)
            {
                bool flag = __instance.transform.name.Contains("Streetcleaner Enemy Nonboss Variant") || __instance.transform.name.Contains("Streetcleaner Enemy Second Nonboss");
                if (!tcenabled && !flag) return true;
                if(!__instance.eid && __instance.TryGetComponent<EnemyIdentifier>(out EnemyIdentifier eid))
                    if (eid.overrideFullName != "SWORDSCLEANER") return true;
                V2 s = __instance;
                if (!s.nma)
                {
                    s.nma = s.GetComponent<NavMeshAgent>();
                }
                if (!s.eid)
                {
                    s.eid = s.GetComponent<EnemyIdentifier>();
                }
                if (s.difficulty < 0)
                {
                    s.difficulty = Enemy.InitializeDifficulty(s.eid);
                }
                if (s.originalMovementSpeed != 0f)
                {
                    s.movementSpeed = s.originalMovementSpeed;
                }
                else
                {
                    switch (s.difficulty)
                    {
                        case 0:
                            s.movementSpeed *= 0.5f;
                            break;
                        case 1:
                            s.movementSpeed *= 0.6f;
                            break;
                        case 2:
                            s.movementSpeed *= 0.7f;
                            break;
                        case 3:
                            s.movementSpeed *= 0.8f;
                            break;
                        case 4:
                            s.movementSpeed *= 0.9f;
                            break;
                        case 5:
                            s.movementSpeed *= 1f;
                            break;
                    }
                    s.movementSpeed *= s.eid.totalSpeedModifier;
                    s.originalMovementSpeed = s.movementSpeed;
                }
                if (s.enraged)
                {
                    s.movementSpeed *= 1.5f;
                }
                if (s.nma)
                {
                    s.nma.speed = s.originalMovementSpeed;
                }
                GameObject[] array = s.weapons;
                for (int i = 0; i < array.Length; i++)
                {
                    array[i].transform.GetChild(0).SendMessage("UpdateBuffs", s.eid, (SendMessageOptions)1);
                }
                return false;
            }
            // JEEZ, SLOW DOWN. Even code needs a breather.
            [HarmonyPrefix, HarmonyPatch(typeof(Coin), nameof(Coin.EnemyReflect))]
            public static bool SlowDownJeez(Coin __instance)
            {
                if (!tcenabled) return true;
                bool flag = false;
                Coin s = __instance;
                if (MonoSingleton<CoinTracker>.Instance.revolverCoinsList.Count > 1)
                {
                    s.vision.UpdateSourcePos(s.transform.position);
                    TargetDataRef targetDataRef;
                    if (s.vision.TrySee(s.coinQuery, out targetDataRef))
                    {
                        flag = true;
                        Coin component = targetDataRef.target.GameObject.GetComponent<Coin>();
                        component.power = s.power + 1f;
                        component.ricochets += s.ricochets;
                        if (s.quickDraw)
                        {
                            component.quickDraw = true;
                        }
                        if (s.ccc)
                        {
                            component.ccc = s.ccc;
                        }
                        else
                        {
                            GameObject gameObject = new GameObject();
                            s.ccc = gameObject.AddComponent<CoinChainCache>();
                            component.ccc = s.ccc;
                            gameObject.AddComponent<RemoveOnTime>().time = 5f;
                        }
                        component.DelayedEnemyReflect();
                        LineRenderer component2 = s.SpawnBeam().GetComponent<LineRenderer>();
                        AudioSource[] components = component2.GetComponents<AudioSource>();
                        if (s.hitPoint == Vector3.zero)
                        {
                            component2.SetPosition(0, s.transform.position);
                        }
                        else
                        {
                            component2.SetPosition(0, s.hitPoint);
                        }
                        component2.SetPosition(1, targetDataRef.target.Position);
                        Gradient gradient = new Gradient();
                        gradient.SetKeys(new GradientColorKey[]
                        {
                new GradientColorKey(Color.red, 0f),
                new GradientColorKey(Color.red, 1f)
                        }, new GradientAlphaKey[]
                        {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(1f, 1f)
                        });
                        component2.colorGradient = gradient;
                        RaycastHit raycastHit;
                        PortalTraversalV2[] portalTraversals;
                        targetDataRef.IsObstructed(s.transform.position, s.empty_lm, false, out raycastHit, out portalTraversals);
                        s.GenerateLineRendererSegments(component2, portalTraversals);
                        if (s.power > 2f)
                        {
                            foreach (AudioSource this2 in components)
                            {
                                this2.SetPitch(1f + (s.power - 2f) / 5f);
                                this2.Play(true);
                            }
                        }
                    }
                }
                if (!flag)
                {
                    s.Invoke("ShootAtPlayer", 1f);
                    if (s.scol)
                    {
                        s.scol.radius = 20f;
                    }
                    if (s.enemyFlash)
                    {
                        GameObject flash = Instantiate(s.enemyFlash, s.transform.position, Quaternion.identity);
                        if (flash.TryGetComponent<RemoveOnTime>(out RemoveOnTime rot)) rot.time = 1f;
                        flash.transform.SetParent(s.transform, true);
                        return false;
                    }
                }
                else
                {
                    s.shotByEnemy = false;
                    s.gameObject.SetActive(false);
                    new GameObject().AddComponent<CoinCollector>().coin = s.gameObject;
                    s.CancelInvoke("GetDeleted");
                    s.scol.enabled = false;
                    s.UntrackCoin();
                }
                return false;
            }
            // Longest method name in the codebase. Possibly in modding history. It's not a name, it's a diary entry. Hang in there, plonk.
            [HarmonyPostfix]
            [HarmonyPatch(typeof(V2), "Awake")]
            private static void ReplaceFuckingModelBecauseICantReplaceTheStupidFuckingRoomInFuckingFourDashFourClairDesoleilLevelIFuckingHateMakingUltrakillModsPleaseFuckingKillMe(V2 __instance)
            {
                bool flag = __instance.transform.name.Contains("Streetcleaner Enemy Second Nonboss") && __instance.TryGetComponent<EnemyIdentifier>(out EnemyIdentifier eid) && eid.overrideFullName == "SWORDSCLEANER" && __instance.secondEncounter;
                if (!tcenabled && !flag) return;
                if ((SceneHelper.CurrentScene == "Level 4-4") || flag)
                {
                    if (__instance.transform.Find("Streetcleaner Enemy Rig Second Fight(Clone)")) Destroy(__instance.transform.Find("Streetcleaner Enemy Rig Second Fight(Clone)").gameObject);
                    V2 s = __instance;
                    GameObject model = Instantiate(FetchFromBundle<GameObject>("Enemies/Swordscleaner/Streetcleaner Enemy Rig Second Fight.prefab", true), s.transform.position, s.transform.rotation, s.transform);
                    s.GetComponent<EnemyIdentifier>().overrideCenter = model.transform.Find("Armature/spine1");
                    s.GetComponent<EnemyIdentifier>().overrideFullName = "SWORDSCLEANER";
                    s.aimAtTarget = new Transform[]
                    {
                        model.transform.Find("Armature/spine1/spine2"),
                        model.transform.Find("Armature/spine1/spine2/spine3/clavicle.R/upperarm.R/lowerarm.R/hand.R/Guns")
                    };
                    s.weapons = new GameObject[]
                    {
                        model.transform.Find("Armature/spine1/spine2/spine3/clavicle.R/upperarm.R/lowerarm.R/hand.R/Guns/Revolver").gameObject,
                        model.transform.Find("Armature/spine1/spine2/spine3/clavicle.R/upperarm.R/lowerarm.R/hand.R/Guns/Shotgun").gameObject,
                        //model.transform.Find("Armature/spine1/spine2/spine3/clavicle.R/upperarm.R/lowerarm.R/hand.R/Guns/Nailgun (1)").gameObject,
                        model.transform.Find("Armature/spine1/spine2/spine3/clavicle.R/upperarm.R/lowerarm.R/hand.R/Guns/Revolver (1)").gameObject
                    };
                    if (s.TryGetComponent<BossHealthBar>(out BossHealthBar bhb))
                        bhb.bossName = "SWORDSCLEANER";
                    s.GetComponent<Machine>().chest = model.transform.Find("Armature/spine1/spine2/spine3").gameObject;
                    if (!flag)
                        s.transform.Find("v2_GreenArm").gameObject.SetActive(false);

                    s.GetComponent<EnemyIdentifier>().weakPoint = model.transform.Find("Armature/spine1/spine2/spine3/neck").gameObject;

                    s.anim = model.GetComponent<Animator>();
                    s.GetComponent<Machine>().anim = model.GetComponent<Animator>();
                }
            }
            // Self-aware villain arc, now in method form.
            [HarmonyPostfix]
            [HarmonyPatch(typeof(V2), "Start")]
            public static void InstantlyFuckingEnrageV2InFourDashFourClairDeSoleilBecauseIFuckingHatePeopleEnjoyingMyMod(V2 __instance)
            {
                if (!tcenabled) return;
                if (SceneHelper.CurrentScene == "Level 4-4")
                    __instance.Enrage();
            }
            // The rocket launcher was off-key. Now it sings in tune.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(EnemyRevolver), "Update")]
            public static bool RocketLauncherPitchFix(EnemyRevolver __instance)
            {
                if (!tcenabled) return true;
                if (__instance.transform.name != "SwordsCleaner Revolver") return true;
                EnemyRevolver s = __instance;
                if (s.charging)
                {
                    float num = 2f;
                    if (s.difficulty == 1)
                    {
                        num = 1.5f;
                    }
                    if (s.difficulty == 0)
                    {
                        num = 1f;
                    }
                    s.chargeAmount = Mathf.MoveTowards(s.chargeAmount, 1f, Time.deltaTime * num * s.speedMultiplier);
                    s.altChargeAud.pitch = s.chargeAmount * 1.5f;
                    s.altCharge.transform.localScale = Vector3.one * s.chargeAmount * 10f;
                }
                return false;
            }
            // MINNOWS
            // PHASE TWO. Cue the dramatic music.
            [HarmonyPostfix]
            [HarmonyPatch(typeof(MinosBoss), "Start")]
            private static void phase2Start(MinosBoss __instance)
            {
                if (!tcenabled)
                    return;
                if (SceneHelper.CurrentScene == "Level 2-4")
                {
                    __instance.ShutEye(0);
                    __instance.ShutEye(1);
                    __instance.phase = 2;
                    __instance.SpawnParasites();
                }

            }
            // Changing the phase change. Change-ception.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(MinosBoss), "PhaseChange")]
            private static bool phaseChangeChange(MinosBoss __instance, int targetPhase)
            {
                if (!tcenabled)
                    return true;
                if (SceneHelper.CurrentScene == "Level 2-4" && targetPhase == 3)
                {
                    MinosBoss s = __instance;
                    s.phase = 3;
                    s.anim.speed *= 1.2f;
                    s.inPhaseChange = false;
                    s.inAction = true;
                    s.anim.Play("PhaseParasite");
                    MapModificationsLoaderProxy.GetMod("2-4 Mods").transform.Find("StencilApplier").gameObject.SetActive(true);
                    return false;
                }
                return true;
            }
            // Minos gets a patch. JUDGEMENT (has been rebalanced).
            [HarmonyPostfix]
            [HarmonyPatch(typeof(MinosBoss), "Update")]
            private static void UpdatePatchForMinos(MinosBoss __instance)
            {
                if (!tcenabled) return;
                if (SceneHelper.CurrentScene != "Level 2-4") return;
                MinosBoss s = __instance;
                if (s.stat && s.stat.health < s.originalHealth / 2f && s.phase < 3 && !s.anim.IsInTransition(0))
                {
                    s.inPhaseChange = true;
                    s.PhaseChange(3);
                }

                if (s.phase == 3)
                {
                    foreach (ParticleSystem sys in GetMod("2-4 Mods").transform.GetComponentsInChildren<ParticleSystem>())
                    {
                        sys.emissionRate = Mathf.MoveTowards(sys.emissionRate, 5, Time.deltaTime * 2.5f);
                    }
                    GetMod("2-4 Mods").transform.Find("WeatherEffect").GetComponent<AudioSource>().volume = Mathf.MoveTowards(GetMod("2-4 Mods").transform.Find("WeatherEffect").GetComponent<AudioSource>().volume, 0.5f, Time.deltaTime);
                }
            }
            // The method name says it all. We trust the method name.
            [HarmonyPostfix]
            [HarmonyPatch(typeof(ScatterRigidbodies), "Start")]
            public static void ThisIsAStupidFuckingPatch()
            {
                if (tcenabled && SceneHelper.CurrentScene == "Level 2-4")
                {
                    GetMod("2-4 Mods").transform.Find("WeatherEffect").gameObject.SetActive(true);
                    GetMod("2-4 Mods").transform.Find("StencilApplier").GetComponent<StencilValuesByLayer>().masterShader = MainShader;
                    GetMod("2-4 Mods").transform.Find("StencilApplier").GetComponent<StencilValuesByLayer>().Start();
                    GetMod("2-4 Mods").transform.Find("StencilApplier").GetComponent<StencilValuesByLayer>().LateStart();
                    GetMod("2-4 Mods").transform.Find("StencilApplier").GetComponent<StencilValuesByLayer>().EnableRain(true);
                }
            }
            // FERRYWOMAN
            // Sets the Ferryman's material. With feeling.
            public class FuckingFerrymanMaterialSetter : MonoBehaviour
            {
                SkinnedMeshRenderer meshrenderer;
                Dictionary<string, Material> mats = new Dictionary<string, Material>()
                {
                    { "Ferryman" , FetchFromBundle<Material>("Enemies/Ferry2/Ferryman.mat", true) },
                    { "Oar" , FetchFromBundle<Material>("Enemies/Ferry2/Oar.mat", true) },
                };

                // Let there be light.
                public void Start()
                {
                    meshrenderer = GetComponent<SkinnedMeshRenderer>();
                    if (transform.parent.Find("Armature/Root/Spine_01/Spine_02/Spine_03/Head/Head_End/SkullRed") == null)
                    {
                        GameObject skull = Instantiate(FetchFromBundle<GameObject>("Enemies/Ferry2/SkullRed.prefab", true), transform.position, transform.rotation, transform.parent.Find("Armature/Root/Spine_01/Spine_02/Spine_03/Head/Head_End"));
                        skull.name = "SkullRed";
                        skull.transform.localPosition = new Vector3(-0.000245f, 0f, 0f);
                        skull.transform.localRotation = Quaternion.Euler(-110, 90, -90);
                    }
                }
                // Fixed. Not broken. Fixed.
                public void FixedUpdate()
                {
                    for (int i = 0; i < meshrenderer.materials.Length; i++)
                    {
                        if (!meshrenderer.materials[i].name.ToLower().Contains("simplified"))
                        {
                            if (meshrenderer.materials[i].name.Contains("Ferryman") && !meshrenderer.materials[i].name.Contains("Oar"))
                            {
                                if (meshrenderer.materials[i].GetTexture("_MainTex") != mats["Ferryman"].GetTexture("_MainTex"))
                                {
                                    meshrenderer.materials[i].SetTexture("_MainTex", mats["Ferryman"].GetTexture("_MainTex"));
                                    Log("Replaced Material for " + meshrenderer.gameObject);
                                }
                            }
                            if (meshrenderer.materials[i].name.Contains("Oar"))
                            {
                                if (meshrenderer.materials[i].GetTexture("_MainTex") != mats["Oar"].GetTexture("_MainTex"))
                                {
                                    meshrenderer.materials[i].SetTexture("_MainTex", mats["Oar"].GetTexture("_MainTex"));
                                    Log("Replaced Material for " + meshrenderer.gameObject);
                                }
                            }
                        }
                    }
                }
            }
            // Patience is a virtue. Unless you're V1.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(Ferryman), "OnEnable")]
            public static void DelayEnd(Ferryman __instance)
            {
                if (tcenabled && SceneHelper.CurrentScene == "Level 5-2")
                {
                    if (__instance.transform.parent.parent.Find("FightEnd") != null)// && GameProgressSaver.CheckGear("beam0") == 0)
                    {
                        __instance.transform.GetComponent<EnemyIdentifier>().onDeath.RemoveListener(__instance.transform.parent.parent.Find("Arena 2").GetComponent<ObjectActivator>().Activate);
                    }
                }
            }
            // Every death deserves a cutscene. Thing.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(Ferryman), "OnDeath")]
            public static void MakeDeathCutsceneThing(Ferryman __instance)
            {
                if (tcenabled)
                {
                    Ferryman s = __instance;
                    if (SceneHelper.CurrentScene == "Level 5-2")
                    {
                        __instance.transform.parent.parent.Find("Arena 2").GetComponent<ObjectActivator>().ActivateDelayed(4.44f);
                        FindObjectEvenIfDisabled("8 - Ship", "Ship Nonstuff/Music/BossMusic 3").SetActive(false);
                        FindObjectEvenIfDisabled("8 - Ship", "Ship Nonstuff/Music/BossMusic 2").SetActive(false);
                        FindObjectEvenIfDisabled("8 - Ship", "Ship Nonstuff/Music/BossMusic 1").SetActive(false);
                        GameObject obj = Instantiate(FetchFromBundle<GameObject>("Enemies/Ferry2/FakeFerryman.prefab", true), s.transform.position, s.transform.rotation, s.transform.parent);
                        obj.GetComponentInChildren<SphereCollider>(true).gameObject.AddComponent<FerrymanCloakPickUp>();
                        obj.transform.rotation = s.transform.rotation;
                        Destroy(s.gameObject);
                    }
                }
            }

            // Yoink, nice cloak. Ferryman won't be needing it.
            public class FerrymanCloakPickUp : MonoBehaviour
            {
                // Day one. Let's do this.
                public void Start()
                {
                    if (GameProgressSaver.CheckGear("beam0") > 0)
                    {
                        Destroy(gameObject);
                    }
                }
                // Something walked in. Somebody grab the bouncer.
                public void OnTriggerEnter(Collider other)
                {
                    if (other.CompareTag("Player") && GameProgressSaver.CheckGear("beam0") == 0)
                    {
                        GameProgressSaver.AddGear("beam0");
                        if (PrefsManager.Instance.GetInt("weapon.beam0", 0) == 0)
                            PrefsManager.Instance.SetInt("weapon.beam0", 1);
                        Destroy(transform.parent.Find("Ferryman").gameObject);
                        Instantiate(Fetch<GameObject>("Assets/Particles/Breaks/VirtueShatterExplosionless.prefab"), transform.position, Quaternion.identity);
                        SendHudMessage("<color=red>WITHERED CLOAK</color>: Jump again mid-air and gain 1s of Wind.", 1);
                        CheckSuperDashEquipped();
                        Destroy(gameObject);
                    }
                }
            }
            // Monotaur
            // Out with the old Minotaur...
            [HarmonyPostfix, HarmonyPatch(typeof(MinotaurChase), nameof(MinotaurChase.Start))]
            public static void ReplaceMinotaur(MinotaurChase __instance)
            {
                if (!tcenabled) return;
                if (SceneHelper.CurrentScene != "Level 7-1") return;
                if (__instance.GetComponent<EnemyIdentifier>().overrideFullName == "Excavator") return;
                MinotaurChase a = __instance;
                MinotaurChase b = Instantiate(FetchFromBundle<GameObject>("Enemies/Excav/MinotaurChase.prefab", true), a.transform.position, a.transform.rotation, a.transform.parent).GetComponent<MinotaurChase>();
                b.trams = a.trams;
                b.onIntroEnd = a.onIntroEnd;
                b.GetComponent<EnemyIdentifier>().onDeath = a.eid.onDeath;
                b.GetComponent<BossHealthBar>().enabled = true;
                a.gameObject.SetActive(false);
            }

            // ...and in with the even older Minotaur? ReplaceMinotaur, the sequel.
            [HarmonyPostfix, HarmonyPatch(typeof(Minotaur), nameof(Minotaur.Start))]
            public static void ReplaceMinotaur2(Minotaur __instance)
            {
                if (!tcenabled) return;
                if (SceneHelper.CurrentScene != "Level 7-1") return;
                if (__instance.GetComponent<EnemyIdentifier>().overrideFullName == "Excavator") return;
                Minotaur a = __instance;
                Minotaur b = Instantiate(FetchFromBundle<GameObject>("Enemies/Excav/Minotaur.prefab", true), a.transform.position, a.transform.rotation, a.transform.parent).GetComponent<Minotaur>();
                b.onDeath = a.onDeath;
                b.GetComponent<EnemyIdentifier>().onDeath = a.eid.onDeath;
                b.GetComponent<BossHealthBar>().enabled = true;
                a.gameObject.SetActive(false);
            }

            // Minotaur was doing the robot. Fixed.
            [HarmonyPrefix, HarmonyPatch(typeof(MinotaurChase), nameof(MinotaurChase.GetValues))]
            public static bool FixMinotaurAnim(MinotaurChase __instance)
            {
                if (!tcenabled) return true;
                if (__instance.GetComponent<EnemyIdentifier>().overrideFullName != "Excavator") return true;
                if (__instance.gotValues)
                {
                    return false;
                }
                __instance.gotValues = true;
                __instance.rb = __instance.GetComponent<Rigidbody>();
                __instance.eid = __instance.GetComponent<EnemyIdentifier>();
                __instance.anim = __instance.GetComponentInChildren<Animator>();
                if (__instance.difficulty < 0)
                {
                    __instance.difficulty = Enemy.InitializeDifficulty(__instance.eid);
                }
                __instance.SetSpeed();
                return false;
            }
            // Now he hurts correctly. Physiotherapy for meat bulls.
            [HarmonyPrefix, HarmonyPatch(typeof(Minotaur), nameof(Minotaur.GetValues))]
            public static bool FixMinotaurHurtAnim(Minotaur __instance)
            {
                Minotaur s = __instance;
                if (!tcenabled) return true;
                if (__instance.GetComponent<EnemyIdentifier>().overrideFullName != "Excavator") return true;
                if (s.gotValues)
                {
                    return false;
                }
                s.gotValues = true;
                s.rb = s.GetComponent<Rigidbody>();
                s.eid = s.GetComponent<EnemyIdentifier>();
                s.anim = s.GetComponentInChildren<Animator>();
                s.mach = s.GetComponent<Enemy>();
                s.nma = s.GetComponent<NavMeshAgent>();
                s.gz = GoreZone.ResolveGoreZone(s.transform);
                if (s.difficulty < 0)
                {
                    s.difficulty = Enemy.InitializeDifficulty(s.eid);
                }
                s.SetSpeed();
                if (s.tantrumOnSpawn)
                {
                    s.currentAttacks++;
                    s.previousAttack = 0;
                    s.QuickTantrum();
                }
                ((EnemyScript)s).Invoke("SlowUpdate", ((EnemyScript)s).GetUpdateRate(s.nma, 0.2f, 0.5f, 10f));
                return false;
            }
        }

        // Style meter, but STYLISH-ER.
        [HarmonyPatch]
        public static class StylePatches
        {
            // ~380 lines of deciding how cool that kill was. Fashion police for violence.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(StyleCalculator), "HitCalculator")]
            public static bool HitCalcPatch(StyleCalculator __instance, string hitter, string enemyType, string hitLimb, bool dead, EnemyIdentifier eid = null, GameObject sourceWeapon = null)
            {
                if (!tcenabled) return true;
                //Log("[Straymode] " + hitter);
                StyleCalculator sc = __instance;

                if (!StyleHUD.Instance.idNameDict.ContainsKey("straymode.revhit"))
                {
                    StyleHUD.Instance.idNameDict.Add("straymode.revhit", "");
                    StyleHUD.Instance.idNameDict.Add("straymode.swordhit", "");
                    StyleHUD.Instance.idNameDict.Add("straymode.drillpull", "");
                    StyleHUD.Instance.idNameDict.Add("straymode.drillhit", "");
                    StyleHUD.Instance.idNameDict.Add("straymode.swordkilltf", "<color=green>TELEFRAG</color>");
                    StyleHUD.Instance.idNameDict.Add("straymode.anchorkill", "<color=red>MOOR</color>");
                    StyleHUD.Instance.idNameDict.Add("straymode.anchorhit", "");
                    StyleHUD.Instance.idNameDict.Add("straymode.swordkillhb", "<color=red>DICED</color>");
                    StyleHUD.Instance.idNameDict.Add("straymode.sicklehit", "");
                    StyleHUD.Instance.idNameDict.Add("straymode.sickleSuperhit", "");
                    StyleHUD.Instance.idNameDict.Add("straymode.sickleSuperkill", "<color=orange>REPT</color>");
                }

                switch (hitter)
                {
                    case "shotgun":
                        sc.enemiesShot = true;
                        if (dead)
                        {
                            if (enemyType == "spider")
                            {
                                sc.AddPoints(100, "ultrakill.bigkill", eid, sourceWeapon);
                            }
                            else
                            {
                                sc.AddPoints(45, "ultrakill.kill", eid, sourceWeapon);
                            }
                            sc.gc.AddKill();
                        }
                        else
                        {
                            sc.AddPoints(5, "ultrakill.shotgunhit", eid, sourceWeapon);
                        }
                        break;
                    case "revolver":
                        sc.enemiesShot = true;
                        if (dead)
                        {
                            if (enemyType == "spider")
                            {
                                sc.AddPoints(100, "ultrakill.bigkill", eid, sourceWeapon);
                            }
                            else
                            {
                                sc.AddPoints(45, "ultrakill.kill", eid, sourceWeapon);
                            }
                            sc.gc.AddKill();
                        }
                        else
                        {
                            if (!StyleHUD.Instance.freshnessDecayMultiplierDict.ContainsKey("straymode.revhit")) StyleHUD.Instance.freshnessDecayMultiplierDict.Add("straymode.revhit", 1.2f);
                            sc.AddPoints(60, "straymode.revhit", eid, sourceWeapon);
                        }
                        break;
                    case "sickle":
                        sc.enemiesShot = true;
                        if (dead)
                        {
                            if (enemyType == "spider")
                            {
                                sc.AddPoints(100, "ultrakill.bigkill", eid, sourceWeapon);
                            }
                            else
                            {
                                sc.AddPoints(45, "ultrakill.kill", eid, sourceWeapon);
                            }
                            sc.gc.AddKill();
                        }
                        else
                        {
                            if (!StyleHUD.Instance.freshnessDecayMultiplierDict.ContainsKey("straymode.sicklehit")) StyleHUD.Instance.freshnessDecayMultiplierDict.Add("straymode.sicklehit", 1f);
                            sc.AddPoints(60, "straymode.sicklehit", eid, sourceWeapon);
                        }
                        break;
                    case "sickleSuper":
                        sc.enemiesShot = true;
                        if (dead)
                        {
                            if (enemyType == "spider")
                            {
                                sc.AddPoints(100, "ultrakill.bigkill", eid, sourceWeapon);
                            }
                            else
                            {
                                sc.AddPoints(45, "ultrakill.kill", eid, sourceWeapon);
                            }
                            if (!StyleHUD.Instance.freshnessDecayMultiplierDict.ContainsKey("straymode.sickleSuperkill")) StyleHUD.Instance.freshnessDecayMultiplierDict.Add("straymode.sickleSuperkill", 1.5f);
                            sc.AddPoints((int)(150f * (enemyType == "spider" ? 1.25f : 0.75f)), "straymode.sickleSuperkill", eid, sourceWeapon);
                            sc.gc.AddKill();
                        }
                        else
                        {
                            if (!StyleHUD.Instance.freshnessDecayMultiplierDict.ContainsKey("straymode.sickleSuperhit")) StyleHUD.Instance.freshnessDecayMultiplierDict.Add("straymode.sickleSuperhit", 1.1f);
                            sc.AddPoints(40, "straymode.sickleSuperhit", eid, sourceWeapon);
                        }
                        break;
                    case "straysword":
                        sc.enemiesShot = true;
                        if (dead)
                        {
                            if (enemyType == "spider")
                            {
                                sc.AddPoints(100, "ultrakill.bigkill", eid, sourceWeapon);
                            }
                            else
                            {
                                sc.AddPoints(45, "ultrakill.kill", eid, sourceWeapon);
                            }
                            sc.gc.AddKill();
                        }
                        else
                        {
                            if (!StyleHUD.Instance.freshnessDecayMultiplierDict.ContainsKey("straymode.swordhit")) StyleHUD.Instance.freshnessDecayMultiplierDict.Add("straymode.swordhit", 1f);
                            sc.AddPoints(40, "straymode.swordhit", eid, sourceWeapon);
                        }
                        break;
                    case "strayswordtele":
                        sc.enemiesShot = true;
                        if (dead)
                        {
                            if (enemyType == "spider")
                            {
                                sc.AddPoints(100, "ultrakill.bigkill", eid, sourceWeapon);
                            }
                            else
                            {
                                sc.AddPoints(45, "ultrakill.kill", eid, sourceWeapon);
                            }
                            if (!StyleHUD.Instance.freshnessDecayMultiplierDict.ContainsKey("straymode.swordkilltf")) StyleHUD.Instance.freshnessDecayMultiplierDict.Add("straymode.swordkilltf", 2f);
                            sc.AddPoints((int)(150 * (enemyType == "spider" ? 1 : 0.5f)), "straymode.swordkilltf", eid, sourceWeapon);
                            sc.gc.AddKill();
                        }
                        else
                        {
                            if (!StyleHUD.Instance.freshnessDecayMultiplierDict.ContainsKey("straymode.swordhit")) StyleHUD.Instance.freshnessDecayMultiplierDict.Add("straymode.swordhit", 1f);
                            sc.AddPoints(40, "straymode.swordhit", eid, sourceWeapon);
                        }
                        break;
                    case "strayswordhb":
                        sc.enemiesShot = true;
                        if (dead)
                        {
                            if (enemyType == "spider")
                            {
                                sc.AddPoints(100, "ultrakill.bigkill", eid, sourceWeapon);
                            }
                            else
                            {
                                sc.AddPoints(45, "ultrakill.kill", eid, sourceWeapon);
                            }
                            if (!StyleHUD.Instance.freshnessDecayMultiplierDict.ContainsKey("straymode.swordkillhb")) StyleHUD.Instance.freshnessDecayMultiplierDict.Add("straymode.swordkillhb", 2f);
                            sc.AddPoints((int)(150 * (enemyType == "spider" ? 1 : 0.5f)), "straymode.swordkillhb", eid, sourceWeapon);
                            sc.gc.AddKill();
                        }
                        else
                        {
                            if (!StyleHUD.Instance.freshnessDecayMultiplierDict.ContainsKey("straymode.swordhit")) StyleHUD.Instance.freshnessDecayMultiplierDict.Add("straymode.swordhit", 1f);
                            sc.AddPoints(40, "straymode.swordhit", eid, sourceWeapon);
                        }
                        break;
                    case "straydrillpierce":
                        sc.enemiesShot = true;
                        if (dead)
                        {
                            if (enemyType == "spider")
                            {
                                sc.AddPoints(100, "ultrakill.bigkill", eid, sourceWeapon);
                            }
                            else
                            {
                                sc.AddPoints(44, "ultrakill.kill", eid, sourceWeapon);
                                StyleHUD.Instance.AddPoints(1, "ultrakill.explosionhit", null, eid, -1, "<color=#00ffff>PENETRATED</color>", "");
                            }
                            sc.gc.AddKill();
                        }
                        else
                        {
                            sc.AddPoints(40, "straymode.swordhit", eid, sourceWeapon);
                        }
                        break;
                    case "straydrillpull":
                        sc.enemiesShot = true;
                        if (dead)
                        {
                            if (enemyType == "spider")
                            {
                                sc.AddPoints(99, "ultrakill.bigkill", eid, sourceWeapon);

                            }
                            else
                            {
                                sc.AddPoints(44, "ultrakill.kill", eid, sourceWeapon);
                            }
                            StyleHUD.Instance.AddPoints(1, "ultrakill.explosionhit", null, eid, -1, "<color=#00ffff>UNSTABBED</color>", "");
                            sc.gc.AddKill();
                        }
                        else
                        {
                            if (!StyleHUD.Instance.freshnessDecayMultiplierDict.ContainsKey("straymode.drillpull")) StyleHUD.Instance.freshnessDecayMultiplierDict.Add("straymode.drillpull", 1.2f);
                            sc.AddPoints(100, "straymode.drillpull", eid, sourceWeapon);
                        }
                        break;
                    case "straydrill":
                        sc.enemiesShot = true;
                        if (dead)
                        {
                            if (enemyType == "spider")
                            {
                                sc.AddPoints(100, "ultrakill.bigkill", eid, sourceWeapon);
                            }
                            else
                            {
                                sc.AddPoints(45, "ultrakill.kill", eid, sourceWeapon);
                            }
                            sc.gc.AddKill();
                        }
                        else
                        {
                            sc.AddPoints(4, "ultrakill.drillhit", eid, sourceWeapon);
                        }
                        break;
                    case string a when a.Contains("punch"):
                        sc.enemiesShot = true;
                        if (dead)
                        {
                            if (hitLimb == "head" || hitLimb == "limb")
                            {
                                sc.AddPoints(60, "ultrakill.criticalpunch", eid, sourceWeapon);
                            }
                            else if (enemyType == "spider")
                            {
                                sc.AddPoints(150, "ultrakill.bigfistkill", eid, sourceWeapon);
                            }
                            else
                            {
                                sc.AddPoints(30, "ultrakill.kill", eid, sourceWeapon);
                            }
                            sc.gc.AddKill();
                        }
                        else if (enemyType == "spider")
                        {
                            sc.AddPoints(60, "ultrakill.disrespect", eid, sourceWeapon);
                        }
                        else
                        {
                            sc.AddPoints(20, "", eid, sourceWeapon);
                        }
                        break;
                    case "vdcBall":
                        sc.enemiesShot = true;
                        if (dead)
                        {
                            if (enemyType == "spider")
                            {
                                sc.AddPoints(100, "ultrakill.bigkill", eid, sourceWeapon);
                            }
                            else
                            {
                                sc.AddPoints(45, "ultrakill.kill", eid, sourceWeapon);
                            }
                            sc.gc.AddKill();
                        }
                        else
                        {
                            sc.AddPoints(40, "ultrakill.explosionhit", eid, sourceWeapon);
                        }
                        break;
                    case "projectile":
                        if (dead)
                        {
                            sc.AddPoints(250, "ultrakill.friendlyfire", eid, sourceWeapon);
                            sc.gc.AddKill();
                        }
                        else
                        {
                            sc.AddPoints(200, "ultrakill.friendlyfire", eid, sourceWeapon);
                        }
                        break;
                    case "ffexplosion":
                        if (dead)
                        {
                            sc.AddPoints(250, "ultrakill.friendlyfire", eid, sourceWeapon);
                            sc.AddPoints(0, "ultrakill.exploded", eid, sourceWeapon);
                            sc.gc.AddKill();
                        }
                        else
                        {
                            sc.AddPoints(200, "ultrakill.friendlyfire", eid, sourceWeapon);
                        }
                        break;
                    case "explosion":
                        if (dead)
                        {
                            sc.AddPoints(45, "ultrakill.exploded", eid, sourceWeapon);
                            sc.gc.AddKill();
                        }
                        else
                        {
                            sc.AddPoints(15, "ultrakill.explosionhit", eid, sourceWeapon);
                        }
                        break;
                    case "explosionNuke":
                        if (dead)
                        {
                            sc.AddPoints(60, "ultrakill.exploded", eid, sourceWeapon);
                            sc.gc.AddKill();
                        }
                        else
                        {
                            sc.AddPoints(30, "ultrakill.explosionhit", eid, sourceWeapon);
                        }
                        break;
                    case "fire":
                        if (dead)
                        {
                            sc.AddPoints(20, "FRIED", eid, sourceWeapon);
                            sc.gc.AddKill();
                        }
                        else
                        {
                            sc.AddPoints(2, "ultrakill.firehit", eid, sourceWeapon);
                        }
                        break;
                    case "railcannon":
                        sc.enemiesShot = true;
                        if (dead)
                        {
                            if (enemyType == "spider")
                            {
                                sc.AddPoints(100, "ultrakill.bigkill", eid, sourceWeapon);
                            }
                            else
                            {
                                sc.AddPoints(45, "ultrakill.kill", eid, sourceWeapon);
                            }
                            sc.gc.AddKill();
                        }
                        else
                        {
                            sc.AddPoints(15, "", eid, sourceWeapon);
                        }
                        break;
                    case "strayanch":
                        sc.enemiesShot = true;
                        if (dead)
                        {
                            if (enemyType == "spider")
                            {
                                sc.AddPoints(100, "straymode.anchorkill", eid, sourceWeapon);
                            }
                            else
                            {
                                sc.AddPoints(45, "ultrakill.kill", eid, sourceWeapon);
                            }
                            sc.gc.AddKill();
                        }
                        else
                        {
                            sc.AddPoints(25, "straymode.anchorhit", eid, sourceWeapon);
                        }
                        break;
                }
                if (dead && !eid.puppet && hitter != "secret")
                {
                    sc.AddToMultiKill(sourceWeapon);
                }
                return false;
            }
        }

        // Whiplash patches. Get over here, but make it fashion.
        [HarmonyPatch]
        public static class HookArmPatches
        {
            // New hook arm. The old one had a hook. This one also has a hook.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(HookArm), "Start")]
            public static void ReplaceHookArm(HookArm __instance)
            {
                if (!tcenabled) return;
                HookArm s = __instance;
                if (!s.TryGetComponent<StraymodeWeaponID>(out StraymodeWeaponID wid))
                {
                    GameObject newHookArm = Instantiate(FetchFromBundle<GameObject>("Weapons/Hook Arm.prefab", true).transform.Find("HookArm").gameObject, s.transform.position, s.transform.rotation, s.transform);
                    HookArm nha = FetchFromBundle<GameObject>("Weapons/Hook Arm.prefab", true).GetComponent<HookArm>();
                    Destroy(s.model);
                    s.model = newHookArm;
                    s.hookModel = newHookArm.transform.Find("Spear__1_").gameObject;
                    s.hand = newHookArm.transform.Find("Armature/Bone/Bone.001/Line Mid 2");
                    s.hook = newHookArm.transform.Find("Armature/Bone/Bone.001/Bone.002");
                    s.inspectLr = newHookArm.transform.Find("Armature/Bone/Bone.001").GetComponent<LineRenderer>();

                    s.throwSound = FetchFromBundle<GameObject>("Sounds/HookArmThrow.prefab", true);
                    s.hitSound = FetchFromBundle<GameObject>("Sounds/HookArmHit.prefab", true);
                    s.pullSound = FetchFromBundle<GameObject>("Sounds/HookArmPull.prefab", true);
                    s.pullDoneSound = FetchFromBundle<GameObject>("Sounds/HookArmPullDone.prefab", true);
                    s.catchSound = FetchFromBundle<GameObject>("Sounds/HookArmCatch.prefab", true);
                    s.errorSound = FetchFromBundle<GameObject>("Sounds/HookArmError.prefab", true);
                    s.wooshSound = FetchFromBundle<GameObject>("Sounds/HookArmWoosh.prefab", true);
                    s.throwLoop = FetchFromBundle<AudioClip>("Sounds/ChainLoop.ogg", true);
                    s.pullLoop = FetchFromBundle<AudioClip>("Sounds/ChainLoop1.ogg", true);

                    s.GetComponent<LineRenderer>().material = FetchFromBundle<Material>("Weapons/Material/chain1big.mat", true);
                    s.GetComponent<LineRenderer>().widthMultiplier *= 2;
                    s.inspectLr.material = FetchFromBundle<Material>("Weapons/Material/chain1big.mat", true);
                    s.inspectLr.widthMultiplier *= 2;
                }
            }
            // An all-caps open letter to Hakita, filed as a method name. ~150 lines of pure suffering. Respect.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(HookArm), "Update")]
            public static bool HAKITAIFUCKINGHATEYOUCANYOUPLEASESTOPHARDCODINGRANDOMSHITTODORANDOMOTHERSHITIMTRYINGTOMODYOURFUCKINGGAMEYOUFUCK(HookArm __instance)
            {
                if (!tcenabled) return true;
                HookArm s = __instance;
                if (s.anim != s.model.GetComponent<Animator>())
                {
                    Destroy(s.GetComponent<RigBuilder>());
                    Destroy(s.anim);
                    s.anim = s.model.GetComponent<Animator>();
                }
                s.hand.transform.localPosition = new Vector3(-0.00194f, 0.00484f, -0.00016f);
                s.aud.volume = 0.7f;
                if (!MonoSingleton<OptionsManager>.Instance || MonoSingleton<OptionsManager>.Instance.paused)
                {
                    return false;
                }
                if (!s.equipped || MonoSingleton<FistControl>.Instance.shopping || !MonoSingleton<FistControl>.Instance.activated)
                {
                    if (s.state != HookState.Ready || s.returning)
                    {
                        s.Cancel();
                    }
                    s.model.SetActive(false);
                    return false;
                }
                if (MonoSingleton<InputManager>.Instance.InputSource.Hook.WasPerformedThisFrame)
                {
                    if (s.state == HookState.Pulling)
                    {
                        s.StopThrow(0f, false);
                    }
                    else if (s.cooldown <= 0f)
                    {
                        s.ResetTraversals();
                        s.cooldown = 0.5f;
                        s.model.SetActive(true);
                        if (!s.forcingFistControl)
                        {
                            if (MonoSingleton<FistControl>.Instance.currentPunch)
                            {
                                MonoSingleton<FistControl>.Instance.currentPunch.CancelAttack();
                            }
                            MonoSingleton<FistControl>.Instance.forceNoHold++;
                            s.forcingFistControl = true;
                            MonoSingleton<FistControl>.Instance.transform.localRotation = Quaternion.identity;
                            if (MonoSingleton<FistControl>.Instance.fistCooldown > 0.1f)
                            {
                                MonoSingleton<FistControl>.Instance.fistCooldown = 0.1f;
                            }
                        }
                        s.lr.enabled = true;
                        s.hookPoint = s.transform.position;
                        s.previousHookPoint = s.hookPoint;
                        if (s.targeter.CurrentTarget && s.targeter.IsAutoAimed)
                        {
                            s.throwDirection = (s.targeter.CurrentTarget.bounds.center - s.transform.position).normalized;
                        }
                        else
                        {
                            s.throwDirection = s.transform.forward;
                        }
                        s.returning = false;
                        if (s.caughtObjects.Count > 0)
                        {
                            foreach (Rigidbody rigidbody in s.caughtObjects)
                            {
                                if (rigidbody)
                                {
                                    rigidbody.velocity = (MonoSingleton<NewMovement>.Instance.transform.position - rigidbody.transform.position).normalized * (100f + s.returnDistance / 2f);
                                }
                            }
                            s.caughtObjects.Clear();
                        }
                        s.state = HookState.Throwing;
                        s.lightTarget = false;
                        s.throwWarp = 1f;
                        s.anim.Play("Throw");
                        s.inspectLr.enabled = false;
                        /*s.hand.transform.localPosition = new Vector3(0.09f, -0.051f, 0.045f);
                        if (MonoSingleton<CameraController>.Instance.defaultFov > 105f)
                        {
                            s.hand.transform.localPosition += new Vector3(0.225f * ((MonoSingleton<CameraController>.Instance.defaultFov - 105f) / 55f), -0.25f * ((MonoSingleton<CameraController>.Instance.defaultFov - 105f) / 55f), 0.05f * ((MonoSingleton<CameraController>.Instance.defaultFov - 105f) / 55f));
                        }*/
                        s.caughtPoint = Vector3.zero;
                        s.caughtTransform = null;
                        s.caughtCollider = null;
                        s.caughtEid = null;
                        Instantiate<GameObject>(s.throwSound);
                        s.aud.clip = s.throwLoop;
                        s.aud.panStereo = 0f;
                        s.aud.Play(true);
                        s.aud.SetPitch(UnityEngine.Random.Range(0.9f, 1.1f));
                        s.semiBlocked = 0f;
                        MonoSingleton<RumbleManager>.Instance.SetVibrationTracked(RumbleProperties.WhiplashThrow, s.model);
                    }
                }
                if (s.cooldown != 0f)
                {
                    s.cooldown = Mathf.MoveTowards(s.cooldown, 0f, Time.deltaTime);
                }
                if (s.lr.enabled || s.lineRendererPortalHelper)
                {
                    s.UpdateLineRendererPositions();
                }
                if (s.state == HookState.Pulling && !s.lightTarget && MonoSingleton<InputManager>.Instance.InputSource.Jump.WasPerformedThisFrame)
                {
                    if (MonoSingleton<NewMovement>.Instance.rb.velocity.y < 1f)
                    {
                        MonoSingleton<NewMovement>.Instance.rb.velocity = new Vector3(MonoSingleton<NewMovement>.Instance.rb.velocity.x, 1f, MonoSingleton<NewMovement>.Instance.rb.velocity.z);
                    }
                    MonoSingleton<NewMovement>.Instance.rb.velocity = Vector3.ClampMagnitude(MonoSingleton<NewMovement>.Instance.rb.velocity, 30f);
                    if (!MonoSingleton<NewMovement>.Instance.gc.touchingGround && !Physics.Raycast(MonoSingleton<NewMovement>.Instance.gc.transform.position, Vector3.down, 1.5f, LayerMaskDefaults.Get(LMD.EnvironmentAndBigEnemies)))
                    {
                        MonoSingleton<NewMovement>.Instance.rb.AddForce(Vector3.up * 15f, (UnityEngine.ForceMode)2);
                    }
                    else if (!MonoSingleton<NewMovement>.Instance.jumping)
                    {
                        MonoSingleton<NewMovement>.Instance.Jump();
                    }
                    s.StopThrow(1f, false);
                }
                if (MonoSingleton<FistControl>.Instance.currentPunch && MonoSingleton<FistControl>.Instance.currentPunch.holding && s.forcingFistControl)
                {
                    MonoSingleton<FistControl>.Instance.currentPunch.heldItem.transform.position = s.hook.position + s.hook.up * 0.2f;
                    if (s.state != HookState.Ready || s.returning)
                    {
                        MonoSingleton<FistControl>.Instance.heldObject.hooked = true;
                        if (MonoSingleton<FistControl>.Instance.heldObject.gameObject.layer != 22)
                        {
                            Transform[] componentsInChildren = MonoSingleton<FistControl>.Instance.heldObject.GetComponentsInChildren<Transform>();
                            for (int i = 0; i < componentsInChildren.Length; i++)
                            {
                                componentsInChildren[i].gameObject.layer = 22;
                            }
                            return false;
                        }
                    }
                    else
                    {
                        MonoSingleton<FistControl>.Instance.heldObject.hooked = false;
                        if (MonoSingleton<FistControl>.Instance.heldObject.gameObject.layer != 13)
                        {
                            Transform[] componentsInChildren = MonoSingleton<FistControl>.Instance.heldObject.GetComponentsInChildren<Transform>();
                            for (int i = 0; i < componentsInChildren.Length; i++)
                            {
                                componentsInChildren[i].gameObject.layer = 13;
                            }
                        }
                    }
                }
                return false;
            }
            // Part 2. The saga continues.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(HookArm), "StopThrow")]
            public static bool FixingHakitaStupidHardcodedShitPart2(HookArm __instance, float animationTime = 0f, bool sparks = false)
            {
                if (!tcenabled) return true;
                float animTime = animationTime;
                HookArm s = __instance;
                MonoSingleton<RumbleManager>.Instance.StopVibration(RumbleProperties.WhiplashThrow);
                MonoSingleton<RumbleManager>.Instance.StopVibration(RumbleProperties.WhiplashPull);
                if (animationTime == 0f)
                {
                    Instantiate<GameObject>(s.pullSound);
                    s.aud.clip = s.pullLoop;
                    s.aud.SetPitch(UnityEngine.Random.Range(0.9f, 1.1f));
                    s.aud.panStereo = -0.5f;
                    s.aud.Play(true);
                }
                else
                {
                    Instantiate<GameObject>(s.pullDoneSound);
                }
                if (s.forcingGroundCheck)
                {
                    s.StopForceGroundCheck();
                }
                if (s.lightTarget)
                {
                    if (s.enemyGroundCheck)
                    {
                        s.enemyGroundCheck.StopForceOff();
                    }
                    s.lightTarget = false;
                    s.enemyGroundCheck = null;
                    s.enemyRigidbody = null;
                }
                if (s.caughtEid)
                {
                    s.caughtEid.hooked = false;
                    s.caughtEid = null;
                }
                if (s.caughtHook)
                {
                    s.caughtHook.Unhooked();
                    s.caughtHook = null;
                }
                if (sparks)
                {
                    Instantiate<GameObject>(s.clinkSparks, s.hookPoint, Quaternion.LookRotation(s.transform.position - s.hookPoint));
                }
                s.state = HookState.Ready;
                s.anim.Play("Pull");
                s.returnDistance = Mathf.Max(Vector3.Distance(s.transform.position, s.hookPoint), 25f);
                s.returning = true;
                s.throwWarp = 0f;
                if (s.currentWoosh)
                {
                    Destroy(s.currentWoosh);
                }
                return false;
            }

            // Part 3 of the trilogy, and ~800 lines long. Peter Jackson would be proud.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(HookArm), "FixedUpdate")]
            public static bool FixFuckingStupidWhiplashShit3(HookArm __instance)
            {
                if (!tcenabled) return true;
                HookArm s = __instance;
                if (s.caughtGrenade && s.caughtGrenade.playerRiding)
                {
                    if (s.caughtObjects.Contains(s.caughtGrenade.rb))
                    {
                        s.caughtGrenade.hooked = false;
                        s.caughtObjects.Remove(s.caughtGrenade.rb);
                    }
                    else
                    {
                        s.caughtObjects.Clear();
                    }
                    s.caughtGrenade = null;
                }
                if (s.state == HookState.Ready && s.returning)
                {
                    Vector3 vector = s.hookPoint;
                    if (s.portalTraversals.Count > 0)
                    {
                        s.RecalculateThrowingIntersections(true);
                    }
                    float num = Time.fixedDeltaTime * (100f + s.returnDistance / 2f);
                    while (num > 0f)
                    {
                        Vector3 vector2 = s.hand.position;
                        if (s.portalTraversals.Count > 0)
                        {
                            List<PortalTraversalV2> list = s.portalTraversals;
                            vector2 = list[list.Count - 1].exitPoint;
                        }
                        float num2 = Vector3.Distance(s.hookPoint, vector2);
                        if (num2 <= num && s.portalTraversals.Count > 0)
                        {
                            num -= num2;
                            List<PortalTraversalV2> list2 = s.portalTraversals;
                            PortalTraversalV2 portalTraversalV = list2[list2.Count - 1];
                            s.hookPoint = portalTraversalV.entrancePoint;
                            s.throwDirection = portalTraversalV.entranceDirection;
                            s.portalTraversals.RemoveAt(s.portalTraversals.Count - 1);
                            if (s.lineRendererPortalHelper != null)
                            {
                                s.lineRendererPortalHelper.UpdateTraversals(s.portalTraversals);
                            }
                            if (s.portalTraversals.Count > 0)
                            {
                                s.RecalculateThrowingIntersections(true);
                            }
                        }
                        else
                        {
                            s.hookPoint = Vector3.MoveTowards(s.hookPoint, vector2, num);
                            num = 0f;
                        }
                    }
                    for (int i = s.caughtObjects.Count - 1; i >= 0; i--)
                    {
                        if (s.caughtObjects[i] != null)
                        {
                            s.caughtObjects[i].position = s.hookPoint;
                        }
                        else
                        {
                            s.caughtObjects.RemoveAt(i);
                        }
                    }
                    if (s.hookPoint == s.hand.position && s.portalTraversals.Count == 0)
                    {
                        s.lr.enabled = false;
                        s.returning = false;
                        s.anim.Play("Catch");
                        Instantiate<GameObject>(s.catchSound);
                        s.aud.Stop();
                        s.ResetTraversals();
                        if (s.caughtObjects.Count > 0)
                        {
                            for (int j = s.caughtObjects.Count - 1; j >= 0; j--)
                            {
                                if (s.caughtObjects[j] != null)
                                {
                                    Grenade grenade;
                                    if (s.caughtObjects[j].TryGetComponent<Grenade>(out grenade))
                                    {
                                        NewMovement instance = MonoSingleton<NewMovement>.Instance;
                                        Vector3 position = instance.transform.position;
                                        grenade.transform.position = position;
                                        grenade.hooked = false;
                                        grenade.ignoreEnemyType.Clear();
                                        if (grenade.rocket && !instance.ridingRocket && Vector3.Angle(instance.rb.GetGravityDirection(), vector - position) < 45f)
                                        {
                                            grenade.PlayerRideStart();
                                        }
                                        else
                                        {
                                            grenade.Explode(false, false, grenade.rocket && !instance.gc.onGround, 1f, false, null, true);
                                        }
                                    }
                                    else
                                    {
                                        s.caughtObjects[j].velocity = Vector3.zero;
                                    }
                                }
                            }
                            s.caughtObjects.Clear();
                        }
                        s.caughtGrenade = null;
                        s.caughtCannonball = null;
                    }
                }
                Vector3 vector3 = -MonoSingleton<NewMovement>.Instance.rb.GetGravityDirection();
                Vector3 vector5;
                if (s.state == HookState.Throwing)
                {
                    if (!MonoSingleton<InputManager>.Instance.InputSource.Hook.IsPressed && (s.cooldown <= 0.1f || s.caughtObjects.Count > 0))
                    {
                        s.StopThrow(0f, false);
                    }
                    else
                    {
                        float num3 = 250f * Time.fixedDeltaTime;
                        bool flag = false;
                        PhysicsCastResult physicsCastResult;
                        PortalTraversalV2[] array;
                        Vector3 vector4;
                        if (PortalPhysicsV2.Raycast(s.hookPoint, s.throwDirection, num3, s.enviroMask, out physicsCastResult, out array, out vector4, (QueryTriggerInteraction)1))
                        {
                            flag = true;
                            num3 = physicsCastResult.distance;
                        }
                        else if (array.Length != 0)
                        {
                            PortalTraversalV2 portalTraversalV2 = array[0];
                            s.portalTraversals.Add(portalTraversalV2);
                            s.TraversePortal(portalTraversalV2);
                        }
                        RaycastHit[] array2 = Physics.SphereCastAll(s.hookPoint, Mathf.Min(Vector3.Distance(s.transform.position, s.hookPoint) / 15f, 5f), s.throwDirection, num3, s.throwMask, (QueryTriggerInteraction)2);
                        Array.Sort<RaycastHit>(array2, (RaycastHit x, RaycastHit y) => x.distance.CompareTo(y.distance));
                        bool flag2 = false;
                        int k = 0;
                        while (k < array2.Length)
                        {
                            RaycastHit rhit = array2[k];
                            bool flag3 = false;
                            int layer = rhit.transform.gameObject.layer;
                            switch (layer)
                            {
                                case 10:
                                    {
                                        Coin coin;
                                        if (rhit.transform.gameObject.CompareTag("Coin") && rhit.transform.TryGetComponent<Coin>(out coin))
                                        {
                                            rhit.transform.position = s.hookPoint + s.throwDirection.normalized * rhit.distance;
                                            coin.Bounce();
                                            goto IL_1057;
                                        }
                                        goto IL_1057;
                                    }
                                case 11:
                                case 12:
                                    if (!Physics.Raycast(s.hookPoint, rhit.collider.bounds.center - s.hookPoint, Vector3.Distance(s.hookPoint, rhit.collider.bounds.center), s.enviroMask, (QueryTriggerInteraction)1))
                                    {
                                        s.caughtEid = rhit.transform.GetComponentInParent<EnemyIdentifier>();
                                        if (s.caughtEid && s.caughtEid.enemyType == EnemyType.Providence)
                                        {
                                            Drone drone = s.caughtEid.drone ? s.caughtEid.drone : s.caughtEid.GetComponent<Drone>();
                                            if (drone && !drone.CanBeHooked())
                                            {
                                                s.caughtEid.drone.RandomDodge(true);
                                                s.caughtEid = null;
                                                break;
                                            }
                                        }
                                        RaycastHit raycastHit;
                                        if (!s.caughtEid || (s.caughtEid.enemyType != EnemyType.MaliciousFace && s.caughtEid.enemyType != EnemyType.Gutterman && s.caughtEid.enemyType != EnemyType.HideousMass) || !s.caughtEid.dead || rhit.collider.Raycast(new Ray(s.hookPoint, s.throwDirection), out raycastHit, num3))
                                        {
                                            EnemyIdentifierIdentifier enemyIdentifierIdentifier;
                                            if (s.caughtEid == null && rhit.transform.TryGetComponent<EnemyIdentifierIdentifier>(out enemyIdentifierIdentifier))
                                            {
                                                s.caughtEid = enemyIdentifierIdentifier.eid;
                                            }
                                            if (s.caughtEid)
                                            {
                                                if (s.caughtEid.hookIgnore)
                                                {
                                                    s.caughtEid = null;
                                                    goto IL_1057;
                                                }
                                                if (s.caughtCannonball && s.caughtCannonball.hitEnemies.Contains(s.caughtEid))
                                                {
                                                    s.caughtEid = null;
                                                    s.StopThrow(0f, false);
                                                    return false;
                                                }
                                                if (s.caughtEid.blessed)
                                                {
                                                    s.caughtEid.hitter = "hook";
                                                    s.caughtEid.DeliverDamage(s.caughtEid.gameObject, Vector3.zero, rhit.point, 1f, false, 0f, null, false, false);
                                                    s.caughtEid = null;
                                                    break;
                                                }
                                                if (s.caughtEid.enemyType == EnemyType.Idol || s.caughtEid.enemyType == EnemyType.Deathcatcher)
                                                {
                                                    s.caughtEid.hitter = "hook";
                                                    s.caughtEid.DeliverDamage(s.caughtEid.gameObject, Vector3.zero, rhit.point, 1f, false, 0f, null, false, false);
                                                    Instantiate<GameObject>(s.clinkObjectSparks, rhit.point, Quaternion.LookRotation(rhit.normal));
                                                    break;
                                                }
                                                s.caughtEid.hitter = "hook";
                                                s.caughtEid.hooked = true;
                                                if (((s.caughtEid.enemyType != EnemyType.Drone && s.caughtEid.enemyType != EnemyType.Virtue && s.caughtEid.enemyType != EnemyType.Providence) || !s.caughtEid.dead) && s.caughtEid.enemyType != EnemyType.Stalker)
                                                {
                                                    s.caughtEid.DeliverDamage(s.caughtEid.gameObject, Vector3.zero, rhit.point, 0.2f, false, 0f, null, false, false);
                                                }
                                                if (s.caughtEid == null)
                                                {
                                                    return false;
                                                }
                                                if (MonoSingleton<FistControl>.Instance.heldObject)
                                                {
                                                    GameObject gameObject = rhit.transform.gameObject;
                                                    if (rhit.transform.gameObject.layer == 12)
                                                    {
                                                        EnemyIdentifierIdentifier componentInChildren = gameObject.GetComponentInChildren<EnemyIdentifierIdentifier>();
                                                        if (componentInChildren)
                                                        {
                                                            gameObject = componentInChildren.gameObject;
                                                        }
                                                    }
                                                    MonoSingleton<FistControl>.Instance.heldObject.SendMessage("HitWith", gameObject, (SendMessageOptions)1);
                                                    if (MonoSingleton<FistControl>.Instance.heldObject.dropOnHit)
                                                    {
                                                        MonoSingleton<FistControl>.Instance.currentPunch.ForceDrop();
                                                    }
                                                }
                                                if (s.caughtEid.dead)
                                                {
                                                    if (!s.deadIgnoreTypes.Contains(s.caughtEid.enemyType))
                                                    {
                                                        goto IL_1057;
                                                    }
                                                    if (s.caughtEid.enemyType == EnemyType.Virtue || s.lightEnemies.Contains(s.caughtEid.enemyType))
                                                    {
                                                        s.lightTarget = true;
                                                    }
                                                    s.caughtEid = null;
                                                }
                                                else if (s.lightEnemies.Contains(s.caughtEid.enemyType))
                                                {
                                                    s.lightTarget = true;
                                                }
                                            }
                                            flag2 = true;
                                            flag3 = true;
                                            s.caughtTransform = rhit.transform;
                                            s.hookPoint = rhit.collider.bounds.center;
                                            s.caughtPoint = s.hookPoint - s.caughtTransform.position;
                                            s.state = HookState.Caught;
                                            s.caughtCollider = rhit.collider;
                                            s.aud.Stop();
                                            Instantiate<GameObject>(s.hitSound, rhit.point, Quaternion.identity);
                                            goto IL_1057;
                                        }
                                        s.caughtEid = null;
                                    }
                                    break;
                                case 13:
                                case 15:
                                    goto IL_1057;
                                case 14:
                                    if (s.caughtObjects.Count >= 5 || !MonoSingleton<ObjectTracker>.Instance.HasTransform(rhit.transform) || !(rhit.collider.attachedRigidbody != null) || s.caughtObjects.Contains(rhit.collider.attachedRigidbody))
                                    {
                                        goto IL_1057;
                                    }
                                    if (s.caughtGrenade == null && MonoSingleton<ObjectTracker>.Instance.grenadeList.Count > 0 && MonoSingleton<ObjectTracker>.Instance.GetGrenade(rhit.transform) && MonoSingleton<ObjectTracker>.Instance.GetGrenade(rhit.transform).rocket && !MonoSingleton<ObjectTracker>.Instance.GetGrenade(rhit.transform).playerRiding)
                                    {
                                        s.caughtObjects.Add(rhit.collider.attachedRigidbody);
                                        Instantiate<GameObject>(s.clinkObjectSparks, rhit.point, Quaternion.LookRotation(rhit.normal));
                                        s.caughtGrenade = MonoSingleton<ObjectTracker>.Instance.GetGrenade(rhit.transform);
                                        s.caughtGrenade.rideable = true;
                                        s.caughtGrenade.hooked = true;
                                        s.caughtGrenade.ignoreEnemyType.Clear();
                                        goto IL_1057;
                                    }
                                    if (MonoSingleton<ObjectTracker>.Instance.cannonballList.Count > 0 && MonoSingleton<ObjectTracker>.Instance.GetCannonball(rhit.transform) && MonoSingleton<ObjectTracker>.Instance.GetCannonball(rhit.transform).physicsCannonball)
                                    {
                                        Cannonball cannonball = MonoSingleton<ObjectTracker>.Instance.GetCannonball(rhit.transform);
                                        s.caughtObjects.Add(rhit.collider.attachedRigidbody);
                                        Instantiate<GameObject>(s.clinkObjectSparks, rhit.point, Quaternion.LookRotation(rhit.normal));
                                        s.caughtCannonball = cannonball;
                                        cannonball.Unlaunch(true);
                                        cannonball.forceMaxSpeed = true;
                                        cannonball.InstaBreakDefenceCancel();
                                        goto IL_1057;
                                    }
                                    goto IL_1057;
                                case 16:
                                    {
                                        BulletCheck bulletCheck;
                                        if (rhit.collider.isTrigger && rhit.transform.TryGetComponent<BulletCheck>(out bulletCheck))
                                        {
                                            bulletCheck.ForceDodge();
                                        }
                                        flag3 = true;
                                        goto IL_1057;
                                    }
                                default:
                                    if (layer != 22)
                                    {
                                        if (layer == 26 && !rhit.collider.isTrigger)
                                        {
                                            s.StopThrow(0f, false);
                                            Instantiate<GameObject>(s.clinkSparks, rhit.point, Quaternion.LookRotation(rhit.normal));
                                            flag2 = true;
                                            flag3 = true;
                                            goto IL_1057;
                                        }
                                        goto IL_1057;
                                    }
                                    else
                                    {
                                        HookPoint hookPoint;
                                        if (rhit.transform.TryGetComponent<HookPoint>(out hookPoint))
                                        {
                                            if (hookPoint.active && Vector3.Distance(s.transform.position, rhit.transform.position) > 5f)
                                            {
                                                flag2 = true;
                                                flag3 = true;
                                                s.caughtTransform = rhit.transform;
                                                s.hookPoint = rhit.transform.position;
                                                s.caughtPoint = Vector3.zero;
                                                s.state = HookState.Caught;
                                                s.caughtCollider = rhit.collider;
                                                s.aud.Stop();
                                                s.caughtHook = hookPoint;
                                                hookPoint.Hooked();
                                                goto IL_1057;
                                            }
                                        }
                                        else if (MonoSingleton<FistControl>.Instance.currentPunch && !MonoSingleton<FistControl>.Instance.currentPunch.holding)
                                        {
                                            ItemIdentifier itemIdentifier;
                                            if (rhit.transform.TryGetComponent<ItemIdentifier>(out itemIdentifier))
                                            {
                                                if (Physics.Raycast(s.hookPoint, rhit.transform.position - s.hookPoint, Vector3.Distance(s.hookPoint, rhit.transform.position), s.enviroMask, (QueryTriggerInteraction)1))
                                                {
                                                    break;
                                                }
                                                if (itemIdentifier.infiniteSource)
                                                {
                                                    itemIdentifier = itemIdentifier.CreateCopy();
                                                }
                                                flag2 = true;
                                                if (itemIdentifier.ipz == null || (itemIdentifier.ipz.CheckDoorBounds(itemIdentifier.transform.position, s.previousHookPoint, false) && itemIdentifier.ipz.CheckDoorBounds(itemIdentifier.transform.position, s.transform.position, false)))
                                                {
                                                    MonoSingleton<FistControl>.Instance.currentPunch.ForceHold(itemIdentifier);
                                                }
                                                else
                                                {
                                                    s.ItemGrabError(rhit);
                                                }
                                                s.previousHookPoint = s.hookPoint;
                                            }
                                        }
                                        else
                                        {
                                            ItemPlaceZone[] components = rhit.transform.GetComponents<ItemPlaceZone>();
                                            bool flag4 = false;
                                            foreach (ItemPlaceZone itemPlaceZone in components)
                                            {
                                                if (itemPlaceZone.acceptedItemType == MonoSingleton<FistControl>.Instance.heldObject.itemType && !itemPlaceZone.CheckDoorBounds(itemPlaceZone.transform.position, s.previousHookPoint, true) && !itemPlaceZone.CheckDoorBounds(itemPlaceZone.transform.position, s.transform.position, true))
                                                {
                                                    flag4 = true;
                                                }
                                            }
                                            if (components.Length != 0)
                                            {
                                                if (Physics.Raycast(s.hookPoint, rhit.transform.position - s.hookPoint, Vector3.Distance(s.hookPoint, rhit.transform.position), s.enviroMask,  (QueryTriggerInteraction)1))
                                                {
                                                    break;
                                                }
                                                flag2 = true;
                                                if (!flag4)
                                                {
                                                    MonoSingleton<FistControl>.Instance.currentPunch.PlaceHeldObject(components, rhit.transform);
                                                }
                                                else
                                                {
                                                    s.ItemGrabError(rhit);
                                                }
                                                s.previousHookPoint = s.hookPoint;
                                            }
                                        }
                                        if (flag2)
                                        {
                                            flag3 = true;
                                            s.StopThrow(0f, false);
                                            goto IL_1057;
                                        }
                                        if (!Physics.Raycast(s.hookPoint, rhit.transform.position - s.hookPoint, Vector3.Distance(s.hookPoint, rhit.transform.position), s.enviroMask, (QueryTriggerInteraction)1))
                                        {
                                            flag3 = true;
                                            goto IL_1057;
                                        }
                                        goto IL_1057;
                                    }
                                    break;
                            }
                        IL_1091:
                            k++;
                            continue;
                        IL_1057:
                            if (flag3 && MonoSingleton<FistControl>.Instance.heldObject)
                            {
                                MonoSingleton<FistControl>.Instance.heldObject.SendMessage("HitWith", rhit.transform.gameObject, (SendMessageOptions)1);
                            }
                            if (!flag2)
                            {
                                goto IL_1091;
                            }
                            break;
                        }
                        Vector3 point = s.hookPoint;
                        if (flag && !flag2)
                        {
                            Breakable breakable;
                            if (physicsCastResult.transform.TryGetComponent<Breakable>(out breakable) && breakable.weak && !breakable.precisionOnly && !breakable.specialCaseOnly)
                            {
                                breakable.Break();
                            }
                            SandboxProp sandboxProp;
                            if (physicsCastResult.transform.gameObject.TryGetComponent<SandboxProp>(out sandboxProp) && sandboxProp.rigidbody)
                            {
                                sandboxProp.rigidbody.AddForceAtPosition(s.currentForward * -100f, physicsCastResult.point, (ForceMode)2);
                            }
                            else
                            {
                                Instantiate<GameObject>(s.clinkSparks, physicsCastResult.point, Quaternion.LookRotation(physicsCastResult.normal));
                            }
                            point = physicsCastResult.point;
                            s.StopThrow(0f, false);
                            flag2 = true;
                        }
                        if (!flag2 && s.GetTotalLineDistance() > 300f)
                        {
                            s.StopThrow(0f, false);
                        }
                        else if (!flag2)
                        {
                            s.hookPoint += s.throwDirection * num3;
                            point = s.hookPoint;
                            if (s.portalTraversals.Count > 0)
                            {
                                s.RecalculateThrowingIntersections(true);
                            }
                        }
                        for (int m = s.caughtObjects.Count - 1; m >= 0; m--)
                        {
                            if (s.caughtObjects[m] != null)
                            {
                                s.caughtObjects[m].position = point;
                                if (flag2)
                                {
                                    Grenade grenade2;
                                    if (s.caughtObjects[m].TryGetComponent<Grenade>(out grenade2))
                                    {
                                        if (s.caughtEid && grenade2.originEnemy && s.caughtEid == grenade2.originEnemy)
                                        {
                                            MonoSingleton<StyleHUD>.Instance.AddPoints(100, "ultrakill.rocketreturn", null, s.caughtEid, -1, "", "");
                                        }
                                        grenade2.hooked = false;
                                        grenade2.ignoreEnemyType.Clear();
                                        grenade2.Explode(false, false, false, 1f, false, null, false);
                                    }
                                    else
                                    {
                                        s.caughtObjects.RemoveAt(m);
                                    }
                                }
                            }
                            else
                            {
                                s.caughtObjects.RemoveAt(m);
                            }
                        }
                    }
                }
                else if (s.state == HookState.Caught)
                {
                    if (s.caughtEid != null && (s.caughtEid.dead || s.caughtEid.hookIgnore || s.caughtEid.blessed))
                    {
                        if (!s.caughtEid.dead || !s.deadIgnoreTypes.Contains(s.caughtEid.enemyType))
                        {
                            s.StopThrow(0f, false);
                            return false;
                        }
                        s.SolveDeadIgnore();
                    }
                    else
                    {
                        if (s.caughtTransform == null) { s.StopThrow(0f, false); return false; }
                        vector5 = s.GetNextCaughtPoint();
                        RaycastHit raycastHit2;
                        if (!s.caughtTransform || Physics.Raycast(s.hand.position, vector5 - s.hand.position, out raycastHit2, Vector3.Distance(s.hand.position, vector5), s.enviroMask, (QueryTriggerInteraction)1))
                        {
                            s.StopThrow(0f, false);
                            return false;
                        }
                    }
                    s.hookPoint = s.caughtTransform.position + s.caughtPoint;
                    if (s.portalTraversals.Count > 0 && !s.RecalculatePortalIntersections(true))
                    {
                        s.StopThrow(0f, false);
                        return false;
                    }
                    if (!MonoSingleton<InputManager>.Instance.InputSource.Hook.IsPressed)
                    {
                        s.anim.Play("Pull");
                        //s.hand.transform.localPosition = new Vector3(-0.015f, 0.071f, 0.04f);
                        s.state = HookState.Pulling;
                        MonoSingleton<RumbleManager>.Instance.SetVibrationTracked(RumbleProperties.WhiplashPull, s.model);
                        s.currentWoosh = Instantiate<GameObject>(s.wooshSound);
                        Instantiate<GameObject>(s.pullSound);
                        s.aud.clip = s.pullLoop;
                        s.aud.SetPitch(UnityEngine.Random.Range(0.9f, 1.1f));
                        s.aud.panStereo = -0.5f;
                        s.aud.Play(true);
                        if (s.caughtHook && s.caughtHook.type == hookPointType.Switch)
                        {
                            s.caughtHook.SwitchPulled();
                            if (!MonoSingleton<NewMovement>.Instance.gc.touchingGround)
                            {
                                if (MonoSingleton<UnderwaterController>.Instance.inWater)
                                {
                                    MonoSingleton<NewMovement>.Instance.rb.velocity = Vector3.zero;
                                }
                                else
                                {
                                    MonoSingleton<NewMovement>.Instance.rb.velocity = vector3 * 15f;
                                }
                            }
                            s.StopThrow(0f, false);
                        }
                        else if (!s.forcingGroundCheck && !s.lightTarget)
                        {
                            s.ForceGroundCheck();
                        }
                        else if (s.lightTarget)
                        {
                            Rigidbody rigidbody;
                            if (s.caughtEid)
                            {
                                if (s.enemyGroundCheck != null)
                                {
                                    s.enemyGroundCheck.StopForceOff();
                                }
                                s.enemyGroundCheck = s.caughtEid.gce;
                                if (s.enemyGroundCheck)
                                {
                                    s.enemyGroundCheck.ForceOff();
                                }
                                s.enemyRigidbody = s.caughtEid.GetComponent<Rigidbody>();
                            }
                            else if (s.caughtTransform.TryGetComponent<Rigidbody>(out rigidbody))
                            {
                                s.enemyRigidbody = rigidbody;
                            }
                            else
                            {
                                s.StopThrow(0f, false);
                            }
                            if (!MonoSingleton<NewMovement>.Instance.gc.touchingGround)
                            {
                                if (!MonoSingleton<UnderwaterController>.Instance.inWater)
                                {
                                    MonoSingleton<NewMovement>.Instance.rb.velocity = vector3 * 15f;
                                }
                                else
                                {
                                    MonoSingleton<NewMovement>.Instance.rb.velocity = vector3 * 5f;
                                }
                            }
                        }
                    }
                }
                if (s.state != HookState.Pulling)
                {
                    s.beingPulled = false;
                    return false;
                }
                if (!s.caughtTransform || !s.caughtCollider)
                {
                    s.StopThrow(1f, false);
                    return false;
                }
                vector5 = s.GetNextCaughtPoint();
                Vector3 vector6 = vector5 - s.transform.position;
                RaycastHit raycastHit3;
                if (Physics.Raycast(s.transform.position, vector6.normalized, out raycastHit3, vector6.magnitude, s.enviroMask, (QueryTriggerInteraction)1))
                {
                    bool flag5 = true;
                    EnemyIdentifier component = raycastHit3.transform.GetComponent<EnemyIdentifier>();
                    if (component && component.blessed)
                    {
                        flag5 = false;
                    }
                    if (flag5)
                    {
                        s.StopThrow(1f, false);
                        return false;
                    }
                }
                if (s.caughtEid != null && (s.caughtEid.dead || s.caughtEid.hookIgnore || s.caughtEid.blessed))
                {
                    if (!s.caughtEid.dead || !s.deadIgnoreTypes.Contains(s.caughtEid.enemyType))
                    {
                        s.StopThrow(1f, false);
                        return false;
                    }
                    s.SolveDeadIgnore();
                }
                if (s.caughtEid && !MonoSingleton<UnderwaterController>.Instance.inWater && (!MonoSingleton<AssistController>.Instance || !MonoSingleton<AssistController>.Instance.majorEnabled || !MonoSingleton<AssistController>.Instance.disableWhiplashHardDamage))
                {
                    if (MonoSingleton<NewMovement>.Instance.antiHp + Time.fixedDeltaTime * 66f <= 50f)
                    {
                        MonoSingleton<NewMovement>.Instance.ForceAddAntiHP(Time.fixedDeltaTime * 66f, true, true, true, false);
                    }
                    else if (MonoSingleton<NewMovement>.Instance.antiHp <= 50f)
                    {
                        MonoSingleton<NewMovement>.Instance.ForceAntiHP(50f, true, true, true, false);
                    }
                }
                Vector3 vector7 = s.playerCollider.ClosestPoint(s.hookPoint);
                Collider collider = s.caughtCollider;
                RaycastHit raycastHit4;
                if (Physics.Raycast(s.transform.position, s.caughtCollider.bounds.center - s.transform.position, out raycastHit4, Vector3.Distance(s.caughtCollider.bounds.center, s.transform.position), s.enemyMask))
                {
                    collider = raycastHit4.collider;
                }
                if (Vector3.Distance(vector7, collider.ClosestPoint(vector7)) < 0.25f || (!s.lightTarget && Vector3.Distance(vector7 + MonoSingleton<NewMovement>.Instance.rb.velocity * Time.fixedDeltaTime, collider.ClosestPoint(vector7)) < 0.25f))
                {
                    if (!s.lightTarget && Vector3.Distance(vector7, collider.ClosestPoint(vector7)) >= 0.25f)
                    {
                        Rigidbody rb = MonoSingleton<NewMovement>.Instance.rb;
                        Vector3 vector8 = collider.ClosestPoint(vector7);
                        Vector3 vector4 = MonoSingleton<NewMovement>.Instance.rb.velocity;
                        rb.MovePosition(vector8 - vector4.normalized * 0.25f);
                    }
                    if (s.enemyRigidbody)
                    {
                        if (s.enemyGroundCheck == null || s.enemyGroundCheck.touchingGround || (s.caughtEid && s.caughtEid.underwater) || s.caughtEid.enemyType == EnemyType.Mannequin)
                        {
                            s.enemyRigidbody.velocity = Vector3.zero;
                        }
                        else
                        {
                            s.enemyRigidbody.velocity = vector3 * 15f;
                        }
                    }
                    bool flag6 = false;
                    if (s.caughtHook)
                    {
                        Vector3 vector4;
                        if (s.caughtHook.type == hookPointType.Slingshot)
                        {
                            flag6 = true;
                            if (s.caughtHook.slingShotForce != 0f)
                            {
                                Rigidbody rb2 = MonoSingleton<NewMovement>.Instance.rb;
                                float slingShotForce = s.caughtHook.slingShotForce;
                                vector4 = MonoSingleton<NewMovement>.Instance.rb.velocity;
                                rb2.velocity = slingShotForce * vector4.normalized;
                            }
                        }
                        HookPoint hookPoint2 = s.caughtHook;
                        vector4 = MonoSingleton<NewMovement>.Instance.rb.velocity;
                        hookPoint2.Reached(vector4.normalized);
                    }
                    s.StopThrow(1f, false);
                    float num4 = Vector3.Dot(s.hookPoint - s.transform.position, vector3);
                    if (!MonoSingleton<NewMovement>.Instance.gc.touchingGround && !flag6)
                    {
                        if (MonoSingleton<UnderwaterController>.Instance.inWater)
                        {
                            MonoSingleton<NewMovement>.Instance.rb.velocity = Vector3.zero;
                            return false;
                        }
                        if (s.transform.position.y < s.hookPoint.y)
                        {
                            MonoSingleton<NewMovement>.Instance.rb.velocity = vector3 * (15f + num4);
                            return false;
                        }
                        MonoSingleton<NewMovement>.Instance.rb.velocity = vector3 * 15f;
                    }
                    return false;
                }
                if (s.caughtEid && s.enemyRigidbody && s.caughtEid.enemyType == EnemyType.Drone)
                {
                    if (s.enemyRigidbody.isKinematic)
                    {
                        s.lightTarget = false;
                    }
                    else
                    {
                        s.lightTarget = true;
                    }
                }
                if (s.lightTarget && s.forcingGroundCheck)
                {
                    s.StopForceGroundCheck();
                }
                else if (!s.lightTarget && !s.forcingGroundCheck)
                {
                    s.ForceGroundCheck();
                }
                s.hookPoint = s.caughtTransform.position + s.caughtPoint;
                if (s.portalTraversals.Count > 0 && !s.RecalculatePortalIntersections(true))
                {
                    s.StopThrow(1f, false);
                    return false;
                }
                if (s.lightTarget)
                {
                    if (!s.enemyRigidbody)
                    {
                        s.StopThrow(1f, false);
                        return false;
                    }
                    Vector3 vector9 = MonoSingleton<NewMovement>.Instance.transform.position;
                    bool flag7 = false;
                    Vector3 vector10 = MonoSingleton<CameraController>.Instance.transform.position - vector9;
                    if (s.portalTraversals.Count > 0)
                    {
                        flag7 = true;
                        List<PortalTraversalV2> list3 = s.portalTraversals;
                        PortalTraversalV2 portalTraversalV3 = list3[list3.Count - 1];
                        vector9 = portalTraversalV3.exitPoint;
                        Vector3 vector11 = s.caughtCollider.ClosestPoint(vector9) - s.hookPoint;
                        if (Vector3.Distance(s.hookPoint, vector9) - vector11.magnitude <= 0.3f)
                        {
                            s.hookPoint = portalTraversalV3.entrancePoint;
                            s.throwDirection = portalTraversalV3.entranceDirection;
                            s.portalTraversals.RemoveAt(s.portalTraversals.Count - 1);
                            if (s.lineRendererPortalHelper != null)
                            {
                                s.lineRendererPortalHelper.UpdateTraversals(s.portalTraversals);
                            }
                            if (s.portalTraversals.Count > 0)
                            {
                                List<PortalTraversalV2> list4 = s.portalTraversals;
                                portalTraversalV3 = list4[list4.Count - 1];
                                vector9 = portalTraversalV3.exitPoint;
                            }
                            else
                            {
                                vector9 = MonoSingleton<NewMovement>.Instance.transform.position;
                                flag7 = false;
                            }
                            s.caughtTransform.position = s.hookPoint - s.caughtPoint;
                        }
                    }
                    Vector3 vector12 = vector9;
                    if (!flag7)
                    {
                        vector12 += vector10;
                    }
                    Vector3 vector4;
                    if (s.enemyGroundCheck != null)
                    {
                        Rigidbody rigidbody2 = s.enemyRigidbody;
                        vector4 = vector9 - s.hookPoint;
                        rigidbody2.velocity = vector4.normalized * 60f;
                        s.caughtEid.transform.LookAt(new Vector3(vector12.x, s.caughtEid.transform.position.y, vector12.z));
                        return false;
                    }
                    Rigidbody rigidbody3 = s.enemyRigidbody;
                    vector4 = vector12 - s.hookPoint;
                    rigidbody3.velocity = vector4.normalized * 60f;
                    if (s.caughtEid)
                    {
                        s.caughtEid.transform.LookAt(vector12);
                        return false;
                    }
                    s.caughtTransform.LookAt(vector12);
                    return false;
                }
                else
                {
                    s.hookPoint = s.caughtTransform.position + s.caughtPoint;
                    s.beingPulled = true;
                    if (MonoSingleton<NewMovement>.Instance.boost && !MonoSingleton<NewMovement>.Instance.sliding)
                    {
                        return false;
                    }
                    vector5 = s.hookPoint;
                    List<PortalTraversalV2> list5 = s.portalTraversals;
                    if (list5 != null && list5.Count > 0)
                    {
                        PortalTraversalV2 portalTraversalV4 = s.portalTraversals[0];
                        vector5 = portalTraversalV4.entrancePoint;
                        vector5 += portalTraversalV4.entranceDirection * 1f;
                    }
                    Rigidbody rb3 = MonoSingleton<NewMovement>.Instance.rb;
                    Vector3 vector4 = vector5 - MonoSingleton<NewMovement>.Instance.transform.position;
                    rb3.velocity = vector4.normalized * 60f;
                    return false;
                }
                return true;
            }
        }

        // V1 takes dance lessons.
        [HarmonyPatch]
        public static class PlayerAnimPatches
        {

            // You spin me right round, baby, right round. Not anymore.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(PlayerAnimations), nameof(PlayerAnimations.LateUpdate))]
            public static void FixRotationJank(PlayerAnimations __instance)
            {
                if (!__instance.nm.boost && !__instance.nm.sliding)
                {
                    __instance.transform.localRotation = Quaternion.identity;
                }
            }

            // New animator, who dis.
            [HarmonyPostfix]
            [HarmonyPatch(typeof(PlayerAnimations), nameof(PlayerAnimations.Start))]
            public static void ReplaceAnimator(PlayerAnimations __instance)
            {
                if (!tcenabled) return;
                PlayerAnimations anims = __instance;
                Destroy(anims.anim);
                anims.transform.GetChild(0).gameObject.SetActive(false);
                anims.transform.GetChild(1).gameObject.SetActive(false);
                GameObject newAnims = Instantiate(FetchFromBundle<GameObject>("Player/Mirror/v1_combined.prefab", true), anims.transform.position, anims.transform.rotation, anims.transform);
                newAnims.transform.localScale = Vector3.one * 0.87f;
                anims.anim = newAnims.GetComponent<Animator>();
                anims.transform.localRotation = Quaternion.identity;

                anims.head = newAnims.transform.Find("Stray/pelvis/Pelvis/spine_001/spine_002/spine_003/spine_004");
                anims.chest = newAnims.transform.Find("Stray/pelvis/Pelvis/spine_001");

                SetLayerRecursive(__instance.gameObject, LayerMask.LayerToName(__instance.gameObject.layer));
            }

            // Weapon fixed. Update successful. Please do not touch.
            [HarmonyPrefix, HarmonyPatch(typeof(PlayerAnimations), nameof(PlayerAnimations.UpdateWeapon))]
            [HarmonyPatch(new Type[] { })]
            public static bool UpdateWeaponFix(PlayerAnimations __instance)
            {
                if (!tcenabled) return true;
                PlayerAnimations anims = __instance;
                if (MonoSingleton<GunControl>.Instance == null || MonoSingleton<GunControl>.Instance.currentWeapon == null)
                {
                    return false;
                }
                int num = MonoSingleton<GunControl>.Instance.currentSlotIndex - 1;
                WeaponIdentifier weaponIdentifier;
                bool flag = MonoSingleton<GunControl>.Instance.currentWeapon.TryGetComponent<WeaponIdentifier>(out weaponIdentifier) && weaponIdentifier.alternateVersion;
                for (int i = 0; i < anims.weapons.Length; i++)
                {
                    anims.weapons[i].SetActive(i == num && !flag);
                    if (i < anims.altweapons.Length)
                    {
                        anims.altweapons[i].SetActive(i == num && flag);
                    }
                }
                anims.bigWeapon = num >= 1;
                anims.anim.SetBool("BigWeapon", anims.bigWeapon);
                return false;
            }

            // Swaps fists. Bring your own knuckles.
            [HarmonyPrefix, HarmonyPatch(typeof(PlayerAnimations), nameof(PlayerAnimations.Punch))]
            public static void PunchFistChange(PlayerAnimations __instance, float speed = 1)
            {
                if (!tcenabled) return;
                bool flag = false;
                if (speed < 0.75f) flag = true;
                if (flag)
                {
                    Transform t = __instance.anim.transform;
                    t.Find("Stray/SadRobot").gameObject.SetActive(true);
                    t.Find("Stray/Swordsmachine").gameObject.SetActive(false);
                }
                else
                {
                    Transform t = __instance.anim.transform;
                    t.Find("Stray/SadRobot").gameObject.SetActive(false);
                    t.Find("Stray/Swordsmachine").gameObject.SetActive(true);
                }
            }
        }

        // It's-a me, V1! (5-S platformer patches.)
        [HarmonyPatch]
        public static class PlatformerPatches
        {
            // No more spinning. The spinzone has been decommissioned.
            [HarmonyPrefix]
            [HarmonyPatch(typeof(SpinZone), nameof(SpinZone.OnEnable))]
            public static void SpinzoneRemove(SpinZone __instance)
            {
                if (!tcenabled) return;
                if (SceneHelper.CurrentScene == "Level 4-S") return;
                __instance.gameObject.AddComponent<StraySpinZone>().spinSound = __instance.spinSound;
                Destroy(__instance);
            }

            // ...and replaced with a NEW spinzone. Spin is eternal.
            public class StraySpinZone : MonoBehaviour 
            {
                List<EnemyIdentifier> hitEnemies = new List<EnemyIdentifier>();
                public bool interactedWithItem;
                public GameObject spinSound;
                // Nap time.
                public void OnDisable()
                {
                    this.interactedWithItem = false;
                    hitEnemies.Clear();
                }

                // It's alive! IT'S ALIVE!
                public void OnEnable()
                {
                    if (MonoSingleton<FistControl>.Instance.heldObject)
                    {
                        MonoSingleton<FistControl>.Instance.currentPunch.ForceThrow();
                    }
                }

                // You have entered the danger zone.
                public void OnTriggerEnter(Collider other)
                {
                    if (other.gameObject.layer == 10 || other.gameObject.layer == 11)
                    {
                        EnemyIdentifierIdentifier enemyIdentifierIdentifier;
                        if (other.TryGetComponent<EnemyIdentifierIdentifier>(out enemyIdentifierIdentifier) && enemyIdentifierIdentifier.eid && !enemyIdentifierIdentifier.eid.dead)
                        {
                            this.SpinEnemy(enemyIdentifierIdentifier.eid);
                            return;
                        }
                    }
                    else
                    {
                        EnemyIdentifier enemyIdentifier;
                        if ((other.gameObject.layer == 12 || other.gameObject.CompareTag("Armor")) && other.TryGetComponent<EnemyIdentifier>(out enemyIdentifier) && !enemyIdentifier.dead)
                        {
                            this.SpinEnemy(enemyIdentifier);
                            return;
                        }
                        Breakable breakable;
                        if (other.TryGetComponent<Breakable>(out breakable) && !breakable.precisionOnly && !breakable.specialCaseOnly)
                        {
                            breakable.Break();
                            return;
                        }
                        Glass glass;
                        if (other.TryGetComponent<Glass>(out glass))
                        {
                            glass.Shatter();
                            return;
                        }
                        if (other.gameObject.layer == 22 && !this.interactedWithItem)
                        {
                            ItemIdentifier component = other.GetComponent<ItemIdentifier>();
                            ItemPlaceZone[] components = other.GetComponents<ItemPlaceZone>();
                            if (MonoSingleton<FistControl>.Instance.heldObject && components != null && components.Length != 0)
                            {
                                this.interactedWithItem = true;
                                MonoSingleton<FistControl>.Instance.heldObject.SendMessage("PutDown", 1);
                                MonoSingleton<FistControl>.Instance.currentPunch.PlaceHeldObject(components, other.transform);
                                return;
                            }
                            if (!MonoSingleton<FistControl>.Instance.heldObject && component != null)
                            {
                                this.interactedWithItem = true;
                                component.SendMessage("PickUp", 1);
                                MonoSingleton<FistControl>.Instance.currentPunch.ForceHold(component);
                                if (MonoSingleton<PlayerTracker>.Instance.playerType == PlayerType.Platformer)
                                {
                                    MonoSingleton<PlatformerMovement>.Instance.CheckItem();
                                    return;
                                }
                            }
                            else if (MonoSingleton<FistControl>.Instance.heldObject)
                            {
                                MonoSingleton<FistControl>.Instance.heldObject.SendMessage("HitWith", other.gameObject, (SendMessageOptions)1);
                            }
                        }
                    }
                }

                // Spin to win. The enemy does not win.
                public void SpinEnemy(EnemyIdentifier eid)
                {
                    if (hitEnemies.Contains(eid)) return;
                    eid.hitter = "punch";
                    eid.DeliverDamage(eid.gameObject, Vector3.zero, eid.GetCenter().position, 0.1f, false, 0, null, false, false);
                    eid.hitter = "heavypunch";
                    eid.DeliverDamage(eid.gameObject, Vector3.zero, eid.GetCenter().position, 0.1f, false, 0, null, false, false);
                    eid.hitter = "clash";
                    eid.DeliverDamage(eid.gameObject, (eid.GetCenter().position - transform.position) * 1000, eid.GetCenter().position, 9.8f, false, 0, null, false, false);
                    Instantiate(this.spinSound);
                    hitEnemies.Add(eid);
                }
            }

            // Two more hits. Hit, hit. Done.
            [HarmonyPostfix]
            [HarmonyPatch(typeof(PlatformerMovement), nameof(PlatformerMovement.Respawn))]
            [HarmonyPatch(typeof(PlatformerMovement), nameof(PlatformerMovement.OnEnable))]
            public static void Add2Hits(PlatformerMovement __instance)
            {
                if (SceneHelper.CurrentScene != "Level 4-S" && tcenabled)
                {
                    __instance.extraHits = 2;
                    __instance.CheckProtector();
                }
            }


            // Plastic surgery for 3D models.
            [HarmonyPrefix, HarmonyPatch(typeof(PlatformerMovement), nameof(PlatformerMovement.Start))]
            public static bool ReplaceModel(PlatformerMovement __instance)
            {
                if (!tcenabled) return true;
                PlatformerMovement s = __instance;
                s.rb = s.GetComponent<Rigidbody>();
                s.aud = s.GetComponent<AudioSource>();
                s.playerCollider = s.GetComponent<CapsuleCollider>();
                s.anim = s.GetComponent<Animator>();
                Destroy(s.anim);
                Destroy(s.transform.GetChild(0).gameObject);
                GameObject newThing = Instantiate(FetchFromBundle<GameObject>("Player/Clash/ClashStray.prefab", true), s.transform.position, s.transform.rotation, s.transform);
                newThing.transform.localScale = new Vector3(3, 3, 3);
                s.playerModel = newThing.transform;
                s.anim = newThing.GetComponent<Animator>();
                s.difficulty = MonoSingleton<PrefsManager>.Instance.GetInt("difficulty", 0);
                s.smr = s.GetComponentInChildren<SkinnedMeshRenderer>();
                s.block = new MaterialPropertyBlock();
                s.transform.position = MonoSingleton<NewMovement>.Instance.gc.transform.position;
                s.rb.velocity = MonoSingleton<NewMovement>.Instance.rb.velocity;
                s.currentYPos = s.transform.position.y;
                if (PlayerTracker.Instance.pmov == null)
                {
                    PlayerTracker.Instance.currentPlatformerPlayerPrefab = s.transform.parent.gameObject;
                    PlayerTracker.Instance.pmov = s;
                    PlayerTracker.Instance.ChangeToPlatformer();
                }
                s.spinZone.GetComponent<SphereCollider>().radius = 0.75f;
                s.spinZone.GetComponent<SphereCollider>().center = new Vector3(0, 0.25f, 0);
                return false;
            }

            // A personal message to some wings. The wings know what they did.
            [HarmonyPrefix, HarmonyPatch(typeof(PlatformerMovement), nameof(PlatformerMovement.UpdateWings))]
            public static bool FuckYouAndYourStupidWings(PlatformerMovement __instance)
            {
                if (!tcenabled) return true;
                return false;
            }
        }

        // Cyber Grind: the treadmill of violence, now with Stray.
        [HarmonyPatch]
        public static class CybergrindPatches
        {
            // Adds STRAYMODE things to the Grind. Things!
            [HarmonyPrefix, HarmonyPatch(typeof(DirectoryTreeBrowser<AssetReferenceSoundtrackSong>), nameof(DirectoryTreeBrowser<AssetReferenceSoundtrackSong>.Awake))]
            public static void AddStraymodeThings(DirectoryTreeBrowser<AssetReferenceSoundtrackSong> __instance)
            {
                if (!tcenabled) return;
                DirectoryTreeBrowser<AssetReferenceSoundtrackSong> s1 = __instance;
                if (s1.TryGetComponent<CustomMusicSoundtrackBrowser>(out CustomMusicSoundtrackBrowser s))
                {
                    List<AssetReferenceSoundtrackSong> allTracks = new();
                    allTracks.AddRange(Tracks[0]);
                    allTracks.AddRange(Tracks[1]);
                    allTracks.AddRange(Tracks[2]);
                    SoundtrackFolder smFolder = new("<color=yellow>STRAYMODE</color>", allTracks);
                    s.levelFolders.AddRange(new List<SoundtrackFolder>() { smFolder });
                }
            }
        }
    }
}