using UnityEngine;

[RequireComponent(typeof(Cable))]
public class CableSelectionBounds : SelectionBounds
{
    private Cable _cable;

    private void Awake() =>
        _cable = GetComponent<Cable>();

    public override OrientedBounds GetBounds() =>
        _cable.GetBounds();
}