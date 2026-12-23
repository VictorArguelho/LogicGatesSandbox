using UnityEngine;

[RequireComponent(typeof(SignalNode))]
[RequireComponent(typeof(Interactable))]
public class ToggablePort : CircuitComponent
{
    public override void Initialize(CircuitData data, ulong id)
    {
        base.Initialize(data, id);

        var node = GetComponent<SignalNode>();
        var interactable = GetComponent<Interactable>();

        node.InputLimit = 0;

        interactable.OnInteract += node.InvertSignal;
        interactable.OnMove += node.Moved;
    }
}