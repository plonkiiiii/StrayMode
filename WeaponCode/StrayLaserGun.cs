// Laser gun. Pointed at demons, never at the eyes. Safety first.
using static Straymode.MainCode;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using DitzelGames.FastIK;

namespace Straymode.WeaponCode
{
    // A class act.
    public class StrayLaserGun : MonoBehaviour
    {
        public int variant = 1;

        public float projSpread;

        public GameObject hitscan, blackhole, muzzleFlash, muzzleFlash1;

        public Transform shootPoint, shootPointTwo;

        public bool alternate = false;

        InputManager inman;

        PlayerInput insource;

        CameraController cc;

        public Animator anim;
        public GameObject ammoTextObj;
        TextMeshProUGUI ammoText;

        public Slider chargeSlider, chargeSlider2;

        public ParticleSystem chargeSystem;

        public GameObject secondaryScreen;

        Image secondaryFill;

        Charge ammo, charge;

        List<Charge> bat = new List<Charge>(0) { null, null };

        public Slider[] batSliders;
        public Slider[] batSliders2;

        int shot;

        // Nap time.
        void OnDisable()
        {
            if(ammo != null)
            ammo.autoRegen = true;
        }

        // Back in action.
        void OnEnable()
        {
            if (charge != null && charge.GetPercentage() == 100) secondaryReady = true;
        }

        // Let there be light.
        void Start()
        {
            if (!charges.ContainsKey("s0ammo"))
            {
                ammo = new Charge(120, 120, 120f / 8f, true);
                charges.Add("s0ammo", ammo);
            }
            if (charges.TryGetValue("s0ammo", out Charge chr)) ammo = chr;
            
            if (!charges.ContainsKey("s1charge"))
            {
                charge = new Charge(0, 120, 0, false, true);
                charges.Add("s1charge", charge);
            }
            if (charges.TryGetValue("s1charge", out Charge charg)) charge = charg;

            if (!charges.ContainsKey("s1bat1"))
            {
                bat[0] = new Charge(5, 5, 5f/7f, true);
                charges.Add("s1bat1", bat[0]);
            }
            if (charges.TryGetValue("s1bat1", out Charge charg1)) bat[0] = charg1;

            if (!charges.ContainsKey("s1bat2"))
            {
                bat[1] = new Charge(5, 5, 5f/7f, true);
                //bat[1].cannotAutoWithout = bat[0];
                charges.Add("s1bat2", bat[1]);
            }
            if (charges.TryGetValue("s1bat2", out Charge charg2)) bat[1] = charg2;

            ammoText = ammoTextObj.GetComponent<TextMeshProUGUI>();

            inman = InputManager.Instance;
            insource = inman.InputSource;
            cc = CameraController.Instance;

            SetColors();

            laserguns.Add(this);
        }

        // Laser light show. Bring sunglasses.
        public void SetColors()
        {
            ammoText.color = ColorBlindSettings.Instance.variationColors[variant - 1];

            if (variant == 2)
            {
                chargeSlider.transform.Find("Fill Area/Fill").GetComponent<Image>().color = ColorBlindSettings.Instance.variationColors[variant - 1];
                secondaryFill = chargeSlider2.transform.Find("Fill Area/Fill").GetComponent<Image>();
                secondaryFill.color = ColorBlindSettings.Instance.variationColors[variant - 1] * 0.5f;

                foreach (Slider sl in batSliders)
                {
                    sl.transform.Find("Fill Area/Fill").GetComponent<Image>().color = ColorBlindSettings.Instance.variationColors[variant - 1];
                }
                foreach (Slider sl in batSliders2)
                {
                    sl.transform.Find("Fill Area/Fill").GetComponent<Image>().color = ColorBlindSettings.Instance.variationColors[variant - 1]*0.5f;
                }
            }

            foreach (Light light in GetComponentsInChildren<Light>())
            {
                light.color = ColorBlindSettings.Instance.variationColors[variant - 1];
            }

            //transform.Find("Spot Light (1)").GetComponent<Light>().color = Color.white;
        }

