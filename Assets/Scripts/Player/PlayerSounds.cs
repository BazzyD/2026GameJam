using UnityEngine;

public class PlayerSounds : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip goodHitSound;
    [SerializeField] private AudioClip badHitSound;

    void Start()
    {
        GameManager.OnGoodHit += PlayGoodHitSound;
        GameManager.OnBadHit += PlayBadHitSound;
    }

    private void PlayGoodHitSound()
    {
        audioSource.PlayOneShot(goodHitSound);
    }

    private void PlayBadHitSound()
    {
        audioSource.PlayOneShot(badHitSound);
    }
}