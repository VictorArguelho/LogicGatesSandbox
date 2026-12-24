using System;
using UnityEngine;

[Serializable]
public struct SignalNodeIdentifier : IEquatable<SignalNodeIdentifier>
{
    [SerializeField] private ulong _ownerId;
    [SerializeField] private int _index;
    [SerializeField] private bool _isInput;

    public readonly ulong OwnerId => _ownerId;
    public readonly int Index => _index;
    public readonly bool IsInput => _isInput;

    public SignalNodeIdentifier(ulong ownerId, int index, bool isInput)
    {
        _ownerId = ownerId;
        _index = index;
        _isInput = isInput;
    }

    public readonly bool Equals(SignalNodeIdentifier other) =>
        _ownerId == other._ownerId &&
        _index == other._index &&
        _isInput == other._isInput;

    public override readonly bool Equals(object obj) =>
        obj is SignalNodeIdentifier other && Equals(other);

    public override readonly int GetHashCode() =>
        HashCode.Combine(_ownerId, _index, _isInput);

    public static bool operator ==(SignalNodeIdentifier left, SignalNodeIdentifier right) => 
        left.Equals(right);

    public static bool operator !=(SignalNodeIdentifier left, SignalNodeIdentifier right) =>
        !left.Equals(right);
}