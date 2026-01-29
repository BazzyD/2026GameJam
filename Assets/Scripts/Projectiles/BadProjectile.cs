using UnityEngine;

public class BadProjectile : ProjectileBase
{
    protected override void Move()
    {
        // Moves at a 45-degree downward angle
        Vector2 angleDir = new Vector2(facingDirection, -1f).normalized;
        transform.Translate(angleDir * speed * Time.deltaTime);
    }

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