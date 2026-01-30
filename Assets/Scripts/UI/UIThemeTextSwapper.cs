using TMPro;
using UnityEngine;


public class UIThemeTextSwapper : MonoBehaviour
{
    [SerializeField] private TMP_Text text;

    [Header("Theme Materials")] 
    [SerializeField] private Material normalMaterialPreset;
    [SerializeField] private Material chaosMaterialPreset;

    private void Start()
    {
        GameManager.OnStateChanged += ChangeTheme;
        ChangeTheme(GameManager.Instance.CurrentChaosState);
    }

    private void ChangeTheme(ChaosState state)
    {
        if (state == ChaosState.Normal)
        {
            text.fontSharedMaterial = normalMaterialPreset;
            return;
        }

        if (state == ChaosState.Chaos)
        {
            text.fontSharedMaterial = chaosMaterialPreset;
        }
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