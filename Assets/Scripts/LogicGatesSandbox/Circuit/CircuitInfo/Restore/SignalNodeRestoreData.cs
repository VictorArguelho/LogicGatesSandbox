using System;
using UnityEngine;

[Serializable]
public struct SignalNodeRestoreData
{
    [SerializeField] private SignalNodeIdentifier _identifier;
    [SerializeField] private bool _signal;

    public readonly SignalNodeIdentifier Identifier => _identifier;
    public readonly bool Signal => _signal;

    public SignalNodeRestoreData(
        SignalNodeIdentifier identifier,
        bool signal
    )
    {
        _identifier = identifier;
        _signal = signal;
    }
}