        public bool Ready = false;
        float cd = 0;
        public float Cooldown;
        bool secondaryReady = true;
        // Called once per frame. Unity said so (it's in the template).
        void Update()
        {
            if (variant != 2)
            {
                ammoText.text = "" + Mathf.Floor(ammo.amt);
                if (ammoText.color != ColorBlindSettings.Instance.variationColors[variant - 1]) SetColors();
            }
            else
            {
                if (chargeSlider.transform.Find("Fill Area/Fill").GetComponent<Image>().color != ColorBlindSettings.Instance.variationColors[variant - 1]) SetColors();
            }
            if (variant == 2)
            {
                chargeSlider.value = Mathf.Floor(charge.amt / charge.target * 10);
                chargeSlider2.value = charge.amt / charge.target * 10;

                if (secondaryReady && charge.GetPercentage() < 100)
                {
                    secondaryReady = false;
                }
                if (!secondaryReady && charge.GetPercentage() >= 100)
                {
                    Instantiate(FetchFromBundle<GameObject>("Sounds/ChargeReadyPing.prefab", true));
                    secondaryReady = true;
                }
                foreach (Charge chr in bat)
                {
                    batSliders[bat.IndexOf(chr)].normalizedValue = chr.GetPercentage()/100;
                    batSliders2[bat.IndexOf(chr)].normalizedValue = chr.GetPercentage()/100;
                }
                chargeSystem.gameObject.SetActive(charge.GetPercentage() >= 95f);
            }
            if (OptionsManager.Instance.paused)
                return;
            cd -= Time.deltaTime;
            if (variant == 2)
            {
                bool flag = false;
                int empty = 0;
                foreach (Charge chr in bat) if (chr.GetPercentage() < 100) empty++;
                if (empty == 2) flag = true;
                anim.SetFloat("ShootSpeed", 1f * (flag ? 0.3f : 1f) * (charge.GetPercentage() >= 95f ? 0.5f : 1f));
            }
            if (insource.Fire1.IsPressed && Ready && cd <= 0)
            {
                anim.SetTrigger("Shoot");
                Ready = false;
            }
            if (variant == 1)
            {
                if (!insource.Fire1.IsPressed && !insource.Fire2.IsPressed)
                {
                    ammo.autoRegen = true;
                }
                else
                {
                    ammo.autoRegen = false;
                }
            }
            if (variant == 1)
                if (insource.Fire2.IsPressed && Ready && ammo.GetPercentage() >= 12f)
                {
                    anim.SetTrigger("ShootStrong");
                    Ready = false;
                }

            if (variant == 2)
            {
                bool flag = false;
                int empty = 0;
                foreach (Charge chr in bat) if (chr.GetPercentage() < 100) empty++;
                if (empty == 2) flag = true;
                if (insource.Fire2.IsPressed && Ready && charge.GetPercentage() > 95f && !flag)
                {
                    anim.SetTrigger("ShootStrongOC");
                    Ready = false;
                }
            }
            if (Ready)
            {
                shot = 1;
            }
        }

        // Charging lazer (with a z, for extra power).
        public void ReadyWeapon()
        {
            Ready = true;
        }

