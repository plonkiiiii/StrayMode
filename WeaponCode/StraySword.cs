// The sword. Got reworked to 'increase usage'. Please use the sword. The sword has feelings.
using static Straymode.MainCode;
using UnityEngine;
using System.Collections.Generic;
using ULTRAKILL.Cheats;
using UnityEngine.UI;
using Straymode.IdentifierCode;
using Straymode.InGameCode.CustomProjectiles;
using Straymode.InGameCode;

namespace Straymode.WeaponCode
{
    // Class is in session.
    public class StraySword : MonoBehaviour
    {
        public int variant = 1;

        public float fireRate = 0.5f, firerate2 = 0.4f;
        private float curFireRate = 0f;

        private int swing;

        public bool alternate = false;

        InputManager inman;

        PlayerInput insource;

        CameraController cc;

        Animator anim;

        private List<EnemyIdentifier> hitEnemies = new List<EnemyIdentifier>(0);

        public GameObject heatParticles, heatLight;

        public Slider chargeSlider, chargeSlider2;

        public GameObject Drill;

        public MeshRenderer sawRend;

        float timeDisabled, timeSpentDisabled;
        // Brb.
        void OnDisable()
        {
            if (boosters.Contains(variant))
                boosters.Remove(variant);
            timeDisabled = Time.time;
            speed = 0;
            heat = 0;
            if(variant == 2)
            telefragging = false;
        }

        // Lights on.
        void OnEnable()
        {
            timeSpentDisabled = Time.time - timeDisabled;
            if(!boosters.Contains(variant))
                boosters.Add(variant);
            if (chr != null && chr.GetPercentage() == 100) secondaryReady = true;
            if (curFireRate <= 0.33f)
            {
                curFireRate = 0.33f;
            }
            else
            {
                float rate = curFireRate;
                curFireRate = Mathf.Clamp(rate, 0.33f,1f);
            }
            swing = 0;
            heatParticles.SetActive(false);
            heatLight.SetActive(false);
            GetComponent<AudioSource>().pitch = 0.9f;
            swingCharge = 0;
        }
        private LayerMask environmentMask, hitMask;
        private Charge chr, chr2, chr3, chr4;

        ParticleSystem heatPart;

        float swingCharge = 0;

        ParticleSystem slashPart;

