using UnityEngine;

public class SpriteSelectionBounds : SelectionBounds
{
    [SerializeField] private SpriteRenderer _renderer;

    public override OrientedBounds GetBounds() =>
        _renderer.bounds;
}