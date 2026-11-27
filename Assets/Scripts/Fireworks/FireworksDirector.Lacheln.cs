using System.Collections;
using UnityEngine;

namespace FireworksAssignment
{
    public sealed partial class FireworksDirector
    {
        enum Bloom { Ice, Lilac, Rose, Gold, Mint, Ring, Willow }

        readonly struct Cue
        {
            public readonly float time, x, size, height;
            public readonly Bloom bloom;

            public Cue(float time, float x, float size, float height, Bloom bloom)
            {
                this.time = time;
                this.x = x;
                this.size = size;
                this.height = height;
                this.bloom = bloom;
            }
        }

        // Times mark the audible attack where each bloom opens, in seconds from sample zero.
        static readonly Cue[] LachelnCues =
        {
            // Quiet question and answer on opposite sides of the rooftops.
            new Cue(5.087f, .31f, .56f, .69f, Bloom.Ice),
            new Cue(7.931f, .64f, .68f, .84f, Bloom.Lilac),
            new Cue(10.769f, .41f, .64f, .76f, Bloom.Ice),
            new Cue(10.769f, 0.48f, 0.320f, 0.623f, Bloom.Ice),
            new Cue(13.294f, .68f, .79f, .90f, Bloom.Lilac),
            new Cue(15.010f, .37f, .84f, .94f, Bloom.Ice),
            new Cue(15.010f, 0.3f, 0.320f, 0.771f, Bloom.Ice),
            new Cue(15.314f, .57f, .51f, .67f, Bloom.Lilac),

            // The rising phrase splits into short, staggered responses, then rests.
            new Cue(19.245f, .24f, .82f, .95f, Bloom.Lilac),
            new Cue(19.245f, 0.32f, 0.320f, 0.779f, Bloom.Lilac),
            new Cue(20.941f, .68f, .91f, .98f, Bloom.Rose),
            new Cue(20.941f, 0.61f, 0.320f, 0.804f, Bloom.Rose),
            new Cue(21.575f, .78f, .56f, .68f, Bloom.Ice),
            new Cue(23.810f, .47f, 1.02f, 1.01f, Bloom.Gold),
            new Cue(23.810f, 0.422f, 0.320f, 0.838f, Bloom.Gold),
            new Cue(23.810f, 0.519f, 0.345f, 0.793f, Bloom.Gold),
            new Cue(23.810f, 0.376f, 0.37f, 0.690f, Bloom.Lilac),
            new Cue(23.810f, 0.556f, 0.41f, 0.722f, Bloom.Ice),
            new Cue(25.750f, .22f, .61f, .72f, Bloom.Rose),
            new Cue(26.314f, .40f, .78f, .84f, Bloom.Lilac),
            new Cue(26.314f, 0.33f, 0.320f, 0.689f, Bloom.Lilac),
            new Cue(27.197f, .68f, .92f, .96f, Bloom.Ice),
            new Cue(27.197f, 0.75f, 0.320f, 0.787f, Bloom.Ice),
            new Cue(28.449f, .51f, .65f, .80f, Bloom.Lilac),

            // Leave open sky around the quieter return and the solitary ring.
            new Cue(34.236f, .66f, .55f, .76f, Bloom.Ice),
            new Cue(35.828f, .34f, .72f, .86f, Bloom.Lilac),
            new Cue(35.828f, 0.41f, 0.320f, 0.705f, Bloom.Lilac),
            new Cue(39.050f, .57f, .91f, .97f, Bloom.Ring),
            new Cue(41.320f, .30f, .73f, .85f, Bloom.Mint),
            new Cue(42.472f, .70f, .95f, .96f, Bloom.Ice),
            new Cue(42.472f, 0.62f, 0.320f, 0.787f, Bloom.Ice),
            new Cue(44.428f, .44f, .84f, .94f, Bloom.Rose),
            new Cue(44.428f, 0.52f, 0.320f, 0.771f, Bloom.Rose),

            // Wider chords alternate with a single central bloom.
            new Cue(48.249f, .26f, .91f, .92f, Bloom.Rose),
            new Cue(48.249f, 0.62f, 0.320f, 0.754f, Bloom.Rose),
            new Cue(48.249f, .72f, 1.05f, .99f, Bloom.Lilac),
            new Cue(48.673f, .48f, .65f, .72f, Bloom.Gold),
            new Cue(49.945f, .53f, 1.25f, 1.06f, Bloom.Ice),
            new Cue(49.945f, 0.396f, 0.320f, 0.880f, Bloom.Ice),
            new Cue(49.945f, 0.572f, 0.345f, 0.832f, Bloom.Ice),
            new Cue(49.945f, 0.598f, 0.370f, 0.784f, Bloom.Ice),
            new Cue(49.945f, 0.357f, 0.34f, 0.732f, Bloom.Rose),
            new Cue(49.945f, 0.444f, 0.39f, 0.724f, Bloom.Gold),
            new Cue(49.945f, 0.631f, 0.36f, 0.756f, Bloom.Ice),
            new Cue(53.208f, .78f, .69f, .76f, Bloom.Mint),
            new Cue(53.208f, 0.7f, 0.320f, 0.623f, Bloom.Mint),
            new Cue(54.330f, .58f, .93f, .90f, Bloom.Gold),
            new Cue(54.330f, 0.65f, 0.320f, 0.738f, Bloom.Gold),
            new Cue(54.904f, .28f, 1.12f, 1.03f, Bloom.Rose),
            new Cue(54.904f, 0.239f, 0.320f, 0.855f, Bloom.Rose),
            new Cue(54.904f, 0.334f, 0.345f, 0.809f, Bloom.Rose),
            new Cue(54.904f, 0.194f, 0.38f, 0.758f, Bloom.Lilac),
            new Cue(54.904f, 0.388f, 0.33f, 0.694f, Bloom.Mint),
            new Cue(56.600f, .40f, .85f, .82f, Bloom.Ice),
            new Cue(56.600f, 0.32f, 0.320f, 0.672f, Bloom.Ice),
            new Cue(57.448f, .66f, 1.17f, 1.02f, Bloom.Lilac),
            new Cue(57.448f, 0.608f, 0.320f, 0.847f, Bloom.Lilac),
            new Cue(57.448f, 0.711f, 0.345f, 0.801f, Bloom.Lilac),
            new Cue(57.448f, 0.559f, 0.39f, 0.764f, Bloom.Ice),
            new Cue(57.448f, 0.768f, 0.44f, 0.756f, Bloom.Rose),
            new Cue(59.713f, .23f, .76f, .78f, Bloom.Rose),
            new Cue(59.998f, .48f, .98f, .94f, Bloom.Gold),
            new Cue(59.998f, 0.55f, 0.320f, 0.771f, Bloom.Gold),
            new Cue(61.125f, .75f, 1.09f, .99f, Bloom.Mint),
            new Cue(61.125f, 0.814f, 0.320f, 0.822f, Bloom.Mint),
            new Cue(61.125f, 0.635f, 0.35f, 0.694f, Bloom.Ice),
            new Cue(63.530f, .42f, 1.14f, 1.03f, Bloom.Willow),
            new Cue(66.498f, .25f, .74f, .79f, Bloom.Lilac),
            new Cue(66.787f, .68f, 1.05f, .96f, Bloom.Ice),
            new Cue(66.787f, 0.76f, 0.320f, 0.787f, Bloom.Ice),
            new Cue(69.616f, .51f, 1.24f, 1.05f, Bloom.Rose),
            new Cue(69.616f, 0.409f, 0.320f, 0.871f, Bloom.Rose),
            new Cue(69.616f, 0.565f, 0.345f, 0.824f, Bloom.Rose),
            new Cue(69.616f, 0.672f, 0.370f, 0.777f, Bloom.Rose),
            new Cue(69.616f, 0.366f, 0.42f, 0.778f, Bloom.Lilac),
            new Cue(69.616f, 0.632f, 0.41f, 0.754f, Bloom.Mint),
            new Cue(69.616f, 0.719f, 0.35f, 0.714f, Bloom.Rose),
            new Cue(71.611f, .29f, .85f, .88f, Bloom.Gold),
            new Cue(71.611f, 0.37f, 0.320f, 0.722f, Bloom.Gold),
            new Cue(71.886f, .71f, .97f, .95f, Bloom.Rose),
            new Cue(71.886f, 0.64f, 0.320f, 0.779f, Bloom.Rose),
            new Cue(73.113f, .48f, .69f, .76f, Bloom.Lilac),

            // Two low bookends fold inward; the final gold shell carries into the reverb.
            new Cue(75.562f, .19f, .66f, .72f, Bloom.Ice),
            new Cue(76.201f, .80f, .76f, .80f, Bloom.Lilac),
            new Cue(76.201f, 0.73f, 0.320f, 0.656f, Bloom.Lilac),
            new Cue(76.745f, .34f, .93f, .89f, Bloom.Rose),
            new Cue(76.745f, 0.27f, 0.320f, 0.730f, Bloom.Rose),
            new Cue(77.258f, .66f, 1.06f, .94f, Bloom.Ice),
            new Cue(77.258f, 0.73f, 0.320f, 0.771f, Bloom.Ice),
            new Cue(77.543f, .50f, 1.46f, 1.02f, Bloom.Gold),
            new Cue(77.543f, 0.212f, 0.320f, 0.847f, Bloom.Gold),
            new Cue(77.543f, 0.344f, 0.345f, 0.801f, Bloom.Gold),
            new Cue(77.543f, 0.686f, 0.370f, 0.755f, Bloom.Gold),
            new Cue(77.543f, 0.855f, 0.395f, 0.709f, Bloom.Gold),
            new Cue(77.543f, 0.14f, 0.43f, 0.71f, Bloom.Lilac),
            new Cue(77.543f, 0.28f, 0.4f, 0.68f, Bloom.Gold),
            new Cue(77.543f, 0.41f, 0.35f, 0.62f, Bloom.Ice),
            new Cue(77.543f, 0.61f, 0.42f, 0.72f, Bloom.Rose),
            new Cue(77.543f, 0.79f, 0.4f, 0.66f, Bloom.Gold),
        };