        // Day one. Let's do this.
        void Start()
        {
            if (variant == 1)
            {
                if (!charges.ContainsKey("sw0charge"))
                {
                    Charge ch1 = new Charge(0, 0, 1, true);
                    charges.Add("sw0charge", ch1);
                }
                if (charges.TryGetValue("sw0charge", out Charge ch)) chr = ch;
                //ch2
                if (!charges.ContainsKey("sw0heat"))
                {
                    Charge chh = new Charge(0, 0, 1, true);
                    charges.Add("sw0heat", chh);
                }
                if (charges.TryGetValue("sw0heat", out Charge chh2)) chr2 = chh2;
                //ch3
                if (!charges.ContainsKey("sw1heat"))
                {
                    Charge chh = new Charge(0, 0, 1, true);
                    charges.Add("sw1heat", chh);
                }
                if (charges.TryGetValue("sw1heat", out Charge chh3)) chr3 = chh3;
                //ch4
                if (!charges.ContainsKey("sw2heat"))
                {
                    Charge chh = new Charge(0, 0, 1, true);
                    charges.Add("sw2heat", chh);
                }
                if (charges.TryGetValue("sw2heat", out Charge chh4)) chr4 = chh4;

                chargeSlider.maxValue = 7f;
                chargeSlider2.maxValue = 7f;
            }
            if (variant == 2)
            {
                if (!charges.ContainsKey("sw1charge"))
                {
                    Charge ch1 = new Charge(0, 0, 1, true);
                    charges.Add("sw1charge", ch1);
                }
                if (charges.TryGetValue("sw1charge", out Charge ch)) chr = ch;
                //ch2
                if (!charges.ContainsKey("sw1heat"))
                {
                    Charge chh = new Charge(0, 0, 1, true);
                    charges.Add("sw1heat", chh);
                }
                if (charges.TryGetValue("sw1heat", out Charge chh2)) chr2 = chh2;
                //ch3
                if (!charges.ContainsKey("sw0heat"))
                {
                    Charge chh = new Charge(0, 0, 1, true);
                    charges.Add("sw0heat", chh);
                }
                if (charges.TryGetValue("sw0heat", out Charge chh3)) chr3 = chh3;
                //ch4
                if (!charges.ContainsKey("sw2heat"))
                {
                    Charge chh = new Charge(0, 0, 1, true);
                    charges.Add("sw2heat", chh);
                }
                if (charges.TryGetValue("sw2heat", out Charge chh4)) chr4 = chh4;

                chargeSlider.maxValue = 5f;
                chargeSlider2.maxValue = 5f;
            }
            if (variant == 3)
            {
                if (!charges.ContainsKey("sw3charge"))
                {
                    Charge ch1 = new Charge(0, 0, 1, true);
                    charges.Add("sw3charge", ch1);
                }
                if (charges.TryGetValue("sw3charge", out Charge ch)) chr = ch;
                //ch2
                if (!charges.ContainsKey("sw2heat"))
                {
                    Charge chh = new Charge(0, 0, 1, true);
                    charges.Add("sw2heat", chh);
                }
                if (charges.TryGetValue("sw2heat", out Charge chh2)) chr2 = chh2;
                //ch3
                if (!charges.ContainsKey("sw0heat"))
                {
                    Charge chh = new Charge(0, 0, 1, true);
                    charges.Add("sw0heat", chh);
                }
                if (charges.TryGetValue("sw0heat", out Charge chh3)) chr3 = chh3;
                //ch4
                if (!charges.ContainsKey("sw1heat"))
                {
                    Charge chh = new Charge(0, 0, 1, true);
                    charges.Add("sw1heat", chh);
                }
                if (charges.TryGetValue("sw1heat", out Charge chh4)) chr4 = chh4;

                chargeSlider.maxValue = 5f;
                chargeSlider2.maxValue = 5f;
            }

            inman = InputManager.Instance;
            insource = inman.InputSource;
            cc = CameraController.Instance;

            anim = GetComponent<Animator>();

            this.environmentMask = LayerMaskDefaults.Get(LMD.Environment);
            this.hitMask = LayerMaskDefaults.Get(LMD.EnemiesAndEnvironment);

            heatParticles.SetActive(false);
            heatLight.SetActive(false);

            chargeFill = chargeSlider.transform.Find("Fill Area/Fill").GetComponent<Image>();
            chargeFill2 = chargeSlider2.transform.Find("Fill Area/Fill").GetComponent<Image>();

            //sawRend = null;//change this to new rig// transform.Find("ArmU.R/ArmL.R/Hand.R/ChainswordModel/Sword/Chainsaw_Blade_0 (1)").GetComponent<MeshRenderer>();

            swords.Add(this);

            heatPart = heatParticles.transform.parent.GetComponentInChildren<ParticleSystem>();

            if(variant == 3) slashPart = transform.Find("Particle Holder/Particle (3)").GetComponent<ParticleSystem>();
        }
        void OnDestroy() => swords.Remove(this);
        Image chargeFill, chargeFill2;
        // Sword drip. Yellow, red, whatever matches your outfit.
        void SetColors()
        {
            chargeFill.color = ColorBlindSettings.Instance.variationColors[variant - 1];
            chargeFill2.color = ColorBlindSettings.Instance.variationColors[variant - 1]*0.5f;
        }
        bool secondaryReady = true;

        public GameObject overHeatPart;

