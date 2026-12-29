using System;
using UnityEngine;

[Serializable]
public struct SignalNodeRestoreData
{
    [SerializeField] private SignalNodeIdentifier _identifier;
    [SerializeField] private bool _signal;
    [SerializeField] private bool _isConnectedIn;

    public readonly SignalNodeIdentifier Identifier => _identifier;
    public readonly bool Signal => _signal;
    public readonly bool IsConnectedIn => _isConnectedIn;

    public SignalNodeRestoreData(
        SignalNodeIdentifier identifier,
        bool signal,
        bool isConnectedIn
    )
    {
        _identifier = identifier;
        _signal = signal;
        _isConnectedIn = isConnectedIn;
    }
}