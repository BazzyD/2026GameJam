using UnityEngine;
using System.Collections;

public class PlayImpactAndDie : MonoBehaviour
{
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        StartCoroutine(DestroyAfterAnim());
    }

    private IEnumerator DestroyAfterAnim()
    {
        yield return null;

        float animLength = animator.GetCurrentAnimatorStateInfo(0).length;
        Destroy(gameObject, animLength);
    }
}
