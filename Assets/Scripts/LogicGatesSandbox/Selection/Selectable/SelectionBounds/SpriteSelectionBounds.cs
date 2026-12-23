using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SpriteSelectionBounds : MonoBehaviour, ISelectionBounds
{
    private SpriteRenderer _renderer;

    private void Awake() =>
        _renderer = GetComponent<SpriteRenderer>();

    public OrientedBounds GetBounds() =>
        _renderer.bounds;
}