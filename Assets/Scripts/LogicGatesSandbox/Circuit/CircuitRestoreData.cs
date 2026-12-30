using System;
using UnityEngine;

[Serializable]
public struct CircuitRestoreData
{
    [SerializeField] ElementRestoreData[] _elements;
    [SerializeField] WireRestoreData[] _cables;

    public readonly ElementRestoreData[] Elements => _elements;
    public readonly WireRestoreData[] Cables => _cables;

    public CircuitRestoreData(
        ElementRestoreData[] elements,
        WireRestoreData[] cables
    )
    {
        _elements = elements;
        _cables = cables;
    }
}