using System;
using UnityEngine;

[Serializable]
public struct SignalNodeIdentifier : IEquatable<SignalNodeIdentifier>
{
    [SerializeField] private ulong _ownerId;
    [SerializeField] private int _index;
    [SerializeField] private SignalNodeType _type;

    public readonly ulong OwnerId => _ownerId;
    public readonly int Index => _index;
    public readonly SignalNodeType Type => _type;

    public SignalNodeIdentifier(
        ulong ownerId, 
        int index, 
        SignalNodeType type
    )
    {
        _ownerId = ownerId;
        _index = index;
        _type = type;
    }

    public readonly bool Equals(SignalNodeIdentifier other) =>
        _ownerId == other._ownerId &&
        _index == other._index &&
        _type == other._type;

    public override readonly bool Equals(object obj) =>
        obj is SignalNodeIdentifier other && Equals(other);

    public override readonly int GetHashCode() =>
        HashCode.Combine(_ownerId, _index, _type);

    public static bool operator ==(SignalNodeIdentifier left, SignalNodeIdentifier right) => 
        left.Equals(right);

    public static bool operator !=(SignalNodeIdentifier left, SignalNodeIdentifier right) =>
        !left.Equals(right);
}