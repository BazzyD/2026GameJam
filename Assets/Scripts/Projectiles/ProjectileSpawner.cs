
using Projectiles;
using UnityEngine;
using UnityEngine.Events;  
using Random = UnityEngine.Random;

public class ProjectileSpawner : MonoBehaviour
{
    [SerializeField] protected float chaosAbsoluteMinSpawnRate;
    [SerializeField] protected float chaosSpawnRateIncrease;
    [SerializeField] protected ProjectileSpawnSettings chaosSpawnSettings;
    [SerializeField] protected ProjectileSpawnSettings normalSpawnSettings;
    [SerializeField] protected UnityEvent OnSpawnProjectile;
    protected ProjectileSpawnSettings currentSpawnSettings;
    protected float chaosSpawnMinTime;
    protected float chaosSpawnMaxTime;

    private bool isChaosState;
    private float timer;
    private float nextSpawnTime;

    void Start()
    {
        isChaosState = false;
        currentSpawnSettings = normalSpawnSettings;
        chaosSpawnMinTime = chaosSpawnSettings.MinSpawnTime;
        chaosSpawnMaxTime = chaosSpawnSettings.MaxSpawnTime;
        RandomizeNextSpawnTime();
        GameManager.OnStateChanged += OnStateChange;
    }
    
    private void Update()
    {
        if (GameManager.Instance.State != GameState.Playing)
        {
            return;
        }
        timer += Time.deltaTime;
        if (timer < nextSpawnTime)
        {
            return;
        }
        
        timer = 0;
        SpawnProjectile();
        RandomizeNextSpawnTime();
    }

    private void OnStateChange(ChaosState chaosState)
    {
        isChaosState = chaosState == ChaosState.Chaos;
        currentSpawnSettings = chaosState == ChaosState.Chaos ? chaosSpawnSettings : normalSpawnSettings;
        if (chaosState !=  ChaosState.Chaos)
        {
            return;
        }
        
        chaosSpawnMinTime -= chaosSpawnRateIncrease;
        chaosSpawnMinTime = Mathf.Clamp(chaosSpawnMinTime, chaosAbsoluteMinSpawnRate, Mathf.Infinity);
            
        chaosSpawnMaxTime -= chaosSpawnRateIncrease;
        chaosSpawnMaxTime = Mathf.Clamp(chaosSpawnMaxTime, chaosAbsoluteMinSpawnRate, Mathf.Infinity);
    }
    private void SpawnProjectile()
    {
        if(isChaosState)
        {
            OnSpawnProjectile?.Invoke();
        }
        ProjectileBase projectile = currentSpawnSettings.GetRandomProjectile();
        Instantiate(projectile, transform.position, Quaternion.identity);
    }

    private void RandomizeNextSpawnTime()
    {
        float minTime = isChaosState ? chaosSpawnMinTime : normalSpawnSettings.MinSpawnTime;
        float maxTime = isChaosState ? chaosSpawnMaxTime : normalSpawnSettings.MaxSpawnTime;
        nextSpawnTime = Random.Range(minTime , maxTime);
    }
}
