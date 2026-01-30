using System;
using UnityEngine;


[Serializable]
public class ChaosSystem
{
    [Header("Durations (seconds) - starting ranges")]
    [SerializeField] private float maxNormalDuration = 20f;
    [SerializeField] private float maxChaosDuration = 14f;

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

    private float normalTimer;
    private float chaosTimer;
    private bool isInChaosMode;


    private float currentMaxNormal;
    private float currentMaxChaos;

    public void Initialize()
    {
        currentMaxNormal = maxNormalDuration;
        currentMaxChaos = maxChaosDuration;

        isInChaosMode = false;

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
        if (isInChaosMode)
        {
            chaosTimer -= deltaTime;
            if (chaosTimer <= 0f)
                ExitChaosMode();
        }
        else
        {
            normalTimer -= deltaTime;
            if (normalTimer <= 0f)
                EnterChaosMode();
        }
    }

    private void EnterChaosMode()
    {
        isInChaosMode = true;

        ApplyDifficultyRampOnSwitch();

        chaosTimer = UnityEngine.Random.Range(currentMaxChaos * minDurationMultiplier, currentMaxChaos);
    }

    private void ExitChaosMode()
    {
        isInChaosMode = false;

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

    public bool IsInChaosMode()
    {
        return isInChaosMode;
    }
}