        float launchAdvance;

        IEnumerator PlayLacheln(AudioSource player)
        {
            // The three shells share the same launch trail and lifetime.
            var trail = peony.GetComponentInChildren<FireworkSoundTrigger>();
            float flight = trail.launchDelay + trail.GetComponent<ParticleSystem>().main.startLifetime.constant;
            launchAdvance = Mathf.Clamp(Time.smoothDeltaTime * 2, 0f, .15f);
            int next = 0;
            while (player.isPlaying)
            {
                float time = (float)player.timeSamples / music.frequency;
                while (next < LachelnCues.Length && LachelnCues[next].time <= time + flight + launchAdvance)
                {
                    Cue cue = LachelnCues[next++];
                    GameObject shell = cue.bloom == Bloom.Willow ? willow : cue.bloom == Bloom.Ring ? ring : peony;
                    Launch(shell, cue.x, cue.size, cue.height, hue: LachelnColor(cue.bloom), musicBloomTime: cue.time);
                }
                yield return null;
            }
        }

        // Measure when the native death emitter first becomes visible. Use that observation
        // to advance later launches without interrupting live particles or their trails.
        IEnumerator ObserveBloom(ParticleSystem burst, float target, float advanceAtLaunch)
        {
            var player = audioManager.Music;
            while (burst && player.isPlaying && burst.particleCount == 0) yield return null;
            if (!burst || !player.isPlaying) yield break;
            float actual = (float)player.timeSamples / music.frequency;
            float measured = Mathf.Clamp(advanceAtLaunch + actual - target, 0, .35f);
            launchAdvance = Mathf.Lerp(launchAdvance, measured, .75f);
        }

        static Color LachelnColor(Bloom bloom)
        {
            switch (bloom)
            {
                case Bloom.Ice: return new Color32(153, 204, 255, 255);
                case Bloom.Lilac: return new Color32(203, 164, 255, 255);
                case Bloom.Rose: return new Color32(255, 143, 183, 255);
                case Bloom.Mint: return new Color32(145, 235, 213, 255);
                default: return new Color32(255, 205, 132, 255);
            }
        }
    }
}
