using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class DoubleInputGate : Module
{
    [Header("SpritesReferences")]
    [SerializeField] private SerializableDictionary<ModuleCode, Sprite> _sprites;

    public override void Initialize(ElementData data, ulong id)
    {
        base.Initialize(data, id);

        GetComponent<SpriteRenderer>().sprite = _sprites.Dictionary[Code];
    }

    protected override void OnRefreshOutput() =>
        _outputs[0].SetSignal(Operation());

    private bool Operation()
    {
        var a = _inputs[0].Signal;
        var b = _inputs[1].Signal;

        return Code switch
        {
            ModuleCode.GateAnd => a && b,
            ModuleCode.GateOr => a || b,
            ModuleCode.GateXor => a ^ b,
            ModuleCode.GateNand => !(a && b),
            ModuleCode.GateNor => !(a || b),
            ModuleCode.GateXnor => !(a ^ b),
            _ => false
        };
    }
}