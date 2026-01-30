using UnityEngine;

namespace Projectiles
{
    public class BadProjectileSnake : BadProjectileBase
    {
        [Header("Oscillation")]
        [SerializeField] private float horizontalAmplitude = 1f; // how far left/right
        [SerializeField] private float horizontalFrequency = 3f; // how fast it oscillates
        
        private float startX;
        private float time;

        protected override void Start()
        {
            base.Start();
            startX = transform.position.x;
        }
        protected override void Move()
        {
            time += Time.deltaTime;

            float xOffset = Mathf.Sin(time * horizontalFrequency) * horizontalAmplitude;
            float newX = startX + xOffset;

            transform.position += Vector3.down * speed * Time.deltaTime;
            transform.position = new Vector3(newX, transform.position.y, transform.position.z);
        }
    }
}