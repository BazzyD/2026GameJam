using UnityEngine;

public abstract class ProjectileBase : MonoBehaviour
{
    [SerializeField] protected float speed = 5f;
    [SerializeField] protected int facingDirection;

    // Called when the enemy spawns it
    public virtual void Initialize(int direction,float newSpeed)
    {
        facingDirection = direction;
        speed = newSpeed;
        Destroy(gameObject, 5f); // Universal cleanup
    }

    protected abstract void Move(); // Each script must implement this differently
    protected abstract void Impact(GameObject player); // Each script must implement this

    protected virtual void Update()
    {
        Move();
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Impact(collision.gameObject);
            Destroy(gameObject);
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}