using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class DoubleInputGate : CircuitComponent
{
    [Header("SpritesReferences")]
    [SerializeField] private SerializableDictionary<CircuitComponentCode, Sprite> _sprites;

    private CircuitComponentCode _code;

    public override void Initialize(ElementData data, ulong id)
    {
        base.Initialize(data, id);

        _code = data.ComponentCode;
        GetComponent<SpriteRenderer>().sprite = _sprites.Dictionary[_code];
    }
        
    protected override void OnInputNodeChange(bool signal) =>
        _outputs[0].SetSignal(Operation());

    private bool Operation()
    {
        var a = _inputs[0].Signal;
        var b = _inputs[1].Signal;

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
}