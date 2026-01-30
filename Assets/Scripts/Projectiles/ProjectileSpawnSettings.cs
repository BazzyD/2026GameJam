using UnityEngine;

namespace Projectiles
{
    [CreateAssetMenu(fileName = "Spawner Settings", menuName = "Scriptable Objects/Spawner Settings", order = 0)]
    public class ProjectileSpawnSettings : ScriptableObject
    {
        [SerializeField] protected float minSpawnTime;
        [SerializeField] protected float maxSpawnTime;
        [SerializeField] protected ProjectileBase[] projectilePrefabs;

        public float MinSpawnTime => minSpawnTime;
        public float MaxSpawnTime => maxSpawnTime;
        
        public ProjectileBase GetRandomProjectile()
        {
            int randomIndex = Random.Range(0, projectilePrefabs.Length);
            return projectilePrefabs[randomIndex];
        }
    }
}