// The main Stray gun. Pew pew, but with lore.
using static Straymode.MainCode;
using UnityEngine;
using System.Collections.Generic;
using Straymode.InGameCode.CustomProjectiles;
using System;
using System.Runtime.ConstrainedExecution;

namespace Straymode.WeaponCode
{
    // Class is in session.
    public class StrayGun : MonoBehaviour
    {
        public int variant = 1;
        public bool alternate = false;

        InputManager inman;

        PlayerInput insource;

        CameraController cc;

        public Light chargeLight;

        private List<StrayProjectile> projectiles = new List<StrayProjectile>();
        public GameObject projectileToFire, altProjectile;

        public Vector2 projSpread;

        public Transform shootPoint;

        public bool Ready;
        public bool altReady;

        public Animator anim;

        private Charge p0charge;

        public UnityEngine.UI.Slider chrSlider;
        public UnityEngine.UI.Slider chrSlider2;

        public UnityEngine.UI.Image chrImage;
        public UnityEngine.UI.Image chrImage1;

        int environmentMask, hitMask;

        // Hello again.
        void OnEnable()
        {
            if (p0charge != null)
            {
                if (p0charge.GetPercentage() == 100) secondaryReady = true;
                if (variant == 2)
                {
                    if (secondary < 1 && p0charge.GetPercentage() >= 25)
                    {
                        secondary = 1;
                    }
                    if (secondary < 2 && p0charge.GetPercentage() >= 50)
                    {
                        secondary = 2;
                    }
                    if (secondary < 3 && p0charge.GetPercentage() >= 75)
                    {
                        secondary = 3;
                    }
                    if (secondary < 4 && p0charge.GetPercentage() >= 100)
                    {
                        secondary = 4;
                    }
                }
            }
            Ready = false;
        }
        bool secondaryReady = true;
        // Once upon a time...
        void Start()
        {
            armguns.Add(this);
            this.environmentMask = LayerMaskDefaults.Get(LMD.Environment);
            this.hitMask = LayerMaskDefaults.Get(LMD.EnemiesAndEnvironment);

            if (variant == 1)
            {
                if (!charges.ContainsKey("p0charge"))
                {
                    p0charge = new Charge(100, 100, 100f/4f, true);
                    charges.Add("p0charge", p0charge);
                }
                if (charges.TryGetValue("p0charge", out Charge chr)) p0charge = chr;
            }
            if (variant == 2)
            {
                if (!charges.ContainsKey("p1charge"))
                {
                    p0charge = new Charge(100, 100, 100f/4f/4f, true);
                    charges.Add("p1charge", p0charge);
                }
                if (charges.TryGetValue("p1charge", out Charge chr)) p0charge = chr;
            }

            inman = InputManager.Instance;
            insource = inman.InputSource;
            cc = CameraController.Instance;

            Vector3 col = new Vector3(255, 99, 0);
            Vector3 col1 = new Vector3(0, 159, 255);

            chargeLight.color = variant == 1 ? new Color(col.x/255,col.y/255,col.z/255,1) : new Color(col1.x / 255, col1.y / 255, col1.z / 255, 0);
        }
        int secondary = 4;
        bool firing = false;
        // Are we there yet? Are we there yet? Are we there yet?
        void Update()
        {
            if (curHoles.Count > 0)
            {
                anim.speed = 1.5f;
            }
            else
            {
                anim.speed = 1f;
            }
            anim.speed *= 1f;

            for (int i = 0; i < projectiles.Count; i++)
            {
                if (projectiles[i] == null) { projectiles.RemoveAt(i); i--; }
            }

            if (variant == 1)
            {
                chrSlider.normalizedValue = p0charge.GetPercentage() / 100;
                if (secondaryReady && p0charge.GetPercentage() < 100)
                {
                    secondaryReady = false;
                }
                if (!secondaryReady && p0charge.GetPercentage() >= 100)
                {
                    Instantiate(FetchFromBundle<GameObject>("Sounds/ChargeReadyPing.prefab", true));
                    secondaryReady = true;
                }
            }
            if (variant == 2)
            {
                chrSlider.normalizedValue = Mathf.Floor(p0charge.GetPercentage() / 25)/4;
                chrSlider2.normalizedValue = p0charge.GetPercentage() / 100;
                if (secondary > 0 && p0charge.GetPercentage() < 25)
                {
                    secondary = 0;
                }
                if (secondary < 1 && p0charge.GetPercentage() >= 25)
                {
                    GameObject ping = Instantiate(FetchFromBundle<GameObject>("Sounds/ChargeReadyPing.prefab", true));
                    ping.GetComponent<AudioSource>().pitch = 1;
                    secondary = 1;
                }
                if (secondary < 2 && p0charge.GetPercentage() >= 50)
                {
                    GameObject ping = Instantiate(FetchFromBundle<GameObject>("Sounds/ChargeReadyPing.prefab", true));
                    ping.GetComponent<AudioSource>().pitch = 1.5f;
                    secondary = 2;
                }
                if (secondary < 3 && p0charge.GetPercentage() >= 75)
                {
                    GameObject ping = Instantiate(FetchFromBundle<GameObject>("Sounds/ChargeReadyPing.prefab", true));
                    ping.GetComponent<AudioSource>().pitch = 2f;
                    secondary = 3;
                }
                if (secondary < 4 && p0charge.GetPercentage() >= 100)
                {
                    GameObject ping = Instantiate(FetchFromBundle<GameObject>("Sounds/ChargeReadyPing.prefab", true));
                    ping.GetComponent<AudioSource>().pitch = 2.5f;
                    secondary = 4;
                }
            }

            chrImage.color = ColorBlindSettings.Instance.variationColors[this.variant - 1];
            chrImage1.color = ColorBlindSettings.Instance.variationColors[this.variant - 1] * 0.5f;
            if (OptionsManager.Instance.paused)
                return;

            if (insource.Fire1.IsPressed)
            {
                if (Ready)
                {
                    if (!firing)
                    {
                        anim.Play("Fire", 0, 1f/6f);
                        firing = true;
                    }
                    else
                    {
                        anim.SetTrigger("Fire");
                    }
                    Ready = false;
                }
            }
            else firing = false;
            if (insource.Fire2.WasPerformedThisFrame)
            {
                if(variant == 1)
                if (p0charge.amt >= p0charge.target && altReady)
                {
                    anim.SetTrigger("Charge");
                    Ready = false;
                    altReady = false;
                    p0charge.SetTo(0);
                }
                if (variant == 2 && altReady)
                {
                    if (p0charge.GetPercentage() >= 25f && projectiles.Count > 0)
                    {
                        anim.SetTrigger("Charge");
                        Ready = false;
                        altReady = false;
                        p0charge.SetTo(p0charge.GetPercentage() - 25);
                        secondary--;
                    }
                    if (p0charge.GetPercentage() < 25f || projectiles.Count <= 0)
                    {
                        Instantiate(FetchFromBundle<GameObject>("Weapons/Prefab/GenericDeny.prefab", true), transform.position, transform.rotation);
                    }
                }
            }
            else
            {

            }
        }

