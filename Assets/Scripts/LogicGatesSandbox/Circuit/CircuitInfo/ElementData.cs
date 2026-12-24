using System;
using UnityEngine;

[Serializable]
public struct ElementData
{
    [SerializeField] private CircuitType _type;
    [SerializeField] private CircuitComponentCode _componentCode;
    [SerializeField] private CompactData _compactData;

    public ElementData(
        CircuitType type,
        CircuitComponentCode componentCode
    )
    {
        _type = type;
        _componentCode = componentCode;
        _compactData = default;
    }

    public ElementData(
        CircuitType type,
        CompactData compactData
    )
    {
        _type = type;
        _componentCode = default;
        _compactData = compactData;
    }

    public readonly CircuitType Type => _type;
    public readonly CircuitComponentCode ComponentCode => _componentCode;
    public readonly CompactData CompactData => _compactData;
}