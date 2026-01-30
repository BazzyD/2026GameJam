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
    [SerializeField, Range(0f, 1f)] private float chromaMin = 0f;
    [SerializeField, Range(0f, 1f)] private float chromaMax = 0.5f;
    [SerializeField] private float jitterRate = 35f;
    [SerializeField] private float settleToZeroDuration = 0.15f;

    [Header("Film Grain")] [SerializeField]
    private float filmGrainIntensifyDuration = 1.5f;

    [Header("Vignette")] [SerializeField] private float vignetteMaxIntensity = 0.5f;
    [SerializeField] private float vignettePulseDuration = 1f;

    private ChromaticAberration _chroma;
    private Vignette vignette;
    private FilmGrain filmGrain;

    private Coroutine _chromaJitterCo;
    private Coroutine _filmGrainIntensity;
    private Coroutine _vignetteFlares;

    private void Awake()
    {
        envObjects.Clear();
        envObjects.AddRange(FindObjectsByType<DualModeSprite>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None));

        CacheChromaticAberration();
        globalVolume.profile.TryGet(out vignette);
        globalVolume.profile.TryGet(out filmGrain);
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
        StartFilmGrain();
        StartVignetteFlares();
    }

    private void StopTransitionEffects()
    {
        StopChromaticJitterAndSettle();
        StopFilmGrain();
        StopVignetteFlares();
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
        if (_chroma == null) yield break;

        while (true)
        {
            float wave01 = Mathf.PingPong(Time.time * jitterRate, 1f);

            float eased = wave01 * wave01 * (3f - 2f * wave01);

            _chroma.intensity.value = Mathf.Lerp(chromaMin, chromaMax, eased);

            yield return null;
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

    #region FilmGrain

    private void StartFilmGrain()
    {
        if (filmGrain == null)
        {
            return;
        }

        _filmGrainIntensity = StartCoroutine(FilmGrainIntensify());
    }

    private void StopFilmGrain()
    {
        if (filmGrain == null || _filmGrainIntensity == null)
        {
            return;
        }
        filmGrain.intensity.value = 0f;
        StopCoroutine(_filmGrainIntensity);
    }

    private IEnumerator FilmGrainIntensify()
    {
        float timer = 0;
        while (timer < filmGrainIntensifyDuration)
        {
            timer += Time.deltaTime;
            filmGrain.intensity.value = timer / filmGrainIntensifyDuration;
            yield return null;
        }
    }

    #endregion

    #region Vignette

    private void StartVignetteFlares()
    {
        if (vignette == null)
        {
            return;
        }

        _vignetteFlares = StartCoroutine(VignetteFlares());
    }

    private void StopVignetteFlares()
    {
        if (vignette == null || _vignetteFlares == null)
        {
            return;
        }
        
        vignette.intensity.value = 0f;
        StopCoroutine(_vignetteFlares);
    }

    private IEnumerator VignetteFlares()
    {
        float time = 0;
        while (true)
        {
            // Normalize time so 1.0 = one full pulse
            time += Time.deltaTime / vignettePulseDuration;

            // PingPong gives us 0 → 1 → 0
            float t = Mathf.PingPong(time, 1f);

            vignette.intensity.value =
                Mathf.Lerp(0f, vignetteMaxIntensity, t);

            yield return null;
        }
    }

    #endregion
}