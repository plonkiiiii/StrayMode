// Every Minotaur animation event, forwarded one by one, by hand. This file is a love letter to Ctrl+C Ctrl+V.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Straymode.InGameCode.EnemyCode
{
    // Behold, a class.
    public class MinotaurHurtAnimProxy : MonoBehaviour
    {
        public Minotaur m;
        // BOOM (hammer edition).
        public void HammerExplosion(int size = 0) => m.HammerExplosion(size);
        public void HammerImpact() => m.HammerImpact();
        public void HammerSmash() => m.HammerSmash();
        public void HammerSwingStart() => m.HammerSwingStart();
        public void HammerSwingStop(int track = 0) => m.HammerSwingStop(track);
        public void HammerSwingStopImpact(int track = 0) => m.HammerSwingStopImpact(track);
        // Hammer time! Can't touch this.
        public void HammerTantrum() => m.HammerTantrum();
        // Wash your hands, big guy.
        public void HandBlood() => m.HandBlood();
        // Meat cloud. 0% chance of rain, 100% chance of meat.
        public void MeatCloud() => m.MeatCloud();
        public void MeatExplode() => m.MeatExplode();
        public void MeatPool() => m.MeatPool();
        public void MeatSpawn() => m.MeatSpawn();
        public void MeatSplash() => m.MeatSplash();
        // Throw throw. Not a typo, a lifestyle.
        public void MeatThrowThrow() => m.MeatThrowThrow();
        // A quick tantrum. Like a toddler, but with a hammer.
        public void QuickTantrum() => m.QuickTantrum();
        // Ramming speed!
        public void Ram() => m.Ram();
        public void RamStart() => m.RamStart();
        // Bonk.
        public void RamBonk(Vector3 point) => m.RamBonk(point);
        // RAAAAWR (means I love you in Minotaur).
        public void Roar() => m.Roar();
        // RAAAAWR (means I love you in Minotaur).
        public void Roar(float pitch) => m.Roar(pitch);
        // RAAAAWR (means I love you in Minotaur).
        public void Roar(AudioClip clip) => m.Roar(clip, 1);
        // RAAAAWR (means I love you in Minotaur).
        public void Roar(AudioClip clip, float pitch) => m.Roar(clip, pitch);
        public void StartTracking() => m.StartTracking();
        public void StopAction() => m.StopAction();
        // Red light!
        public void StopMoving() => m.StopMoving();
        public void StopRam() => m.StopRam();
        public void BodyImpact() => m.BodyImpact();
        // Splat.
        public void BloodExplosion() => m.BloodExplosion();
    }
}
