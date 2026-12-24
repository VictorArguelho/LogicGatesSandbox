using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SpriteSelectionResponse : MonoBehaviour, ISelectionResponse
{
    private const float RATIO = ISelectionResponse.SELECTED_ALPHA_RATIO;
    private SpriteRenderer _renderer;

    private void Awake() =>
        _renderer = GetComponent<SpriteRenderer>();

    public void OnSelected() =>
        _renderer.color = new(
            _renderer.color.r * RATIO,
            _renderer.color.g * RATIO,
            _renderer.color.b * RATIO,
            RATIO
        );

    public void OnDeselected() =>
        _renderer.color = new(
            _renderer.color.r / RATIO,
            _renderer.color.g / RATIO,
            _renderer.color.b / RATIO,
            1f
        );
}