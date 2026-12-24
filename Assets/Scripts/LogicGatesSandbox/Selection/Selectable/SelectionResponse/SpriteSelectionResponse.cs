using UnityEngine;

public class SpriteSelectionResponse : SelectionResponse
{
    private const float RATIO = SELECTED_ALPHA_RATIO;
    [SerializeField] private SpriteRenderer _renderer;

    public override void OnSelected() =>
        _renderer.color = new(
            _renderer.color.r * RATIO,
            _renderer.color.g * RATIO,
            _renderer.color.b * RATIO,
            RATIO
        );

    public override void OnDeselected() =>
        _renderer.color = new(
            _renderer.color.r / RATIO,
            _renderer.color.g / RATIO,
            _renderer.color.b / RATIO,
            1f
        );
}