using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Selectable))]
public class SelectionVisual : MonoBehaviour
{
    [SerializeField] private float _selectedAlphaRatio;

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
            _selectedAlphaRatio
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