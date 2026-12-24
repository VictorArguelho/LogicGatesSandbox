using System;
using UnityEngine;

[Serializable]
public struct CableRestoreData
{
    [SerializeField] private SignalNodeIdentifier _outputIdentifier;
    [SerializeField] private SignalNodeIdentifier _inputIdentifier;

    public readonly SignalNodeIdentifier OutputIdentifier => _outputIdentifier;
    public readonly SignalNodeIdentifier InputIdentifier => _inputIdentifier;

    public CableRestoreData(
        SignalNodeIdentifier outputIdentifier,
        SignalNodeIdentifier inputIdentifier
    )
    {
        _outputIdentifier = outputIdentifier;
        _inputIdentifier = inputIdentifier;
    }
}