        // God mode, but only for like half a second. Enjoy it.
        private void MakePlayerInvincible()
        {
            telefragging = true;
            tfTimer = 0.5f;
        }
        float heat = 0f;
        Material swordMat;
        float speed = 0;
        bool overHeated = false;
        // ~150 lines of sword thinking per frame. The sword is very thoughtful.
        void Update()
        {
            if(speed < Mathf.Clamp01(NewMovement.Instance.rb.velocity.magnitude / 60f))
                speed = Mathf.Clamp01(NewMovement.Instance.rb.velocity.magnitude / 60f);
            else
                speed = Mathf.MoveTowards(speed, Mathf.Clamp01(NewMovement.Instance.rb.velocity.magnitude / 60f), Time.deltaTime);
            if (HookArm.Instance != null && HookArm.Instance.beingPulled)
            {
                speed = Mathf.Min(speed, 0.5f);
            }
            float heat2 = 0f;
            if (speed > 0.33f)
            {
                heat2 = 0.5f;
            }
            if (speed > 0.66f)
            {
                heat2 = 1f;
            }
            if (chr2.amt <= 0 && overHeated)
            {
                Instantiate(FetchFromBundle<GameObject>("Weapons/Prefab/SwordDeny.prefab", true));
            }
            sawRend.material.SetFloat("SCROLLING", overHeated ? 0f : 1f);
            overHeated = chr2.amt > 0;
            if (overHeated) { heat2 = 0f; heat = 0f; }
            heat = Mathf.MoveTowards(heat, heat2, Time.deltaTime * 4);
            if(swingCharge > 0) { heat = swingCharge; }
            if (swordMat == null) swordMat = FetchFromBundle < Material >("Weapons/Material/SwordsMachineVertexLitSword.mat", true);
            swordMat.SetFloat("_EmissiveIntensity", heat*2);
            swordMat.SetFloat("_EmissiveSaturation", heat*1.25f);
            if (!OptionsManager.Instance.paused && !overHeated)
                transform.Find("NailLoop").GetComponent<AudioSource>().pitch = heat * 2f;
            else transform.Find("NailLoop").GetComponent<AudioSource>().pitch = 0;
            if(!overHeated)
            GetComponent<AudioSource>().pitch = 1 + heat;
            else GetComponent<AudioSource>().pitch = 0;
            heatLight.SetActive(heat2 > 0.5f);
            heatLight.GetComponent<Light>().intensity = 5*heat2;
            heatParticles.SetActive(heat2 >= 1f);
            overHeatPart.SetActive(overHeated);
            heatPart.emissionRate = 10 * heat;
            heatPart.startColor = Color.Lerp(Color.red, Color.white, heat);
            heatPart.transform.localScale = Vector3.one*(NewMovement.Instance.sliding?1f : 1.3f);
            if (chargeFill.color != ColorBlindSettings.Instance.variationColors[variant - 1]) SetColors();

            if (variant == 1)
            {
                chargeSlider.value = Mathf.Floor(7 - chr.amt);
                chargeSlider2.value = 7 - chr.amt;
            }
            if (variant == 2)
            {
                chargeSlider.value = Mathf.Floor(5 - chr.amt);
                chargeSlider2.value = 5 - chr.amt;
            }
            if (variant == 3)
            {
                if (swingCharge <= 0)
                {
                    chargeSlider.value = Mathf.Floor(5 - chr.amt);
                    chargeSlider2.value = 5 - chr.amt;
                }
                else
                {
                    chargeSlider.value = Mathf.Floor(swingCharge * 5);
                    chargeSlider2.value = swingCharge * 5;
                }
                slashPart.emissionRate = Mathf.Lerp(0, 10, swingCharge);
                anim.SetLayerWeight(1, swingCharge);
            }
            if (secondaryReady && chr.GetPercentage() < 100)
            {
                secondaryReady = false;
            }
            if(!secondaryReady && chr.GetPercentage() >= 100)
            {
                Instantiate(FetchFromBundle<GameObject>("Sounds/ChargeReadyPing.prefab", true));
                secondaryReady = true;
            }
            if (OptionsManager.Instance.paused)
                return;
            curFireRate = Mathf.MoveTowards(curFireRate, 0, Time.deltaTime*1);
            if (insource.Fire1.IsPressed && swingCharge <= 0)
            {
                if (curFireRate <= 0)
                {
                    Fire(0);
                }
            }
            if (curFireRate <= 0 & swing != 0)
            {
                GetComponent<AudioSource>().pitch = 0.9f;
                swing = 0;
            }
            if (variant == 1)
            {
                if (insource.Fire2.WasPerformedThisFrame)
                {
                    if (chr.amt > 0 && curSword != null && curSword.curEnemy != null)
                    {
                        curSword.Pull();
                        anim.SetTrigger("Grab");
                    }
                    if (chr.amt <= 0)
                    {
                        chr.SetToValue(7);
                        Fire(1);
                    }
                }
                if (chr.amt <= 0 && curSword != null && !NoWeaponCooldown.NoCooldown)
                {
                    curSword.Pull();
                    anim.SetTrigger("Grab");
                }
            }
            else if (variant == 2)
            {
                if (insource.Fire2.WasPerformedThisFrame)
                {
                    if (chr.amt <= 0)
                    {
                        Fire(2);
                    }
                }
            }
            else if (variant == 3)
            {
                if (chr.amt <= 0)
                {
                    if (insource.Fire2.IsPressed)
                    {
                        swingCharge += Time.deltaTime * 2f;
                        swingCharge = Mathf.Clamp01(swingCharge);
                    }
                    if(!insource.Fire2.IsPressed && swingCharge > 0f)
                    {
                        Fire(3);
                        chr.amt = 3 + swingCharge * 3;
                        swingCharge = 0;
                    }
                    if (!insource.Fire2.IsPressed && swingCharge <= 0.1f) swingCharge = 0f;
                }
            }
        }