        // ~240 lines for one trigger pull. Some lasers just need to talk it out.
        public void Fire(int type = 0)
        {
            if (type == 0)
            {
                bool flag = (variant == 1 && ammo.amt > 10) || variant == 2;

                if (!insource.Fire1.IsPressed || !flag)
                {
                    bool flag3 = false;
                    if (variant == 2)
                    {
                        flag3 = true;
                        int empty1 = 0;
                        foreach (Charge chr in bat) if (chr.GetPercentage() < 100) empty1++;
                        if (empty1 == 2) flag3 = false;

                    }
                    if (variant == 1)
                    {
                        flag3 = ammo.GetPercentage() >= 12f;
                    }
                    if(!insource.Fire2.IsPressed || !flag3)
                        anim.SetTrigger("Reset");
                    cd = Cooldown;
                    Ready = true;
                    return;
                }
                bool flag2 = false;
                int empty = 0;
                foreach (Charge chr in bat) if (chr.GetPercentage() < 100) empty++;
                if (empty == 2) flag2 = true;
                if (variant == 1)
                {
                    ammo.SetToValue(ammo.amt - 10);
                    if(!flag2)
                    charge.SetToValue(charge.amt + Mathf.Min(charge.target - charge.amt, 40));
                }
                if (variant == 2 && !flag2)
                {
                    charge.SetToValue(charge.amt + Mathf.Min(charge.target - charge.amt, 20));
                }
                if (!alternate)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        Vector3 spread = new Vector3();
                        float m = 1;
                        switch (i) 
                        {
                            case 0:
                                spread = new Vector3();
                                m = 1f;
                                break;
                            case 1:
                                spread = new Vector3(-projSpread / 3 * 2 * Mathf.Max(1, (float)shot / 2), 0, 0);
                                m = -1f;
                                break;
                            case 2:
                                spread = new Vector3(projSpread / 3 / Mathf.Sqrt(2) * Mathf.Max(1, (float)shot / 2), projSpread / 3 * Mathf.Sqrt(2) * Mathf.Max(1, (float)shot / 2), 0);
                                m = -1f;
                                break;
                            case 3:
                                spread = new Vector3(projSpread / 3 / Mathf.Sqrt(2) * Mathf.Max(1, (float)shot / 2), -projSpread / 3 * Mathf.Sqrt(2) * Mathf.Max(1, (float)shot / 2), 0);
                                m = -1f;
                                break;
                        }
                        for (int i1 = 0; i1 < 3; i1++)
                        {
                            Vector3 spread2 = new Vector3();
                            switch (i1)
                            {
                                case 0:
                                    spread2 = new Vector3(projSpread / 3 * 2 / Mathf.Sqrt(2) * 0.25f * m * Mathf.Max(1, (float)shot / 2), 0, 0);
                                    break;
                                case 1:
                                    spread2 = new Vector3(-projSpread / 3 * Mathf.Sqrt(2) * 0.25f * m * Mathf.Max(1, (float)shot / 2), projSpread / 3 * Mathf.Sqrt(2) * 0.25f * Mathf.Max(1, (float)shot / 2), 0);
                                    break;
                                case 2:
                                    spread2 = new Vector3(-projSpread / 3 * Mathf.Sqrt(2) * 0.25f * m * Mathf.Max(1, (float)shot / 2), -projSpread / 3 * Mathf.Sqrt(2) * 0.25f * Mathf.Max(1, (float)shot / 2), 0);
                                    break;
                            }
                            GameObject projectile = Instantiate(hitscan, shootPointTwo.position, cc.transform.rotation);
                            projectile.transform.LookAt(bgbeam.hitPosition);
                            if (CameraFrustumTargeter.Instance.CurrentTarget && CameraFrustumTargeter.Instance.IsAutoAimed)
                            {
                                projectile.transform.LookAt(CameraFrustumTargeter.Instance.CurrentTarget.bounds.center);
                            }
                            projectile.transform.Rotate(spread);
                            projectile.transform.Rotate(spread2);
                            projectile.GetComponent<Projectile>().sourceWeapon = this.gameObject;
                            projectile.GetComponent<Projectile>().unparryable = true;
                        }
                    }
                }
                else
                {
                    GameObject projectile = Instantiate(hitscan, cc.transform.position, cc.transform.rotation);
                    if (CameraFrustumTargeter.Instance.CurrentTarget && CameraFrustumTargeter.Instance.IsAutoAimed)
                    {
                        projectile.transform.LookAt(CameraFrustumTargeter.Instance.CurrentTarget.bounds.center);
                    }
                    projectile.GetComponent<RevolverBeam>().alternateStartPoint = shootPoint.position;
                    projectile.GetComponent<RevolverBeam>().sourceWeapon = this.gameObject;
                }
                cc.CameraShake(alternate ? 0.5f : 0.33f);
                Instantiate(muzzleFlash, shootPointTwo.position, cc.transform.rotation);
                if (!alternate)
                {
                    NewMovement.Instance.rb.velocity += CameraController.Instance.transform.forward * -5f;
                }
                else
                {
                    NewMovement.Instance.rb.velocity += CameraController.Instance.transform.forward * -20f;
                }
                List<EnemyIdentifier> hitEnemies = new List<EnemyIdentifier>();
                bool hitEnemy = false;
                RaycastHit[] hit = Physics.SphereCastAll(cc.transform.position, 2f, cc.transform.forward, 3f, LayerMaskDefaults.Get(LMD.EnemiesAndEnvironment));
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
                                bool flag3 = false;
                                if (hitEnemies.Contains(eid))
                                {
                                    flag3 = true;
                                }
                                if (!flag3)
                                {
                                    bool dead = eid.dead;
                                    if (!eid.dead)
                                    {
                                        hitEnemy = true;
                                    }
                                    Transform tf = null;
                                    if (eid.GetGoreZone())
                                        tf = eid.GetGoreZone().transform;
                                    eid.hitter = "shotgunzone";
                                    eid.DeliverDamage(eid.gameObject, cc.transform.forward * 1000, hit1.point, 0.75f, false, 0, this.gameObject,
                                        false, false);
                                    if (!hitEnemies.Contains(eid))
                                        hitEnemies.Add(eid);
                                    if (!eid.dead)
                                    {
                                        Instantiate(Fetch<GameObject>("Assets/Particles/Blood/BS Body.prefab"),
                                            cc.transform.position + cc.transform.forward * 1.5f + cc.transform.right * 1f
                                            , cc.transform.rotation, tf ? tf : null);
                                        Instantiate(Fetch<GameObject>("Assets/Particles/Blood/BS Body.prefab"),
                                            cc.transform.position + cc.transform.forward * 1.5f + cc.transform.right * -1f
                                            , cc.transform.rotation, tf ? tf : null);
                                    }
                                    cc.CameraShake(0.25f);
                                }

