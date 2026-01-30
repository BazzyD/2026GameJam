using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;


public class EnvironmentManager : MonoBehaviour
{
    private readonly List<DualModeSprite> envObjects = new List<DualModeSprite>();
    //private readonly List<DualModeLight> lights = new List<DualModeLight>();

    [SerializeField] private Volume globalVolume;

    [Header("Chromatic Aberration Jitter")]
    [SerializeField, Range(0f, 1f)] private float chromaMax = 0.5f;
    [SerializeField] private float jitterRate = 35f;
    [SerializeField] private float settleToZeroDuration = 0.15f;

    [Header("Film Grain")]
    [SerializeField] private float grainDuration;
    
    [Header("Vignette")]
    [SerializeField] private float vignetteMaxIntensity = 0.5f;
    [SerializeField] private float vignettePulseDuration = 1f;
    
    private ChromaticAberration _chroma;
    private Vignette vignette;
    private FilmGrain filmGrain;
    private Coroutine _chromaJitterCo;

    private void Awake()
    {
        envObjects.Clear();
        envObjects.AddRange(FindObjectsByType<DualModeSprite>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None));

        CacheChromaticAberration();
    }

    private void Start()
    {
        ApplyMode(ChaosState.Normal);
    }

    private void OnEnable()
    {
        GameManager.OnStateChanged += OnModeChanged;
    }

    private void OnDisable()
    {
        GameManager.OnStateChanged -= OnModeChanged;
    }

    private void OnModeChanged(ChaosState mode)
    {
        ApplyMode(mode);
    }

    private void ApplyMode(ChaosState mode)
    {
        for (int i = 0; i < envObjects.Count; i++)
        {
            if (envObjects[i] != null)
                envObjects[i].ApplyMode(mode);
        }

        if (mode == ChaosState.NormalToChaos)
            StartTransitionEffects();
        else
            StopTransitionEffects();
    }

    private void StartTransitionEffects()
    {
        StartChromaticJitter();

    }

    private void StopTransitionEffects()
    {
        StopChromaticJitterAndSettle();

    }
    
    #region Chromatic Aberration
    private void CacheChromaticAberration()
    {
        _chroma = null;

        if (globalVolume == null) return;
        if (globalVolume.profile == null) return;

        globalVolume.profile.TryGet(out _chroma);

        if (_chroma != null)
            _chroma.intensity.value = 0f;
    }

    private void StartChromaticJitter()
    {
        if (_chroma == null) CacheChromaticAberration();
        if (_chroma == null) return;

        if (_chromaJitterCo == null)
            _chromaJitterCo = StartCoroutine(ChromaticJitterLoop());
    }

    private void StopChromaticJitterAndSettle()
    {
        if (_chroma == null) return;

        if (_chromaJitterCo != null)
        {
            StopCoroutine(_chromaJitterCo);
            _chromaJitterCo = null;
        }

        StartCoroutine(SettleChromaticToZero());
    }

    private IEnumerator ChromaticJitterLoop()
    {
        _chroma.intensity.value = 0f;

        float step = 1f / Mathf.Max(1f, jitterRate);

        while (true)
        {
            _chroma.intensity.value = UnityEngine.Random.Range(0f, chromaMax);

            yield return new WaitForSeconds(step);
        }
    }

    private IEnumerator SettleChromaticToZero()
    {
        if (_chroma == null) yield break;

        if (settleToZeroDuration <= 0f)
        {
            _chroma.intensity.value = 0f;
            yield break;
        }

        float start = _chroma.intensity.value;
        float t = 0f;

        while (t < settleToZeroDuration)
        {
            float dt = Time.deltaTime;
            t += dt;

            float a = Mathf.Clamp01(t / settleToZeroDuration);
            _chroma.intensity.value = Mathf.Lerp(start, 0f, a);

            yield return null;
        }

        _chroma.intensity.value = 0f;
    }
    #endregion
    
    #region Vignette

    private void StartVignetteFlares()
    {
        StartCoroutine()
    }
    #endregion
}
