using System;
using UnityEngine;


[Serializable]
public class ChaosSystem
{
    [Header("Durations (seconds) - starting ranges")]
    [SerializeField] private float maxNormalDuration = 20f;
    [SerializeField] private float maxChaosDuration = 14f;
    [SerializeField] private float transitionDuration = 3.5f;
    
    [Tooltip("Random range is (max * 0.5 .. max).")]
    [SerializeField] private float minDurationMultiplier = 0.5f;

    [Header("Ramp (applied on every switch)")]
    [Tooltip("Normal max shrinks each switch => switches get more frequent.")]
    [SerializeField] private float normalMaxShrinkPerSwitch = 0.20f;

    [Tooltip("Chaos max grows each switch => chaos lasts longer.")]
    [SerializeField] private float chaosMaxGrowPerSwitch = 0.15f;

    [Header("Clamps")]
    [SerializeField] private float normalMaxMinClamp = 6f;   
    [SerializeField] private float chaosMaxMaxClamp = 22f;   

    public ChaosState CurrentChaosState => currentChaosState;
    
    private float normalTimer;
    private float normalToChaosTimer;
    private float chaosTimer;
    private ChaosState currentChaosState;


    private float currentMaxNormal;
    private float currentMaxChaos;

    public void Initialize()
    {
        currentMaxNormal = maxNormalDuration;
        currentMaxChaos = maxChaosDuration;

        currentChaosState = ChaosState.Normal;

        normalToChaosTimer = transitionDuration;
        normalTimer = UnityEngine.Random.Range(
            currentMaxNormal * minDurationMultiplier,
            currentMaxNormal
        );

        chaosTimer = UnityEngine.Random.Range(
            currentMaxChaos * minDurationMultiplier,
            currentMaxChaos
        );
    }
    public void Update(float deltaTime)
    {
        if (currentChaosState == ChaosState.Chaos)
        {
            chaosTimer -= deltaTime;
            if (chaosTimer <= 0f)
                ExitChaosMode();
        }
        else if (currentChaosState == ChaosState.Normal)
        {
            normalTimer -= deltaTime;
            if (normalTimer <= 0f)
                EnterTransitionToChaosMode();
        }
        else
        {
            normalToChaosTimer -= deltaTime;
            if (normalToChaosTimer <= 0f)
            {
                normalToChaosTimer = transitionDuration;
                EnterChaosMode();
            }
        }
    }

    public void ForceStateChange(ChaosState newState)
    {
        currentChaosState = newState;
    }
    private void EnterTransitionToChaosMode()
    {
        currentChaosState = ChaosState.NormalToChaos;
    }
    private void EnterChaosMode()
    {
        currentChaosState = ChaosState.Chaos;

        ApplyDifficultyRampOnSwitch();

        chaosTimer = UnityEngine.Random.Range(currentMaxChaos * minDurationMultiplier, currentMaxChaos);
    }

    private void ExitChaosMode()
    {
        currentChaosState = ChaosState.Normal;

        ApplyDifficultyRampOnSwitch();

        normalTimer = UnityEngine.Random.Range(currentMaxNormal * minDurationMultiplier, currentMaxNormal);
    }

    private void ApplyDifficultyRampOnSwitch()
    {
        // More frequent switches: normal time gets shorter over time
        currentMaxNormal = Mathf.Max(normalMaxMinClamp, currentMaxNormal - normalMaxShrinkPerSwitch);

        // Chaos lasts longer over time
        currentMaxChaos = Mathf.Min(chaosMaxMaxClamp, currentMaxChaos + chaosMaxGrowPerSwitch);
    }
}
