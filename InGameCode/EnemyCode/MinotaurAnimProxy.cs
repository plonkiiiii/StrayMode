// The Minotaur's personal assistant. Forwards every phone call. Takes all the meat.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Straymode.InGameCode.EnemyCode
{
    // A class act.
    public class MinotaurAnimProxy : MonoBehaviour
    {
        public MinotaurChase minotaur;
        public void HammerImpact() => minotaur.HammerImpact();
        public void HammerSwing() => minotaur.HammerSwing();
        public void HammerSwingStart() => minotaur.HammerSwingStart();
        public void HammerSwingStop() => minotaur.HammerSwingStop();
        public void HandBlood() => minotaur.HandBlood();
        public void HandSwing() => minotaur.HandSwing();
        // Windup... (duck)
        public void HandSwingStart() { minotaur.HandSwingStart(); minotaur.HandSwinging(); }
        public void HandSwingStop() => minotaur.HandSwingStop();
        public void IntroEnd() => minotaur.IntroEnd();
        public void MeatSpawn() => minotaur.MeatSpawn();
        public void MeatThrow() => minotaur.MeatThrow();
        public void MeatThrowPickTarget() => minotaur.MeatThrowPickTarget();
        public void MeatThrowThrow() => minotaur.MeatThrowThrow();
        public void QuickHammer() => minotaur.QuickHammer();
        public void Roar() => minotaur.Roar();
        public void Roar(float pitch) => minotaur.Roar(pitch);
        public void StartTracking() => minotaur.StartTracking();
        public void StopAction() => minotaur.StopAction();
        public void StopDragging() => minotaur.StopDragging();
        public void GetDragged() => minotaur.GetDragged();
        public void DisableIntro() => minotaur.DisableIntro();
        public void ResetTarget() => minotaur.ResetTarget();
    }
}
