using UnityEngine;

[RequireComponent(typeof(Cable))]
public class CableSelectionBounds : MonoBehaviour, ISelectionBounds
{
    private Cable _cable;

    private void Awake() =>
        _cable = GetComponent<Cable>();

    public OrientedBounds GetBounds() =>
        _cable.GetBounds();
}