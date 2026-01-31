using UnityEngine;

public abstract class BadProjectileBase : ProjectileBase
{
    [SerializeField] private GameObject impactEffectPrefab;
    protected override void Impact(GameObject player)
    {
        // Hurt the player logic
        var controller = player.GetComponent<MovmentController>();
        if (controller != null)
        {
            GameManager.Instance.BadHit();
            if (impactEffectPrefab != null)
                Instantiate(impactEffectPrefab, transform.position, Quaternion.identity);
        }
    }
}