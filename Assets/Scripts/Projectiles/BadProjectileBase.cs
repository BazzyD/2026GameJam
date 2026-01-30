using UnityEngine;

public abstract class BadProjectileBase : ProjectileBase
{
    protected override void Impact(GameObject player)
    {
        // Hurt the player logic
        var controller = player.GetComponent<MovmentController>();
        if (controller != null)
        {
            GameManager.Instance.BadHit();
        }
    }
}