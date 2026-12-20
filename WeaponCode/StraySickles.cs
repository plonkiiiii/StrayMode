// Sickles. For harvesting crops. The crops are Husks.
using Straymode.InGameCode.CustomProjectiles;
using System;
using System.Collections.Generic;
using System.Text;
using ULTRAKILL.Cheats;
using UnityEngine;
using static Straymode.MainCode;

namespace Straymode.WeaponCode
{
    // Behold, a class.
    public class StraySickles : MonoBehaviour
    {
        public Animator anim;

        public List<GameObject> sickles;

        public AudioSource aud;
        public List<AudioClip> fireSound;
        public List<AudioClip> reloadSound;

        public GameObject projectile;

        Charge ammo
        {
            get
            {
                if (_ammo == null && !charges.TryGetValue("shoalt1", out _ammo))
                {
                    _ammo = new(3, 3, 3f / 6f, true, false, -1);
                    charges.Add("shoalt1", _ammo);
                }
                return _ammo;
            }
        }
        Charge _ammo;

        int equips = 0;

        int ammoCount
        {
            get
            {
                return Mathf.FloorToInt(ammo.amt*(3f/ammo.target));
            }
        }

        [HideInInspector] public bool isReady = false;

        public void Start() => Reset();
        public void OnEnable() => Reset();

        // Have you tried turning it off and on again?
        public void Reset()
        {
            isReady = false;
            if (ammoCount > 0)
            {
                anim.SetBool("EquipAlt", false);
                equips = 0;
            }
            else
            {
                equips++;
                if (equips >= 3)
                {
                    equips = 0;
                    anim.SetBool("EquipAlt", true);
                }
            }
            anim.SetInteger("Ammo", ammoCount);
            anim.SetTrigger("Equip");
            if (!MainCode.sickles.Contains(this)) MainCode.sickles.Add(this);
        }

        // Lights out.
        public void OnDisable()
        {
            ammo.autoRegen = true;
            if (MainCode.sickles.Contains(this)) MainCode.sickles.Remove(this);
        }

        // Rest in pieces.
        public void OnDestroy()
        {
            if (MainCode.sickles.Contains(this)) MainCode.sickles.Remove(this);
        }

        // The heartbeat. Ba-dum.
        public void Update()
        {
            if (ammoCount > 0)
            {
                equips = 0;
                anim.SetBool("EquipAlt", false);
            }
            if (anim.GetInteger("Ammo") < ammoCount && isReady)
            {
                anim.SetInteger("Ammo", ammoCount);
                anim.SetTrigger("Reload");
                foreach (AudioClip reloadSound in reloadSound)
                {
                    aud.pitch = UnityEngine.Random.Range(0.9f, 1.1f);
                    aud.PlayOneShot(reloadSound);
                }
            }
            InputManager iman = InputManager.Instance;
            if (!iman) return;
            PlayerInput isource = iman.InputSource;
            if (isource == null) return;
            if (OptionsManager.Instance?.paused == true) return;
            ammo.autoRegen = isReady && (!isource.Fire1.IsPressed || ammo.amt <= 1);
            if (isource.Fire1.IsPressed && isReady && ammo.amt >= 1)
            {
                Fire();
            }
        }

        CameraController cc
        {
            get
            {
                return CameraController.Instance;
            }
        }

        // Harvest season.
        public void Shoot()
        {
            aud.pitch = UnityEngine.Random.Range(0.9f, 1.1f);
            aud.PlayOneShot(fireSound[UnityEngine.Random.Range(0, fireSound.Count)]);
            GameObject proj = Instantiate(projectile, cc.transform.position + (cc.transform.forward * -0.1f), cc.transform.rotation);
            if (CameraFrustumTargeter.isEnabled && CameraFrustumTargeter.Instance.IsAutoAimed)
            {
                proj.transform.LookAt(CameraFrustumTargeter.Instance.CurrentTarget.bounds.center);
            }
            if (proj.TryGetComponent<StrayProjectile>(out StrayProjectile p))
            {
                p.sourceWeapon = this.gameObject;
            }
            if (charges.TryGetValue("s1charge", out Charge shoCharge))
            {
                shoCharge.SetToValue(shoCharge.amt + Mathf.Min(shoCharge.target - shoCharge.amt, 40));
            }
            else
            {
                Charge charge = new Charge(0, 120, 0, false, true);
                charge.SetToValue(charge.amt + Mathf.Min(charge.target - charge.amt, 40));
                charges.Add("s1charge", charge);
            }
        }

        // Shoot, but more dramatic.
        public void Fire(int type = 0)
        {
            switch (type)
            {
                case 0:
                    isReady = false;
                    if (!NoWeaponCooldown.NoCooldown) { ammo.amt -= 1; }
                    anim.SetInteger("Ammo", ammoCount);
                    anim.SetInteger("FireRandom", UnityEngine.Random.Range(0, 4));
                    anim.SetTrigger("Fire");
                    for (int i = 0; i < sickles.Count; i++)
                    {
                        if (i > ammoCount)
                        {
                            sickles[i].SetActive(false);
                        }
                    }
                    break;
            }
        }

        public void SetReady() => isReady = true;
    }
}