        // It's been an honor.
        void OnDestroy()
        {
            //Log("[Straymode] Object " + this.gameObject + " Got destroyed!", 3);
            //GunControl.Instance.ForceWeapon(this.gameObject, true);
            armguns.Remove(this);
        }

        // Pew.
        void Fire(int type = 0, Vector3 overridePos = new Vector3(), Vector3 lookPos = new Vector3(), bool Supercharged = false)
        {
            PlayerAnimations.Instance?.Shoot(0.25f);
            Vector3 pos = overridePos == Vector3.zero ? cc.transform.position + (cc.transform.forward * -0.1f) : overridePos;
            switch (type)
            {
                case 0:
                    GameObject projectile = Instantiate(projectileToFire, pos, cc.transform.rotation);
                    if (lookPos != Vector3.zero)
                    {
                        projectile.transform.LookAt(lookPos);
                    }
                    if (CameraFrustumTargeter.Instance.CurrentTarget && CameraFrustumTargeter.Instance.IsAutoAimed)
                    {
                        projectile.transform.LookAt(CameraFrustumTargeter.Instance.CurrentTarget.bounds.center);
                    }
                    projectile.GetComponent<StrayProjectile>().sourceWeapon = this.gameObject;
                    projectiles.Add(projectile.GetComponent<StrayProjectile>());
                    break;
                case 1:
                    GameObject projectile1 = Instantiate(altProjectile, pos, cc.transform.rotation);
                    if (lookPos != Vector3.zero)
                    {
                        projectile1.transform.LookAt(lookPos);
                    }
                    if (CameraFrustumTargeter.Instance.CurrentTarget && CameraFrustumTargeter.Instance.IsAutoAimed)
                    {
                        projectile1.transform.LookAt(CameraFrustumTargeter.Instance.CurrentTarget.bounds.center);
                    }
                    //projectile1.GetComponent<Projectile>().unparryable = true;
                    projectile1.GetComponent<RevolverBeam>().alternateStartPoint = shootPoint.position;
                    projectile1.GetComponent<RevolverBeam>().sourceWeapon = this.gameObject;
                    break;
            }
        }

