using UnityEngine;

public abstract class BadProjectileBase : ProjectileBase
{
    protected override void Impact(GameObject player)
    {
        // Hurt the player logic
        var controller = player.GetComponent<MovmentController>();
        if (controller != null)
        {
            // Apply damage and knockback
            //controller.ApplyKnockback(new Vector2(facingDirection, 0.5f), 10f);
        }
    }
}