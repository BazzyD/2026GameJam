using UnityEngine;

public class ChaosSystem
{
    [SerializeField] private float maxNormalDuration = 20f;
    [SerializeField] private float maxChaosDuration = 14f;

    private float normalTimer;
    private float chaosTimer;
    private bool isInChaosMode;

    public ChaosSystem()
    {
        normalTimer = Random.Range(maxNormalDuration * 0.5f, maxNormalDuration);
        chaosTimer = Random.Range(maxChaosDuration * 0.5f, maxChaosDuration);
        isInChaosMode = false;
    }

    public void Update(float deltaTime)
    {
        if (isInChaosMode)
        {
            chaosTimer -= deltaTime;
            if (chaosTimer <= 0f)
            {
                ExitChaosMode();
            }
        }
        else
        {
            normalTimer -= deltaTime;
            if (normalTimer <= 0f)
            {
                EnterChaosMode();
            }
        }
    }

    private void EnterChaosMode()
    {
        isInChaosMode = true;
        chaosTimer = Random.Range(maxChaosDuration * 0.5f, maxChaosDuration);
        // Additional logic for entering chaos mode can be added here
    }

    private void ExitChaosMode()
    {
        isInChaosMode = false;
        normalTimer = Random.Range(maxNormalDuration * 0.5f, maxNormalDuration);
        // Additional logic for exiting chaos mode can be added here
    }

    public bool IsInChaosMode()
    {
        return isInChaosMode;
    }
}