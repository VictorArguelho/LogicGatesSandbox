using UnityEngine;

[RequireComponent(typeof(SignalNode))]
[RequireComponent(typeof(Interactable))]
public class ToggablePort : CircuitComponent
{
    public override void Initialize(CircuitComponentCode code, ulong id)
    {
        base.Initialize(code, id);

        var node = GetComponent<SignalNode>();
        var interactable = GetComponent<Interactable>();

        node.InputLimit = 0;

        interactable.OnInteract += node.InvertSignal;
        interactable.OnMove += node.Moved;
    }
}