        // ~350 lines of swinging a sword. Swordsmanship is a lifelong study.
        void Fire(int type = 0)
        {
            if (overHeated && type == 0) return;
            PlayerAnimations.Instance?.Shoot(1f);
            if (type == 0)
            {
                Instantiate(FetchFromBundle<GameObject>("Weapons/Prefab/SwordSwingLight.prefab", true), cc.transform.position, cc.transform.rotation);
                anim.SetTrigger(IsEven(swing) ? "Swing" : "Swing1");
                bool hitEnemy = false;
                RaycastHit[] hit = Physics.SphereCastAll(cc.transform.position, 1.5f + 1f*heat, cc.transform.forward, 4f + 1.5f*heat, this.hitMask);
                if (hit != null & hit.Length != 0)
                {
                    bool canHit = false;
                    foreach (RaycastHit hit1 in hit)
                    {
                        if (hit1.transform.TryGetComponent<EnemyIdentifierIdentifier>(out EnemyIdentifierIdentifier component))
                        {
                            if (component && component.eid)
                            {
                                canHit = true;
                                EnemyIdentifier eid = component.eid;
                                bool flag = false;
                                if (this.hitEnemies.Contains(eid))
                                {
                                    flag = true;
                                }
                                if (!flag)
                                {
                                    bool dead = eid.dead;
                                    if (!eid.dead)
                                    {
                                        hitEnemy = true;
                                    }
                                    Transform tf = null;
                                    if(eid.GetGoreZone())
                                    tf = eid.GetGoreZone().transform;
                                    eid.hitter = "straysword";
                                    if (!eid.hitterWeapons.Contains("straysword" + this.variant.ToString()))
                                    {
                                        eid.hitterWeapons.Add("straysword" + this.variant.ToString());
                                    }
                                    float dmgNum = 2.5f;
                                    if (speed > 0.33f)
                                    {
                                        dmgNum = 2.5f;
                                        overHeated = true;
                                        TimeController.Instance.TrueStop(0.25f);
                                        heat = 0;
                                        chr2.SetToValue(3.5f);
                                        if (chr3.amt < 1f)
                                            chr3.SetToValue(1f);
                                        if (chr4.amt < 1f)
                                            chr4.SetToValue(1f);
                                        NewMovement.Instance.Launch(-transform.forward * (float)(100f * (speed*3f) + 300f), 8f, false);
                                        Instantiate(FetchFromBundle<GameObject>("Projectiles/Explosion Wave.prefab", true), transform.position, transform.rotation);
                                    }
                                    if (speed > 0.66f)
                                    {
                                        dmgNum = 5f;
                                        overHeated = true;
                                        TimeController.Instance.TrueStop(0.5f);
                                        if (eid.FullName != "Idol")
                                        {
                                            eid.hitter = "heavypunch";
                                            eid.DeliverDamage(eid.gameObject, Vector3.zero, eid.GetCenter().position, 0.01f, false, 0, this.gameObject,
                                            false, false);
                                        }
                                        heat = 0;
                                        chr2.SetToValue(7);
                                        if (chr3.amt < 1f)
                                            chr3.SetToValue(1f);
                                        if (chr4.amt < 1f)
                                            chr4.SetToValue(1f);
                                    }
                                    eid.DeliverDamage(eid.gameObject, cc.transform.forward * 1000, hit1.point, dmgNum, false, 0, this.gameObject,
                                        false, false);
                                    if (!hitEnemies.Contains(eid))
                                        hitEnemies.Add(eid);
                                    if (eid.isGasolined)
                                        eid.StartBurning(5f);
                                    if (!eid.dead)
                                    {
                                        Instantiate(Fetch<GameObject>("Assets/Particles/Blood/BS Body.prefab"),
                                            cc.transform.position+cc.transform.forward*1.5f+cc.transform.right*1f
                                            , cc.transform.rotation, tf?tf:null).SetActive(true);
                                        Instantiate(Fetch<GameObject>("Assets/Particles/Blood/BS Body.prefab"),
                                            cc.transform.position + cc.transform.forward * 1.5f + cc.transform.right * -1f
                                            , cc.transform.rotation, tf ? tf : null).SetActive(true);
                                    }
                                    cc.CameraShake(0.25f);
                                }

                                if (eid.dead)
                                {
                                    if (eid.zombie != null)
                                        eid.zombie.ChestExplosion(true, false);
                                }
                            }
                        }
                        if (hit1.transform.TryGetComponent<Breakable>(out Breakable brk))
                        {
                            if ((!brk.unbreakable & brk.weak & !brk.precisionOnly) || brk.forceSawbladeable)
                            {
                                canHit = true;
                                brk.ForceBreak();
                            }
                        }
                        if (hit1.transform.TryGetComponent<Glass>(out Glass glass) && !glass.broken)
                        {
                            canHit = true;
                            glass.Shatter();
                        }
                        if (hit1.transform.TryGetComponent<Flammable>(out Flammable flm))
                        {
                            canHit = true;
                            flm.Burn(5, false);
                        }
                    }
                    if(canHit)
                        Instantiate(FetchFromBundle<GameObject>("Weapons/Prefab/SwordHit.prefab", true), cc.transform.position, cc.transform.rotation);
                }
                if (hitEnemy | NoWeaponCooldown.NoCooldown)
                {
                    GetComponent<AudioSource>().pitch = 1.2f;
                }
                else
                {
                    GetComponent<AudioSource>().pitch = 0.9f;
                }
                swing++;
                if (swing > 2) swing = 1;
                if (!NoWeaponCooldown.NoCooldown)
                    curFireRate = fireRate;
                else
                    curFireRate = fireRate;

                hitEnemies.Clear();
            }
            if (type == 1)
            {
                Instantiate(FetchFromBundle<GameObject>("Weapons/Prefab/SwordSwingLight.prefab", true), cc.transform.position, cc.transform.rotation);
                GameObject nail = Instantiate(FetchFromBundle<GameObject>("Projectiles/SwordDrill.prefab", true), cc.transform.position, cc.transform.rotation);
                bool flag = true;
                if (CameraFrustumTargeter.Instance.CurrentTarget && CameraFrustumTargeter.Instance.IsAutoAimed)
                {
                    flag = false;
                    nail.transform.LookAt(CameraFrustumTargeter.Instance.CurrentTarget.bounds.center);
                }
                nail.GetComponent<SwordDrill>().sourceWeapon = this.gameObject;
                nail.GetComponent<SwordDrill>().sourceSwd = this;
                if (curSword != null) { curSword.Break(); }
                curSword = nail.GetComponent<SwordDrill>();
                curSword.Invoke("Break", 7f);
                nail.GetComponent<Rigidbody>().velocity = nail.transform.forward * 125f + Vector3.up * (flag?10f:0f);
                nail.AddComponent<StraymodeWeaponID>();
                anim.SetTrigger("Throw");
                curFireRate = 0.25f;
            }
            if (type == 2)
            {

                Quaternion rotation = cc.transform.rotation;

                if (CameraFrustumTargeter.Instance.CurrentTarget != null && CameraFrustumTargeter.Instance.IsAutoAimed)
                {
                    rotation = Quaternion.LookRotation((CameraFrustumTargeter.Instance.CurrentTarget.bounds.center - cc.transform.position).normalized, Vector3.up);
                }

                EnemyIdentifier eid = null;
                EnemyIdentifierIdentifier eidid = null;
                PhysicsCastResult hit2;
                bool hitCast = false;
                bool hitWall = true;
                Vector3 direction = cc.transform.forward;
                if (CameraFrustumTargeter.Instance.CurrentTarget != null && CameraFrustumTargeter.Instance.IsAutoAimed)
                {
                    direction = (CameraFrustumTargeter.Instance.CurrentTarget.bounds.center - cc.transform.position).normalized;
                }
                if (PortalPhysicsV2.Raycast(cc.transform.position, direction, out hit2, 10000, this.hitMask))
                {
                    if (hit2.transform.CompareTag("Wall") || hit2.transform.CompareTag("Floor") || hit2.transform.CompareTag("Door") || hit2.transform.CompareTag("Glass") || hit2.transform.CompareTag("GlassFloor"))
                        hitWall = true;
                    hitCast = true;
                }
                if (!hitWall)
                if (PortalPhysicsV2.Raycast(hit2.point + direction * 2, direction, out hit2, 10000, this.hitMask))
                {
                    hitCast = true;
                }
                PhysicsCastResult[] hit = PortalPhysicsV2.SphereCastAll(cc.transform.position, direction, hitCast ? hit2.distance : 10000, 3f, this.hitMask, out PortalTraversalV2[] traversals, out Vector3 scaEndPoint);
                PhysicsCastResult enemyHit = new PhysicsCastResult();

                bool hitEnemy = false;
                float distance = 0;
                bool hitUnteleportableEnemy = false;
                bool hitSwordDrill = false;
                SwordDrill hitDrill = null;

                if (hit != null && hit.Length > 0)
                {
                    foreach (PhysicsCastResult hit1 in hit)
                    {
                        if (hit1.transform.TryGetComponent<EnemyIdentifierIdentifier>(out eidid))
                        {
                            eid = eidid.eid;
                        }
                        if (hit1.transform.TryGetComponent<EnemyIdentifier>(out EnemyIdentifier eid2))
                        {
                            eid = eid2;
                        }
                        if (eid)
                        {
                            if (!eid.dead)
                            {
                                Log(eid.FullName);
                                enemyHit = hit1;
                                hitEnemy = true;
                                distance = Vector3.Distance(eid.GetCenter().position, cc.transform.position);
                                if (curSword != null && curSword.curEnemy != null && curSword.curEnemy == eid)
                                {
                                    hitDrill = curSword;
                                    hitSwordDrill = true;
                                }

                                switch (eid.FullName)
                                {
                                    case "Minos":
                                        hitUnteleportableEnemy = true;
                                        break;
                                    case "Leviathan":
                                        hitUnteleportableEnemy = true;
                                        break;
                                }

                                if (eid.enemyType == EnemyType.Idol || eid.enemyType == EnemyType.Deathcatcher) continue;

                                break;
                            }
                        }
                    }
                }
                if (hitEnemy)
                {
                    chr.SetToValue(5);

                    Instantiate(FetchFromBundle<GameObject>("Weapons/Prefab/SwordSwingLight.prefab", true), cc.transform.position, rotation);
                    if (!hitUnteleportableEnemy)
                        Instantiate(FetchFromBundle<GameObject>("Stray Teleport Aura.prefab", true), NewMovement.Instance.transform.position, NewMovement.Instance.transform.rotation);
                    else
                    {
                        GameObject part = Instantiate(FetchFromBundle<GameObject>("Projectiles/SwordDrillBreakGreen.prefab", true), enemyHit.point, rotation);
                        part.transform.GetChild(0).GetComponent<LineRenderer>().SetPositions(new Vector3[2] { part.transform.position, NewMovement.Instance.playerCollider.bounds.center });
                    }
                    if (Debugging)
                        SendHudMessage("[Straymode] Distance to TeleTarget: " + distance, 0, false);
                    if (!hitUnteleportableEnemy)
                    {
                        if (eid.enemyType != EnemyType.Geryon)
                        {
                            if (Vector3.Distance(enemyHit.point, eid.GetCenter().position) > eid.GetComponent<Collider>().bounds.extents.magnitude)
                            {
                                NewMovement.Instance.transform.position = eid.GetComponent<Collider>().ClosestPointOnBounds(NewMovement.instance.transform.position);
                            }
                            else
                            {
                                NewMovement.Instance.transform.position = enemyHit.point;
                            }
                        }
                        else
                        {
                            if (eidid)
                            {
                                NewMovement.Instance.transform.position = eidid.GetComponent<Collider>().ClosestPoint(NewMovement.Instance.transform.position);
                            }
                            else
                            {
                                NewMovement.Instance.transform.position = enemyHit.point;
                            }
                        }
                        NewMovement.Instance.rb.velocity = new Vector3(0, 25, 0);
                        heat = 1;
                        MakePlayerInvincible();
                    }
                    
                    if (eid.enemyType != EnemyType.Idol && eid.enemyType != EnemyType.Deathcatcher)
                    {
                        eid.hitter = "punch";
                        eid.DeliverDamage(eid.gameObject, direction * 1000, eid.GetCenter().position, 0.1f, false, 0, this.gameObject,
                        false, false);
                    }
                    eid.hitter = "strayswordtele";
                    if (!eid.hitterWeapons.Contains("strayswordtele" + this.variant.ToString()))
                    {
                        eid.hitterWeapons.Add("strayswordtele" + this.variant.ToString());
                    }
                    eid.DeliverDamage(eid.gameObject, direction * 1000, enemyHit.point, 2f + (Mathf.Clamp(distance, 0, 50) / 10), false, 0, this.gameObject, false, false);
                    /*if (hitSwordDrill)
                    {
                        if (hitDrill != null)
                            hitDrill.Break();
                        eid.AfterShock();
                        eid.AfterShock();
                        StyleHUD.Instance.AddPoints(600, "<color=green>TELEDRILL</color>", this.gameObject, eid, 1, "", "");
                    }*/
                    if (eid.dead)
                    {
                        if (eid.zombie != null)
                            eid.zombie.ChestExplosion(true, false);
                    }
                    swing = 1;
                    for (int i = 0; i < 3; i++)
                    {
                        GameObject blood = Instantiate(Fetch<GameObject>("Assets/Particles/Blood/BS Head.prefab"),
                            cc.transform.position + new Vector3(Random.Range(-2f, 2f), Random.Range(-2f, 2f),
                            Random.Range(-2f, 2f)),
                            cc.transform.rotation,
                            eid.GetGoreZone() ? eid.GetGoreZone().transform : null);
                        blood.SetActive(true);
                        blood.GetComponent<Bloodsplatter>().hpAmount = 20;
                    }
                }
                if (!hitEnemy)
                {
                    Instantiate(FetchFromBundle<GameObject>("Weapons/Prefab/GenericDeny.prefab", true), transform.position, transform.rotation);
                    anim.SetTrigger("Catch");
                }
                else
                {
                    anim.SetTrigger("Throw");
                }
                curFireRate = firerate2;
            }
            if (type == 3)
            {
                Instantiate(FetchFromBundle<GameObject>("Weapons/Prefab/SwordSwingSuper.prefab", true), cc.transform.position, cc.transform.rotation);
                anim.SetTrigger("Throw");
                curFireRate = fireRate;

                GameObject proj = Instantiate(FetchFromBundle<GameObject>("Projectiles/HeatCutterProjectile.prefab", true), cc.transform.position, cc.transform.rotation);
                if(CameraFrustumTargeter.Instance.IsAutoAimed && CameraFrustumTargeter.Instance.CurrentTarget != null)
                {
                    proj.transform.LookAt(CameraFrustumTargeter.Instance.CurrentTarget.bounds.center);
                }
                proj.GetComponent<HeatCutter>().sourceWeapon = this.gameObject;
                proj.GetComponent<HeatCutter>().damage *= Mathf.Max(0.5f, swingCharge);
                proj.transform.localScale = Vector3.Lerp(new(0.25f, 1, 1), new(1,1,1), (swingCharge-0.15f)/(1f-0.15f));
            }
        }

        // Back to factory settings.
        public void Reset()
        {

        }
    }
}
