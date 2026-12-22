using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Selectable))]
public class SelectionVisual : MonoBehaviour
{
    private const float SELECTED_ALPHA_RATIO = 0.5f;

    private SpriteRenderer _renderer;
    private Selectable _selectable;
    
    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        _selectable = GetComponent<Selectable>();
    }

    private void OnEnable()
    {
        _selectable.OnSelected += HandleSelected;
        _selectable.OnDeselected += HandleDeselected;
    }

    private void OnDisable()
    {
        _selectable.OnSelected -= HandleSelected;
        _selectable.OnDeselected -= HandleDeselected;
    }

    private void HandleSelected()
    {
        _renderer.color = new(
            _renderer.color.r,
            _renderer.color.g,
            _renderer.color.b,
            SELECTED_ALPHA_RATIO
        );
    }

    private void HandleDeselected()
    {
        _renderer.color = new(
            _renderer.color.r,
            _renderer.color.g,
            _renderer.color.b,
            1f
        );
    }
}