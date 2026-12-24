using System;
using UnityEngine;

[Serializable]
public struct ElementRestoreData
{
    [SerializeField] private ElementData _elementData;
    [SerializeField] private ulong _id;
    [SerializeField] private Vector2 _relativePosition;
    [SerializeField] private SignalNodeRestoreData[] _signalNodes;

    public readonly ElementData ElementData => _elementData;
    public readonly ulong Id => _id;
    public readonly Vector2 RelativePosition => _relativePosition;
    public readonly SignalNodeRestoreData[] SignalNodes => _signalNodes;

    public ElementRestoreData(
        ElementData elementData,
        ulong id,
        Vector2 relativePosition,
        SignalNodeRestoreData[] signalNodes
    )
    {
        _elementData = elementData;
        _id = id;
        _relativePosition = relativePosition;
        _signalNodes = signalNodes;
    }
}