using UnityEngine;

namespace FireworksAssignment
{
    [RequireComponent(typeof(ParticleSystem))]
    public sealed class FireworkOutline : MonoBehaviour
    {
        public enum Pattern { Heart, Star, Blossom }
        public Pattern pattern;
        public Gradient colors;

        // All sparks leave the same apex. Their different planar velocities
        // trace a growing silhouette viewed from the stage camera.
        public void Bloom(Vector3 apex)
        {
            var sparks = GetComponent<ParticleSystem>();
            sparks.Play(false);
            int count = pattern == Pattern.Star ? 120 : 144;
            float scale = transform.lossyScale.x;
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                Vector2 point = OutlinePoint(t);
                var petal = new ParticleSystem.EmitParams
                {
                    position = apex,
                    velocity = point * (Random.Range(1.51f, 1.57f) * scale),
                    startLifetime = Random.Range(1.08f, 1.37f),
                    startSize = Random.Range(.078f, .133f) * scale,
                    startColor = colors.Evaluate(t)
                };
                sparks.Emit(petal, 1);
                if (i % 2 == 0)
                {
                    // Shorter, fainter sparks fill the path between the flash
                    // and the bright tips, then die at different distances.
                    petal.velocity *= Random.Range(.34f, .88f);
                    petal.startSize *= .66f;
                    petal.startLifetime = Random.Range(.6f, 1.22f);
                    petal.startColor = Color.Lerp(colors.Evaluate(t), Color.white, .28f);
                    sparks.Emit(petal, 1);
                }
            }
        }

        Vector2 OutlinePoint(float t)
        {
            float angle = t * Mathf.PI * 2;
            switch (pattern)
            {
                case Pattern.Heart:
                    float s = Mathf.Sin(angle);
                    return new Vector2(s * s * s, (13 * Mathf.Cos(angle) - 5 * Mathf.Cos(2 * angle)
                        - 2 * Mathf.Cos(3 * angle) - Mathf.Cos(4 * angle)) / 17f);
                case Pattern.Star:
                    float edge = t * 10;
                    int corner = Mathf.FloorToInt(edge);
                    return Vector2.Lerp(StarCorner(corner), StarCorner(corner + 1), edge - corner);
                default:
                    float radius = .69f + .31f * Mathf.Cos(6 * angle);
                    return new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * radius;
            }
        }

        static Vector2 StarCorner(int corner)
        {
            float angle = corner * Mathf.PI / 5;
            return new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * (corner % 2 == 0 ? 1 : .46f);
        }
    }
}