                                if (eid.dead)
                                {
                                    if (eid.zombie != null && eid.enemyType != EnemyType.Schism)
                                        eid.zombie.ChestExplosion(true, false);
                                }
                            }
                        }
                        if (hit1.transform.TryGetComponent<Breakable>(out Breakable brk))
                        {
                            if (!brk.unbreakable && brk.weak && !brk.precisionOnly)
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
                    }
                }
                PlayerAnimations.Instance?.Shoot(1f);
            }
            if (type == 1)
            {
                if (ammo.GetPercentage() < 12f)
                {
                    cd = Cooldown;
                    anim.SetTrigger("Reset");
                    Ready = true;
                    return;
                }
                ammo.SetTo(ammo.GetPercentage() - 12f);
                charge.SetToValue(charge.amt + Mathf.Min(charge.target - charge.amt, 40f));
                Instantiate(muzzleFlash, shootPointTwo.position, cc.transform.rotation);
                cc.CameraShake(0.8f);
                GameObject hole = Instantiate(blackhole, shootPointTwo.position, cc.transform.rotation);
                hole.transform.LookAt(bgbeam.hitPosition);
                if (CameraFrustumTargeter.Instance.CurrentTarget && CameraFrustumTargeter.Instance.IsAutoAimed)
                {
                    hole.transform.LookAt(CameraFrustumTargeter.Instance.CurrentTarget.bounds.center);
                }
                hole.GetComponent<Rigidbody>().velocity = hole.transform.forward*50f + Vector3.up*10f;
                hole.GetComponent<Grenade>().sourceWeapon = this.gameObject;
                hole.GetComponent<Grenade>().totalDamageMultiplier *= Mathf.Max(rageCount * 2, 1);
                PlayerAnimations.Instance?.Invoke("Shoot", 0f);
                PlayerAnimations.Instance?.Invoke("Shoot", 0.25f);
                PlayerAnimations.Instance?.Invoke("Shoot", 0.5f);
            }
            if (type == 2)
            {
                charge.SetTo(0);
                for (int i = 0; i < bat.Count; i++)
                {
                    if (bat[i].GetPercentage() >= 100)
                    {
                        bat[i].SetTo(0); break;
                    }
                }
                GameObject hole = Instantiate(blackhole, cc.transform.position, cc.transform.rotation);
                if (CameraFrustumTargeter.Instance.CurrentTarget && CameraFrustumTargeter.Instance.IsAutoAimed)
                {
                    hole.transform.LookAt(CameraFrustumTargeter.Instance.CurrentTarget.bounds.center);
                }
                foreach (LineRenderer rend in hole.GetComponentsInChildren<LineRenderer>())
                {
                    rend.SetPosition(0, shootPointTwo.position);
                }
                hole.transform.Find("MuzzleFlash (1)").position = shootPointTwo.position;
                hole.GetComponent<RevolverBeam>().alternateStartPoint = shootPointTwo.position;
                hole.GetComponent<RevolverBeam>().sourceWeapon = this.gameObject;
                //hole.GetComponent<RevolverBeam>().damage *= 1f + rageCount * 2f;
                NewMovement.Instance.rb.velocity += CameraController.Instance.transform.forward * -50f;
                NewMovement.Instance.windState = Mathf.Max(NewMovement.Instance.windState, 0.75f);
                PlayerAnimations.Instance?.Shoot(0.5f);
            }
            if (type == 10)
            {
                anim.SetTrigger("Cooldown");
            }
        }
        void OnDestroy() => laserguns.Remove(this);
        // Ctrl+Z, the method.
        public void Reset()
        {

        }
    }
}
