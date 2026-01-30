using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public enum ChaosMode
{
    Normal = 0,
    NormalToChaos = 1,
    Chaos = 2
}

public class EnvironmentManager : MonoBehaviour
{
    private readonly List<DualModeSprite> envObjects = new List<DualModeSprite>();
    //private readonly List<DualModeLight> lights = new List<DualModeLight>();

    [SerializeField] private Volume globalVolume;

    [Header("Chromatic Aberration Jitter")]
    [SerializeField, Range(0f, 1f)] private float chromaMax = 0.6f;
    [SerializeField] private float jitterRate = 35f;
    [SerializeField] private float settleToZeroDuration = 0.15f;
    [SerializeField] private bool useUnscaledTime = false;        

    private ChromaticAberration _chroma;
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
        ApplyMode(ChaosMode.Normal);
    }

    private void OnEnable()
    {
        GameManager.OnStateChanged += OnModeChanged;
    }

    private void OnDisable()
    {
        GameManager.OnStateChanged -= OnModeChanged;
    }

    private void OnModeChanged(ChaosMode mode)
    {
        ApplyMode(mode);
    }


    private void ApplyMode(ChaosMode mode)
    {
        for (int i = 0; i < envObjects.Count; i++)
        {
            if (envObjects[i] != null)
                envObjects[i].ApplyMode(mode == ChaosMode.Chaos);
        }

        if (mode == ChaosMode.NormalToChaos)
            StartChromaticJitter();
        else
            StopChromaticJitterAndSettle();
    }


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

            if (useUnscaledTime)
                yield return new WaitForSecondsRealtime(step);
            else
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
            float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            t += dt;

            float a = Mathf.Clamp01(t / settleToZeroDuration);
            _chroma.intensity.value = Mathf.Lerp(start, 0f, a);

            yield return null;
        }

        _chroma.intensity.value = 0f;
    }
}
