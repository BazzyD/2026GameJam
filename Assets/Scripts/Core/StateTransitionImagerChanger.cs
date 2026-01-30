using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class StateTransitionImagerChanger : MonoBehaviour
{
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite chaosSprite;

    private Image image;

    private void Start()
    {
        image = GetComponent<Image>();
        
        GameManager.OnStateChanged += OnStateChanged;
    }

    private void OnStateChanged(ChaosState state)
    {
        image.sprite = state ==  ChaosState.Chaos ? chaosSprite : normalSprite;
    }
}