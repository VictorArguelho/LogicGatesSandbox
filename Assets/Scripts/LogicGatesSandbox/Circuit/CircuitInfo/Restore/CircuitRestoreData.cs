using System;
using UnityEngine;

[Serializable]
public struct CircuitRestoreData
{
    [SerializeField] ElementRestoreData[] _elements;
    [SerializeField] CableRestoreData[] _cables;

    public readonly ElementRestoreData[] Elements => _elements;
    public readonly CableRestoreData[] Cables => _cables;

    public CircuitRestoreData(
        ElementRestoreData[] elements,
        CableRestoreData[] cables
    )
    {
        _elements = elements;
        _cables = cables;
    }
}