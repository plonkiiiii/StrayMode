using Straymode.InGameCode.CustomProjectiles;
using System;
using System.Collections.Generic;
using System.Text;
using ULTRAKILL.Cheats;
using UnityEngine;
using static Straymode.MainCode;

namespace Straymode.WeaponCode
{
    public class StraySickles : MonoBehaviour
    {
        public Animator anim;

        public List<GameObject> sickles;

        public AudioSource aud;
        public List<AudioClip> fireSound;
        public List<AudioClip> reloadSound;

        public GameObject projectile;

        public List<AudioSource> chargedSounds;
        public List<GameObject> runes;

        public GameObject magnetProjectile;

        Charge ammo
        {
            get
            {
                if (_ammo == null && !charges.TryGetValue("shoalt" + variant, out _ammo))
                {
                    _ammo = new(3, 3, 3f / 6f, true, false, -1);
                    charges.Add("shoalt" + variant, _ammo);
                }
                return _ammo;
            }
        }
        Charge _ammo;

        Charge magnet
        {
            get
            {
                if(variant == 1)
                    if (_magnet == null && !charges.TryGetValue("shoalt" + variant + "_alt", out _magnet))
                    {
                        _magnet = new(7f, 7f, 1f, true, false, -1);
                        charges.Add("shoalt"+variant+"_alt", _magnet);
                    }
                return _magnet;
            }
        }
        Charge _magnet;

        int equips = 0;

        public int variant = 1;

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

        public void OnDisable()
        {
            ammo.autoRegen = true;
            if (MainCode.sickles.Contains(this)) MainCode.sickles.Remove(this);
        }

        public void OnDestroy()
        {
            if (MainCode.sickles.Contains(this)) MainCode.sickles.Remove(this);
        }

        public void UpdateColors()
        {
            color = ColorBlindSettings.Instance.variationColors[variant - 1];
            SpriteRenderer[] srends = GetComponentsInChildren<SpriteRenderer>(true);
            foreach (SpriteRenderer rend in srends)
            {
                rend.color = new(color.r, color.g, color.b, rend.color.a);
            }
            ParticleSystem[] systems = GetComponentsInChildren<ParticleSystem>(true);
            foreach (ParticleSystem sys in systems)
            {
                sys.startColor = new(color.r, color.g, color.b, sys.startColor.a);
            }
            Light[] lights = GetComponentsInChildren<Light>(true);
            foreach (Light light in lights)
            {
                light.color = new(color.r, color.g, color.b, light.color.a);
            }

        }

        bool charged = true;

        Color color;

        public void Update()
        {
            if (color != ColorBlindSettings.Instance.variationColors[variant - 1]) UpdateColors();
            if (ammoCount > 0)
            {
                equips = 0;
                anim.SetBool("EquipAlt", false);
            }
            if (magnet.GetPercentage() >= 95f && !charged)
            {
                foreach (GameObject obj in runes) obj.SetActive(true);
                foreach (AudioSource src in chargedSounds) src.Play();
                charged = true;
            }
            if (magnet.GetPercentage() < 95f && charged)
            {
                foreach (GameObject obj in runes) obj.SetActive(false);
                charged = false;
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
            if (isource.Fire2.IsPressed && isReady && charged)
            {
                Fire(1);
            }
        }

        CameraController cc
        {
            get
            {
                return CameraController.Instance;
            }
        }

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
                case 1:
                    GameObject proj = Instantiate(magnetProjectile, cc.transform.position + (cc.transform.forward * 0.1f) + (cc.transform.right * 0.33f), cc.transform.rotation);
                    bool flag = true;
                    if (CameraFrustumTargeter.Instance.CurrentTarget && CameraFrustumTargeter.Instance.IsAutoAimed)
                    {
                        flag = false;
                        proj.transform.LookAt(CameraFrustumTargeter.Instance.CurrentTarget.bounds.center);
                    }
                    proj.GetComponent<Rigidbody>().velocity = proj.transform.forward * 125f + Vector3.up * (flag ? 10f : 0f);
                    isReady = false;
                    anim.SetTrigger("FireMagnet");
                    magnet.SetTo(0);
                    break;
            }
        }

        public void SetReady() => isReady = true;
    }
}
