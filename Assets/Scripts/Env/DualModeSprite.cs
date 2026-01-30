using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer))]
public class DualModeSprite : MonoBehaviour
{
    [Header("Sprites")]
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite chaosSprite;

    private SpriteRenderer _sr;

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
    }

    public void ApplyMode(ChaosState chaosState)
    {
        if (_sr == null) _sr = GetComponent<SpriteRenderer>();
        _sr.sprite = chaosState == ChaosState.Chaos ? chaosSprite : normalSprite;
    }
}
