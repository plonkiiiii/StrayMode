// Throw a whole ship anchor at a demon. Naval warfare has never been this personal.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Straymode.InGameCode;
using static Straymode.MainCode;
using UnityEngine.UI;
using System.Linq;

namespace Straymode.WeaponCode
{
    // Class is in session.
    public class Anchor : MonoBehaviour
    {
        float charge;

        public LineRenderer chainRend;
        public Transform chainRendStart;
        public GameObject projectile, altProjectile;
        public Anchor_PhysicsSim curProj;

        PlayerInput source;

        public Animator anim;

        Camera hudCam, cam;

        AudioSource aud;

        public float pt = 0, pt2 = 0;

        SpriteRenderer sr1, sr2;

        public bool didPullFinishAnim = false;

        public int variant = 1;

        List<Image> images = new List<Image>();

        Image fillImage;

        Transform clockImage;

        List<GameObject> quarters = new List<GameObject>();

        public List<MeshRenderer> anchRends = new List<MeshRenderer>();

        Charge chr, glob;

        int clockcharge = 4;

        float f;

        public AudioSource chargeSnd;

        // Back in action.
        public void OnEnable()
        {
            f = 0;
            charge = 0;
            if (glob == null)
            {
                if (MainCode.charges.ContainsKey("anc_global")) glob = charges["anc_global"];
                else
                {
                    glob = new Charge(0.75f, 0.75f, 1, true, false, 1);
                    MainCode.charges.Add("anc_global", glob);
                }
            }
            if (chr == null)
            {
                if (variant == 1)
                {
                    if (MainCode.charges.ContainsKey("anc1charge")) chr = charges["anc1charge"];
                    else
                    {
                        chr = new Charge(6, 6, 1, true, false, 6);
                        MainCode.charges.Add("anc1charge", chr);
                    }
                }
                if (variant == 2)
                {
                    if (MainCode.charges.ContainsKey("anc2charge")) chr = charges["anc2charge"];
                    else
                    {
                        chr = new Charge(6, 6, 1, true, false, 6);
                        MainCode.charges.Add("anc2charge", chr);
                    }
                }
            }

            if (curAnchProj != null && curAnchProj.sourceWeapon != this && !curAnchProj.pulling)
            {
                curAnchProj.Pull();
                curAnchProj = null;
            }
            didPullFinishAnim = true;
            pt2 = 0.25f;
            anim = GetComponent<Animator>();
            if (curProj == null)
            {
                anim.Play("Equip", 0);
            }
            else
            {
                anim.Play("EquipAnchorless", 0);
            }
            f = 0;
        }

