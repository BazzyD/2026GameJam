using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class UIThemeImageSwapper : MonoBehaviour
    {
        [SerializeField] private Image image;

        [Header("Theme Materials")] 
        [SerializeField] private Sprite normalSprite;
        [SerializeField] private Sprite chaosSprite;

        private void Start()
        {
            GameManager.OnStateChanged += ChangeTheme;
            ChangeTheme(GameManager.Instance.CurrentChaosState);
        }

        private void ChangeTheme(ChaosState state)
        {
            if (state == ChaosState.Normal)
            {
                image.sprite = normalSprite;
                return;
            }

            if (state == ChaosState.Chaos)
            {
                image.sprite = chaosSprite;
            }
        }

        private void OnDestroy()
        {
            GameManager.OnStateChanged -= ChangeTheme;
        }
    
#if UNITY_EDITOR

        private bool isChaosDebug = false;
        ChaosState debugState = ChaosState.Normal;
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                isChaosDebug = !isChaosDebug;
                debugState = isChaosDebug ? ChaosState.Chaos : ChaosState.Normal;
                ChangeTheme(debugState);
            }
        }
#endif
    }
}