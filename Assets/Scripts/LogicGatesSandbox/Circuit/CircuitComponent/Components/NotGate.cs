using System.Collections.Generic;
using UnityEngine;

public class NotGate : CircuitComponent
{
    [SerializeField] private SignalNode _input;
    [SerializeField] private SignalNode _output;

    private readonly HashSet<uint> _takedIds = new();
    private CircuitComponentCode _code;

    public override void Initialize(CircuitComponentCode code, ulong id)
    {
        base.Initialize(code, id);

        _code = code;

        Interactable.OnMove += _input.Moved;
        Interactable.OnMove += _output.Moved;

        _input.Initialize(id, GetId());
        _output.Initialize(id, GetId());

        _input.InputLimit = 1;
        _input.OutputLimit = 0;

        _output.InputLimit = 0;
        _output.OutputLimit = SignalNode.NO_LIMIT_CODE;

        _input.OnSignalChange += RefreshOutput;
    }

    private void RefreshOutput(bool inputSignal) =>
        _output.SetSignal(!inputSignal);

    private uint GetId()
    {
        var id = IdGenerator.GenerateRandom32();

        while (!_takedIds.Add(id))
            id = IdGenerator.GenerateRandom32();

        return id;
    }
}