using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class EnvironmentManager : MonoBehaviour
{

    private List<DualModeSprite> envObjects = new List<DualModeSprite>();
    //private List<DualModeLight> lights = new List<DualModeLight>();

    private void Awake()
    {
        envObjects.Clear();
        //lights.Clear();

        envObjects.AddRange(FindObjectsByType<DualModeSprite>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None));
        //lights.AddRange(FindObjectsByType<DualModeLight>(
        //        FindObjectsInactive.Include,
        //        FindObjectsSortMode.None));
    }

    private void Start()
    {
        // Apply initial state once (in case we start in menu/normal)
        bool isChaos = (GameManager.Instance != null) && GameManager.Instance.IsChaos;
        Apply(isChaos);
    }

    private void OnEnable()
    {
        GameManager.OnStateChanged += OnChaosChanged;
    }

    private void OnDisable()
    {
        GameManager.OnStateChanged -= OnChaosChanged;
    }

    private void OnChaosChanged(bool isChaos)
    {
        Apply(isChaos);

    }

    public void Apply(bool isChaos)
    {
        for (int i = 0; i < envObjects.Count; i++)
        {
            if (envObjects[i] != null)
                envObjects[i].ApplyMode(isChaos);
        }

        //for (int i = 0; i < lights.Count; i++)
        //{
        //    if (lights[i] != null)
        //        lights[i].ApplyMode(isChaos);
        //}
    }
}
