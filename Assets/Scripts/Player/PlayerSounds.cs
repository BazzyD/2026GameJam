using System;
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

    private void OnDisable()
    {
        GameManager.OnGoodHit -= PlayGoodHitSound;
        GameManager.OnBadHit -= PlayBadHitSound;
    }

    private void PlayGoodHitSound(int unused)
    {
        audioSource.PlayOneShot(goodHitSound);
    }

    private void PlayBadHitSound(int unused)
    {
        audioSource.PlayOneShot(badHitSound);
    }
}