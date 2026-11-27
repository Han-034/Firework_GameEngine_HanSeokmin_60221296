using System.Collections;
using UnityEngine;

namespace FireworksAssignment
{
    [RequireComponent(typeof(ParticleSystem))]
    public sealed class FireworkSoundTrigger : MonoBehaviour
    {
        [Min(0)] public float launchDelay;
        public FireworkOutline outline;
        readonly ParticleSystem.Particle[] rocket = new ParticleSystem.Particle[1];
        public bool Finished { get; private set; }

        public void Ignite(AudioManager audio, AudioClip launch, AudioClip burst, float ascent = 1)
        {
            var velocity = GetComponent<ParticleSystem>().velocityOverLifetime;
            velocity.yMultiplier *= ascent;
            StartCoroutine(Flight(audio, launch, burst));
        }

        IEnumerator Flight(AudioManager audio, AudioClip launch, AudioClip burst)
        {
            if (launchDelay > 0) yield return new WaitForSeconds(launchDelay);
            var trail = GetComponent<ParticleSystem>();
            trail.Play(false);
            audio.PlaySound(launch, gain: .45f);
            // Each launch emits one rocket. Its death also drives the visual sub-emitter.
            Vector3 apex = transform.position;
            do
            {
                yield return null;
                if (outline && trail.GetParticles(rocket) > 0) apex = rocket[0].position;
            } while (trail.isEmitting || trail.particleCount > 0);
            if (outline) outline.Bloom(apex);
            audio.PlaySound(burst, Random.Range(.86f, 1.15f), transform.lossyScale.x < .5f ? .4f : 1f);
            while (trail.IsAlive(true)) yield return null;
            Finished = true;
        }
    }
}
