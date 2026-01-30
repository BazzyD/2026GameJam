using System;
using System.Collections;
using UnityEngine;

namespace Managers
{
    public class SoundManager : MonoBehaviour
    {
        [Header("Audio Sources")]
        [SerializeField] private AudioSource backgroundNormalMusicSource;
        [SerializeField] private AudioSource backgroundChaoticMusicSource;
        [SerializeField] private AudioSource transitionAudioSource;

        [SerializeField] private float normalFadeoutDuration;
        [SerializeField] private float transitionDelayLength;
        private WaitForSeconds transitionDelay;
        
        private void Start()
        {
            SubscribeToModeEvents();
            backgroundNormalMusicSource.Play();
            backgroundChaoticMusicSource.Play();
            backgroundChaoticMusicSource.Pause();
            transitionDelay = new (transitionAudioSource.clip.length);
        }
 
        private void StateChanged(bool isChaos)
        {
            if (isChaos)
            {
                SwitchToChaosMode();
            }
            else
            {
                SwitchToNormalMode();
            }
        }

        
        private void SubscribeToModeEvents()
        {
            GameManager.OnStateChanged += StateChanged;
        }
        
        public void SwitchToChaosMode()
        {
            StartCoroutine(TransitionNormalToChaotic());
        }

        public void SwitchToNormalMode()
        {
            backgroundChaoticMusicSource.Pause();
            backgroundNormalMusicSource.UnPause();
            backgroundNormalMusicSource.volume = 1;
        }

        private IEnumerator TransitionNormalToChaotic()
        {
            float timer = 0;
            transitionAudioSource.Play();
            while (timer <= transitionDelayLength)
            {
                if (timer < normalFadeoutDuration)
                {
                    backgroundNormalMusicSource.volume = Mathf.Lerp(1, 0, timer / normalFadeoutDuration);
                }
                yield return null;
                timer += Time.deltaTime;
            }
            backgroundNormalMusicSource.Pause();
            backgroundChaoticMusicSource.UnPause();
        }
    }
}