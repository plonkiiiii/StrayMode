using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Straymode.InGameCode.EnemyCode
{
    public class MinotaurHurtAnimProxy : MonoBehaviour
    {
        public Minotaur m;
        public void HammerExplosion(int size = 0) => m.HammerExplosion(size);
        public void HammerImpact() => m.HammerImpact();
        public void HammerSmash() => m.HammerSmash();
        public void HammerSwingStart() => m.HammerSwingStart();
        public void HammerSwingStop(int track = 0) => m.HammerSwingStop(track);
        public void HammerSwingStopImpact(int track = 0) => m.HammerSwingStopImpact(track);
        public void HammerTantrum() => m.HammerTantrum();
        public void HandBlood() => m.HandBlood();
        public void MeatCloud() => m.MeatCloud();
        public void MeatExplode() => m.MeatExplode();
        public void MeatPool() => m.MeatPool();
        public void MeatSpawn() => m.MeatSpawn();
        public void MeatSplash() => m.MeatSplash();
        public void MeatThrowThrow() => m.MeatThrowThrow();
        public void QuickTantrum() => m.QuickTantrum();
        public void Ram() => m.Ram();
        public void RamStart() => m.RamStart();
        public void RamBonk(Vector3 point) => m.RamBonk(point);
        public void Roar() => m.Roar();
        public void Roar(float pitch) => m.Roar(pitch);
        public void Roar(AudioClip clip) => m.Roar(clip, 1);
        public void Roar(AudioClip clip, float pitch) => m.Roar(clip, pitch);
        public void StartTracking() => m.StartTracking();
        public void StopAction() => m.StopAction();
        public void StopMoving() => m.StopMoving();
        public void StopRam() => m.StopRam();
        public void BodyImpact() => m.BodyImpact();
        public void BloodExplosion() => m.BloodExplosion();
    }
}
