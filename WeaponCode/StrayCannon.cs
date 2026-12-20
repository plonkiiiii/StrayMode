// The Displacement Cannon. Displaces enemies. Mostly into small pieces.
using Straymode.InGameCode.CustomProjectiles;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Straymode.WeaponCode
{
    // Behold, a class.
    public class StrayCannon : MonoBehaviour
    {
        public int variant = 1;
        public Material mat;
        public List<SkinnedMeshRenderer> smrs;
        InputManager inman;
        PlayerInput insource;

        List<Light> varLights = new List<Light>();

        bool charged = true;

        public Animator anim;

        public VDCProjectile projectile;

        public List<GameObject> activateWhenCharged = new List<GameObject>();

        // Start is called before the first frame update
        // Ready, set, go.
        void Start()
        {
            anim = GetComponentInChildren<Animator>();    
            SetColors();
            inman = InputManager.Instance;
            insource = inman.InputSource;
            wc = WeaponCharges.Instance;
            if (charged)
            {
                anim.SetTrigger("Equip");
            }
            else
            {
                anim.SetTrigger("EquipChargeless");
            }
        }
        WeaponCharges wc;
        // Painting the cannon. Blue, green or red, the holy trinity.
        public void SetColors()
        {
            foreach (Light light in GetComponentsInChildren<Light>())
            {
                if (light.color == Color.black)
                {
                    light.color = ColorBlindSettings.Instance.variationColors[variant - 1];
                    varLights.Add(light);
                }
            }
            foreach (Light light in varLights)
            {
                light.color = ColorBlindSettings.Instance.variationColors[variant - 1];
            }
            mat.SetColor("_EmissiveColor", ColorBlindSettings.Instance.variationColors[variant - 1]);
            foreach (SkinnedMeshRenderer smr in smrs)
            {
                smr.material = mat;
                smr.materials[0] = mat;
            }
        }

        // It's alive! IT'S ALIVE!
        public void OnEnable()
        {
            anim = GetComponentInChildren<Animator>();
            wc = WeaponCharges.Instance;
            if (wc != null)
                charged = wc.raicharge >= 5f;
            if (charged)
            {
                anim.Play("Equip", 0);
            }
            else
            {
                anim.Play("EquipChargeless", 0);
            }
            anim.SetBool("NoCharge", !charged);
        }
        // Taking a little break.
        public void OnDisable()
        {
            if (zooming)
            {
                zooming = false;
                CameraController.Instance.StopZoom();
            }
        }
        bool zooming = false;
        // Update is called once per frame
        // Every frame. Forever. No breaks. Worker's rights for Update() when?
        void Update()
        {
            if (mat != null && mat.GetColor("_EmissiveColor") != null)
            if (mat.GetColor("_EmissiveColor") != ColorBlindSettings.Instance.variationColors[variant - 1])
            {
                SetColors();
            }
            if (OptionsManager.Instance.paused) return;
            if (FistControl.Instance.shopping) return;

            if (insource.Fire1.WasPerformedThisFrame && charged)
            {
                charged = false;
                anim.SetTrigger("Shoot");
                VDCProjectile proj = Instantiate(projectile, CameraController.instance.transform.position, CameraController.instance.transform.rotation);
                proj.sourceWeapon = this.gameObject;
                proj.variant = this.variant;
                if (CameraFrustumTargeter.Instance.CurrentTarget && CameraFrustumTargeter.Instance.IsAutoAimed)
                {
                    proj.transform.LookAt(CameraFrustumTargeter.Instance.CurrentTarget.bounds.center);
                }
                CameraController.Instance.CameraShake(1.5f);
                wc.raicharge = 0f;
                PlayerAnimations.Instance?.Shoot(0.5f); 
            }
            if (insource.Fire2.IsPressed && !zooming)
            {
                zooming = true;
                CameraController.Instance.Zoom(CameraController.Instance.defaultFov / 2f);
            }
            if (!insource.Fire2.IsPressed && zooming)
            {
                zooming = false;
                CameraController.Instance.StopZoom();
            }
            charged = wc.raicharge >= 5f;
            if (anim.GetBool("NoCharge") != !charged)
            {
                foreach (GameObject obj in activateWhenCharged)
                {
                    obj.SetActive(charged);
                }
            }
            anim.SetBool("NoCharge", !charged);

        }
    }
}
