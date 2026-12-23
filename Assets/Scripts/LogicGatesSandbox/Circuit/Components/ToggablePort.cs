using UnityEngine;

[RequireComponent(typeof(SignalNode))]
[RequireComponent(typeof(Interactable))]
public class ToggablePort : CircuitComponent
{
    public override void Initialize(CircuitComponentData data, ulong id)
    {
        base.Initialize(data, id);

        GetComponent<Interactable>().OnInteract += GetComponent<SignalNode>().InvertSignal;
    }
}