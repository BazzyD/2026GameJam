using UnityEngine;
using UnityEngine.Rendering.Universal;

[DisallowMultipleComponent]
[RequireComponent(typeof(Light2D))]
public class DualModeLight : MonoBehaviour
{
    [Header("Normal")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private float normalIntensity = 1f;

    [Header("Chaos")]
    [SerializeField] private Color chaosColor = Color.red;
    [SerializeField] private float chaosIntensity = 1f;

    private Light2D _light;

    private void Awake()
    {
        _light = GetComponent<Light2D>();
    }

    public void ApplyMode(bool isChaosMode)
    {
        _light.color = isChaosMode ? chaosColor : normalColor;
        _light.intensity = isChaosMode ? chaosIntensity : normalIntensity;
    }
}
