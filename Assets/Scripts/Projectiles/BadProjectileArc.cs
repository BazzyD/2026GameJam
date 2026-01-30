using UnityEngine;

namespace Projectiles
{
    public class BadProjectileArc : BadProjectileBase
    {
        [Header("Arc")] public float radius = 2f;
        public float arcDuration = 0.6f;

        [Header("Drop")] public float dropSpeed = 6f;

        private Vector3 center;
        private float time;
        private bool dropping;
        private float direction;

        void Start()
        {
            direction = Random.Range(0f, 1f) < 0.5f ? -1f : 1f;
            // Center is below the spawn point so the arc goes upward
            center = transform.position + Vector3.right * radius * direction;
        }

        protected override void Move()
        {
            if (!dropping)
            {
                time += Time.deltaTime;
                float t = Mathf.Clamp01(time / arcDuration);

                // 180° → 0° (top half)
                float angle = Mathf.Lerp(Mathf.PI, 0f, t);

                float x = Mathf.Cos(angle) * radius * direction;
                float y = Mathf.Sin(angle) * radius;

                transform.position = center + new Vector3(x, y, 0f);

                if (t >= 1f)
                {
                    dropping = true;
                }
            }
            else
            {
                transform.position += Vector3.down * dropSpeed * Time.deltaTime;
            }
        }
    }
}