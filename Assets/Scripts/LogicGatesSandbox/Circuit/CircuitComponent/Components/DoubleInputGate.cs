using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(SpriteRenderer))]
public class DoubleInputGate : CircuitComponent
{
    [Header("SpritesReferences")]
    [SerializeField] private SerializableDictionary<CircuitComponentCode, Sprite> _sprites;

    [Header("SignalNodes")]
    [SerializeField] private SignalNode _inputA;
    [SerializeField] private SignalNode _inputB;
    [SerializeField] private SignalNode _output;

    private SpriteRenderer _renderer;

    private readonly HashSet<uint> _takedIds = new();
    private CircuitComponentCode _code;

    protected override void Awake()
    {
        base.Awake();
        _renderer = GetComponent<SpriteRenderer>();
    }

    public override void Initialize(CircuitComponentCode code, ulong id)
    {
        base.Initialize(code, id);

        _code = code;

        _renderer.sprite = _sprites.Dictionary[_code];

        Interactable.OnMove += _inputA.Moved;
        Interactable.OnMove += _inputB.Moved;
        Interactable.OnMove += _output.Moved;

        _inputA.Initialize(id, GetId());
        _inputB.Initialize(id, GetId());
        _output.Initialize(id, GetId());

        _inputA.InputLimit = 1;
        _inputA.OutputLimit = 0;

        _inputB.InputLimit = 1;
        _inputB.OutputLimit = 0;

        _output.InputLimit = 0;
        _output.OutputLimit = SignalNode.NO_LIMIT_CODE;

        _inputA.OnSignalChange += RefreshSignals;
        _inputB.OnSignalChange += RefreshSignals;
    }

    private void RefreshSignals(bool holder) =>
        _output.SetSignal(Operation());

    private bool Operation()
    {
        var a = _inputA.Signal;
        var b = _inputB.Signal;

        return _code switch
        {
            CircuitComponentCode.GateAnd => a && b,
            CircuitComponentCode.GateOr => a || b,
            CircuitComponentCode.GateXor => a ^ b,
            CircuitComponentCode.GateNand => !(a && b),
            CircuitComponentCode.GateNor => !(a || b),
            CircuitComponentCode.GateXnor => !(a ^ b),
            _ => false
        };
    }

    private uint GetId()
    {
        var id = IdGenerator.GenerateRandom32();

        while (!_takedIds.Add(id))
            id = IdGenerator.GenerateRandom32();

        return id;
    }
}