        // Pew (primary).
        public void FirePrimary()
        {
            Fire(0);
        }

        // Pew (but the other button).
        public void FireSecondary()
        {
            if (variant == 1)
                ChargeProjectiles();
            if (variant == 2)
                ChargeProjectiles_Var2();
        }

        // Charging. Please wait. Your violence is important to us.
        void ChargeProjectiles()
        {
            Fire(1, default, default, false);
            for (int i = 0; i < 10; i++)
            {
                GameObject zap = Instantiate(FetchFromBundle<GameObject>("Assets/formods/straymode/Projectiles/PDestroyBeam.prefab"), shootPoint.position, cc.transform.rotation);
                zap.GetComponent<LineRenderer>().SetPosition(0, shootPoint.position);
                zap.GetComponent<LineRenderer>().SetPosition(1, shootPoint.position + new Vector3(UnityEngine.Random.Range(-5f,5f), UnityEngine.Random.Range(-5f, 5f), UnityEngine.Random.Range(-5f, 5f)));
            }
            projectiles.Clear();
        }

        // Charging, variant 2. Same violence, different flavor.
        void ChargeProjectiles_Var2()
        {
            int projs = 1;
            projectiles.Reverse();
            foreach(StrayProjectile p in projectiles)
            {
                if (projs <= 0)
                {
                    GameObject zap = Instantiate(FetchFromBundle<GameObject>("Assets/formods/straymode/Projectiles/PDestroyBeam.prefab"), shootPoint.position, cc.transform.rotation);
                    zap.GetComponent<LineRenderer>().SetPosition(0, shootPoint.position);
                    zap.GetComponent<LineRenderer>().SetPosition(1, p.transform.position);
                }
                else
                {
                    GameObject zap = Instantiate(FetchFromBundle<GameObject>("Assets/formods/straymode/Projectiles/BHChargeBeam.prefab"), shootPoint.position, cc.transform.rotation);
                    zap.GetComponent<LineRenderer>().SetPosition(0, shootPoint.position);
                    zap.GetComponent<LineRenderer>().SetPosition(1, p.transform.position);
                    GameObject hole = Instantiate(altProjectile, p.transform.position, Quaternion.identity);
                    hole.GetComponent<BlackHole>().sourceWeapon = this.gameObject;
                }
                Destroy(p.gameObject);
                projs--;
            }
            projectiles.Clear();
        }

        // New game plus.
        public void Reset()
        {
            projectiles.Clear();
        }

        // Locked and loaded.
        public void ReadyWeapon()
        {
            Ready = true;
        }

        // Alt fire ready. Alt+F4 not included.
        public void ReadyAlt()
        {
            altReady = true;
        }
    }
}
