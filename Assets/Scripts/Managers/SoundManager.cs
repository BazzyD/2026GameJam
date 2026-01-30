using System.Collections;
using UnityEngine;

namespace Managers
{
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance { get; private set; }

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
        private WaitForSeconds transitionDelay;
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            SubscribeToModeEvents();
            OnGameStateChanged(GameState.InMenu);
            transitionDelay = new (transitionAudioSource.clip.length);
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
                    menusAudioSource.Stop();
                    backgroundNormalMusicSource.Play();
                    backgroundChaoticMusicSource.Play();
                    backgroundChaoticMusicSource.Pause();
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
        }

        private void StartGameplayAudio()
        {
            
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