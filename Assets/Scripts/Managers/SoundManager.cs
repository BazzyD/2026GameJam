using System.Collections;
using UnityEngine;

namespace Managers
{
    public class SoundManager : MonoBehaviour
    {
        [Header("Menu Audio")] 
        [SerializeField] private AudioSource menusAudioSource;
        [SerializeField] private AudioClip mainMenuAudio;
        [SerializeField] private AudioClip gameOverAudio;
            
        [Header("Gameplay Audio")]
        [SerializeField] private AudioSource backgroundNormalMusicSource;
        [SerializeField] private AudioSource backgroundChaoticMusicSource;
        [SerializeField] private AudioSource transitionAudioSource;
        
        [SerializeField] private float normalFadeoutDuration;
        [SerializeField] private float transitionDelayLength;

        private GameState lastGameState = GameState.InMenu;
        private void Awake()
        {
            SubscribeToModeEvents();
        }
        
        private void OnDisable()
        {
            GameManager.OnStateChanged -= StateChanged;
            GameManager.OnGameStateChanged -= OnGameStateChanged;
        }
        private void StateChanged(ChaosState chaosState)
        {
            if (chaosState == ChaosState.NormalToChaos)
            {
                SwitchToChaosMode();
                return;
            }
            if(chaosState == ChaosState.Normal)
            {
                SwitchToNormalMode();
            }
        }

        private void OnGameStateChanged(GameState newState)
        {
            switch (newState)
            {
                case GameState.Playing:
                {
                    PlayMusicOnStateChange();
                    break;
                }
                case GameState.Paused:
                {
                    backgroundNormalMusicSource.Pause();
                    backgroundChaoticMusicSource.Pause();
                    transitionAudioSource.Pause();
                    break;
                }
                case GameState.InMenu:
                {
                    menusAudioSource.clip = mainMenuAudio;
                    menusAudioSource.Play();
                    backgroundNormalMusicSource.Stop();
                    backgroundChaoticMusicSource.Stop();
                    break;
                }
                case GameState.GameOver:
                {
                    menusAudioSource.clip = gameOverAudio;
                    menusAudioSource.Play();
                    backgroundNormalMusicSource.Stop();
                    backgroundChaoticMusicSource.Stop();
                    break;
                }
            }
            lastGameState = newState;
        }

        private void PlayMusicOnStateChange()
        {
            if (lastGameState == GameState.InMenu || lastGameState == GameState.GameOver)
            {
                menusAudioSource.Stop();
                backgroundNormalMusicSource.Play();
                backgroundChaoticMusicSource.Play();
                backgroundChaoticMusicSource.Pause();
                return;
            }

            switch (GameManager.Instance.CurrentChaosState)
            {
                case ChaosState.Normal:
                {
                    backgroundNormalMusicSource.UnPause();
                    break;
                }
                case ChaosState.NormalToChaos:
                {
                    backgroundNormalMusicSource.UnPause();
                    transitionAudioSource.UnPause();
                    break;
                }
                case ChaosState.Chaos:
                {
                    backgroundChaoticMusicSource.UnPause();
                    break;
                }
            }
        }
        private void SubscribeToModeEvents()
        {
            GameManager.OnStateChanged += StateChanged;
            GameManager.OnGameStateChanged += OnGameStateChanged;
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
                if (lastGameState == GameState.Playing)
                {
                    if (timer < normalFadeoutDuration)
                    {
                        backgroundNormalMusicSource.volume = Mathf.Lerp(1, 0, timer / normalFadeoutDuration);
                    }
                    timer += Time.deltaTime;
                }
                
                yield return null;
            }
            backgroundNormalMusicSource.Pause();
            backgroundChaoticMusicSource.UnPause();
        }
    }
}