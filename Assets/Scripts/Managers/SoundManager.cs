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

        [SerializeField] private float delayBeforeTransition;
        private WaitForSeconds transitionDelay;
        
        private void Start()
        {
            SubscribeToModeEvents();
            backgroundNormalMusicSource.Play();
            backgroundChaoticMusicSource.Play();
            backgroundChaoticMusicSource.Pause();
            transitionDelay = new (transitionAudioSource.clip.length);
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.C))
            {
                SwitchToChaosMode();
            }

            if (Input.GetKeyDown(KeyCode.N))
            {
                SwitchToNormalMode();
            }
        }
        
        private void SubscribeToModeEvents()
        {
            
        }
        
        public void SwitchToChaosMode()
        {
            StartCoroutine(TransitionNormalToChaotic());
        }

        public void SwitchToNormalMode()
        {
            backgroundChaoticMusicSource.Pause();
            backgroundNormalMusicSource.UnPause();
        }

        private IEnumerator TransitionNormalToChaotic()
        {
            transitionAudioSource.Play();
            yield return new WaitForSeconds(delayBeforeTransition);
            backgroundNormalMusicSource.Pause();
            backgroundChaoticMusicSource.UnPause();
        }
    }
}