        // We're live!
        public void Start()
        {
            source = InputManager.Instance.InputSource;
            anim = GetComponent<Animator>();
            hudCam = NewMovement.Instance.transform.Find("Main Camera/HUD Camera").GetComponent<Camera>();
            cam = CameraController.Instance.cam;
            aud = GetComponent<AudioSource>();
            anchors.Add(this);
            sr1 = transform.Find("sh/au/al/h/Anchor/SpinThing").GetComponent<SpriteRenderer>();
            sr2 = transform.Find("sh/au/al/h/Anchor/SpinThing (1)").GetComponent<SpriteRenderer>();
            foreach (Image image in GetComponentsInChildren<Image>(true))
            {
                if (image.color.r == Color.red.r && image.color.g == Color.red.g && image.color.b == Color.red.b)
                {
                    images.Add(image);
                }
                if (image.gameObject.name == "Inner Ring")
                {
                    fillImage = image;
                }
                if (image.gameObject.name == "Clock Center")
                {
                    clockImage = image.transform;
                }
                if (new string[] { "1", "2", "3", "4" }.Contains(image.name))
                {
                    quarters.Add(image.gameObject);
                }
            }
        }
        // F in the chat.
        void OnDestroy()
        {
            ;
            {
                ;
                {
                    ;
                    {
                        ;
                        {
                            ;
                            {
                                ;
                                {
                                    ;
                                    {
                                        ;
                                        {
                                            ;
                                            {
                                                ;
                                                {
                                                    ;
                                                    {
                                                        ;
                                                        {
                                                            ;
                                                            {
                                                                ;
                                                                {
                                                                    ;
                                                                    {
                                                                        ;
                                                                        {
                                                                            ;
                                                                            {
                                                                                ;
                                                                                {
                                                                                    ;
                                                                                    {
                                                                                        ;
                                                                                        {
                                                                                            ;
                                                                                            {
                                                                                                ;
                                                                                                {
                                                                                                    ;
                                                                                                    {
                                                                                                        ;
                                                                                                        {
                                                                                                            ;
                                                                                                            {
                                                                                                                ;
                                                                                                                {
                                                                                                                    ;
                                                                                                                    {
                                                                                                                        ;
                                                                                                                        {
                                                                                                                            ;
                                                                                                                            {
                                                                                                                                ;
                                                                                                                                {
                                                                                                                                    ;
                                                                                                                                    {
                                                                                                                                        ;
                                                                                                                                        {
                                                                                                                                            ;
                                                                                                                                            {
                                                                                                                                                ;
                                                                                                                                                {
                                                                                                                                                    ;
                                                                                                                                                    {
                                                                                                                                                        ;
                                                                                                                                                        {
                                                                                                                                                            ;
                                                                                                                                                            {
                                                                                                                                                                ;
                                                                                                                                                                {
                                                                                                                                                                    ;
                                                                                                                                                                    {
                                                                                                                                                                        ;
                                                                                                                                                                        {
                                                                                                                                                                            ;
                                                                                                                                                                            {
                                                                                                                                                                                ;
                                                                                                                                                                                {
                                                                                                                                                                                    ;
                                                                                                                                                                                    {
                                                                                                                                                                                        ;
                                                                                                                                                                                        {
                                                                                                                                                                                            ;
                                                                                                                                                                                            {
                                                                                                                                                                                                ;
                                                                                                                                                                                                {
                                                                                                                                                                                                    ;
                                                                                                                                                                                                    {
                                                                                                                                                                                                        ;
                                                                                                                                                                                                        {
                                                                                                                                                                                                            ;
                                                                                                                                                                                                            {
                                                                                                                                                                                                                ;
                                                                                                                                                                                                                {
                                                                                                                                                                                                                    ;
                                                                                                                                                                                                                    {
                                                                                                                                                                                                                        ;
                                                                                                                                                                                                                        {
                                                                                                                                                                                                                            ;
                                                                                                                                                                                                                            {
                                                                                                                                                                                                                                ;
                                                                                                                                                                                                                                {
                                                                                                                                                                                                                                    ;
                                                                                                                                                                                                                                    {
                                                                                                                                                                                                                                        ;
                                                                                                                                                                                                                                        {
                                                                                                                                                                                                                                            ;
                                                                                                                                                                                                                                            {
                                                                                                                                                                                                                                                ;
                                                                                                                                                                                                                                                {
                                                                                                                                                                                                                                                    ;
                                                                                                                                                                                                                                                    {
                                                                                                                                                                                                                                                        ;
                                                                                                                                                                                                                                                        {
                                                                                                                                                                                                                                                            ;
                                                                                                                                                                                                                                                            {
                                                                                                                                                                                                                                                                ;
                                                                                                                                                                                                                                                                {
                                                                                                                                                                                                                                                                    ;
                                                                                                                                                                                                                                                                    {
                                                                                                                                                                                                                                                                        ;
                                                                                                                                                                                                                                                                        {
                                                                                                                                                                                                                                                                            ;
                                                                                                                                                                                                                                                                            anchors.Remove(this); ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ;
                                                                                                                                                                                                                                                                        }
                                                                                                                                                                                                                                                                    }
                                                                                                                                                                                                                                                                }
                                                                                                                                                                                                                                                            }
                                                                                                                                                                                                                                                        }
                                                                                                                                                                                                                                                    }
                                                                                                                                                                                                                                                }
                                                                                                                                                                                                                                            }
                                                                                                                                                                                                                                        }
                                                                                                                                                                                                                                    }
                                                                                                                                                                                                                                }
                                                                                                                                                                                                                            }
                                                                                                                                                                                                                        }
                                                                                                                                                                                                                    }
                                                                                                                                                                                                                }
                                                                                                                                                                                                            }
                                                                                                                                                                                                        }
                                                                                                                                                                                                    }
                                                                                                                                                                                                }
                                                                                                                                                                                            }
                                                                                                                                                                                        }
                                                                                                                                                                                    }
                                                                                                                                                                                }
                                                                                                                                                                            }
                                                                                                                                                                        }
                                                                                                                                                                    }
                                                                                                                                                                }
                                                                                                                                                            }
                                                                                                                                                        }
                                                                                                                                                    }
                                                                                                                                                }
                                                                                                                                            }
                                                                                                                                        }
                                                                                                                                    }
                                                                                                                                }
                                                                                                                            }
                                                                                                                        }
                                                                                                                    }
                                                                                                                }
                                                                                                            }
                                                                                                        }
                                                                                                    }
                                                                                                }
                                                                                            }
                                                                                        }
                                                                                    }
                                                                                }
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        // Back to factory settings.
        public void Reset()
        {
            if(curProj != null) Destroy(curProj.gameObject);
            charge = 0; pt = 0;
        }
        // The heartbeat. Ba-dum.
        public void Update()
        {
            if (variant == 2)
            {
                foreach (MeshRenderer rend in anchRends)
                {
                    rend.material.SetFloat("_EmissiveIntensity", f);
                }
            }
            foreach (Image image in images)
            {
                if (image.color != ColorBlindSettings.Instance.variationColors[this.variant - 1])
                {
                    Color col = ColorBlindSettings.Instance.variationColors[this.variant - 1];
                    image.color = new Color(col.r, col.g, col.b, image.color.a);
                }
            }
            if (variant == 1)
                fillImage.fillAmount = chr.amt / 6f;
            if (variant == 2)
            {
                fillImage.fillAmount = f > 0 ? f : chr.amt / 6f;
            }
            if (variant == 2)
            {
                transform.localPosition = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f)) * 0.025f * f;
            }
            clockImage.transform.localRotation = Quaternion.Euler(0,0, fillImage.fillAmount*-360f);
            if(!freezeAnchors && Mathf.FloorToInt(fillImage.fillAmount * 4f) > clockcharge) { clockcharge = Mathf.FloorToInt(fillImage.fillAmount * 4f); Instantiate(Fetch<GameObject>("Assets/Particles/SoundBubbles/RocketLauncherClockWind.prefab")); }
            if(freezeAnchors && Mathf.FloorToInt(fillImage.fillAmount * 4f) < clockcharge) { clockcharge = Mathf.FloorToInt(fillImage.fillAmount * 4f); }
            if (variant == 2) chargeSnd.pitch = f*1.5f;
            bool flag = true;
            if (FistControl.Instance.shopping) flag = false;
            if (OptionsManager.Instance.paused) flag = false;
            pt -= Time.deltaTime;
            pt2 -= Time.deltaTime*2;
            if (pt2 <= 0.25f && !didPullFinishAnim)
            {
                anim.SetTrigger("PullFinished");
                didPullFinishAnim = true;
            }
            sr1.color = new Color(1, 1, 1, charge);
            sr2.color = new Color(1, 1, 1, charge*0.25f);
            if (source.Fire2.WasPerformedThisFrame && flag && variant == 1)
            {
                freezeAnchors = !freezeAnchors;
                if (curProj != null && curProj.frozen)
                {
                    curProj = null;
                }
            }
            if (source.Fire2.IsPressed && flag && variant == 2 && chr.GetPercentage() > 95f)
            {
                f += Time.deltaTime;
                f = Mathf.Min(f, 1);
            }
            if (!source.Fire2.IsPressed && flag && variant == 2 && f > 0f)
            {
                anim.SetTrigger("ThrowChainless");
                chr.SetTo(0);
                Cannonball proj = Instantiate(altProjectile, transform.position, Quaternion.identity).GetComponent<Cannonball>();
                proj.sourceWeapon = this.gameObject;
                Vector3 dir = transform.forward;
                if (CameraFrustumTargeter.Instance.IsAutoAimed && CameraFrustumTargeter.Instance.CurrentTarget)
                {
                    dir = (CameraFrustumTargeter.Instance.CurrentTarget.bounds.center - transform.position).normalized;
                }
                proj.transform.position += dir;
                proj.transform.forward = dir;
                proj.GetComponent<Rigidbody>().velocity = NewMovement.Instance.rb.velocity + dir * proj.speed * f;
                f = 0;
            }
            if (curProj != null)
            {
                anim.SetLayerWeight(1, 0);

                Vector3 pos2 = cam.ScreenToWorldPoint(hudCam.WorldToScreenPoint(chainRendStart.position));

                PortalPhysicsV2.ProjectThroughPortals(pos2, curProj.transform.position, out Vector3 end, out Quaternion endR);
                chainRend.SetPositions(new Vector3[] { end, pos2 });

                if (source.Fire1.WasPerformedThisFrame && flag && !curProj.pulling && pt <= 0)
                {
                    curProj.Pull();
                    anim.SetTrigger("Pull");
                }
            }
            if (curProj == null)
            {
                anim.SetLayerWeight(1, Mathf.Clamp01(charge*4));
                chainRend.SetPositions(new Vector3[] { Vector3.zero, Vector3.zero });
                if (flag)
                {
                    if (source.Fire1.IsPressed)
                    {
                        if (pt2 <= 0 && glob.GetPercentage()>95f)
                        {
                            if (curProj != null) Destroy(curProj.gameObject);
                            anim.SetBool("Charging", true);
                            anim.SetFloat("ChargeAmount", charge);
                            if (charge <= 0)
                            {
                                anim.SetTrigger("ChargeRestart");
                            }
                            charge += Time.deltaTime * 1.25f;
                            if (charge > 1) charge = 1;
                        }
                    }
                    else
                    {
                        if (charge > 0)
                        {
                            anim.SetTrigger(freezeAnchors ? "ThrowChainless" : "Throw");
                            curProj = Instantiate(projectile, transform.position, transform.rotation).GetComponent<Anchor_PhysicsSim>();
                            curProj.transform.Rotate(new Vector3(-15f*(1f-charge)*(freezeAnchors?0:1),0,0), Space.Self);
                            curProj.initialVel *= 1 + Mathf.Pow(charge, 2);
                            curProj.damage *= 1 + charge*0.5f;
                            charge = 0;
                            curProj.StartPhysics();
                            curProj.sourceWeapon = this;
                            pt = 0.1f;
                            anim.SetBool("Charging", false);
                            glob.SetTo(0);
                        }
                    }
                }
                aud.pitch = charge * 0.7f;
            }
        }
    }
}
