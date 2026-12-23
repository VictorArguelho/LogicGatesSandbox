using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SpriteSelectionResponse : MonoBehaviour, ISelectionResponse
{
    private SpriteRenderer _renderer;

    private void Awake() =>
        _renderer = GetComponent<SpriteRenderer>();

    public void OnSelected() =>
        _renderer.color = new(
            _renderer.color.r,
            _renderer.color.g,
            _renderer.color.b,
            ISelectionResponse.SELECTED_ALPHA_RATIO
        );

    public void OnDeselected() =>
        _renderer.color = new(
            _renderer.color.r,
            _renderer.color.g,
            _renderer.color.b,
            1f
        );
}