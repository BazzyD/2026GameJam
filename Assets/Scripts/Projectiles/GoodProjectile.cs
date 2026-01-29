using UnityEngine;

public class GoodProjectile : ProjectileBase
{
    protected override void Move()
    {
        // Moves in a straight line down
        transform.Translate(Vector2.down * speed * Time.deltaTime);
    }

    protected override void Impact(GameObject player)
    {
        // Add score logic
        //GameManager.Instance.AddScore(100);
        Debug.Log("Clean impact! Points awarded.");
    }
}