using UnityEngine;

namespace Projectiles
{
    public class BadProjectileLinear : BadProjectileBase
    {
        [Header("Movement")]
        public float downwardSpeed = 5f;

        [SerializeField] private float coneSize = 30f;

        private Vector3 direction;
        void Start()
        {
            // Pick a random angle between -coneAngle and +coneAngle
            float angle = Random.Range(-coneSize, coneSize);

            // Rotate Vector3.down by that angle around Z
            direction = Quaternion.Euler(0f, 0f, angle) * Vector3.down;
        }
        
        protected override void Move()
        {
            transform.position += direction * speed * Time.deltaTime;
        }
    }
}