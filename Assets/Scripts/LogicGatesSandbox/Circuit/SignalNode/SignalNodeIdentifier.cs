using System;
using UnityEngine;

[Serializable]
public struct SignalNodeIdentifier : IEquatable<SignalNodeIdentifier>
{
    [SerializeField] private ulong _ownerId;
    [SerializeField] private uint _id;

    public readonly ulong OwnerId => _ownerId;
    public readonly uint Id => _id;

    public SignalNodeIdentifier(ulong ownerId, uint id)
    {
        _ownerId = ownerId;
        _id = id;
    }

    public readonly bool Equals(SignalNodeIdentifier other)
    {
        return _ownerId == other._ownerId &&
               _id == other._id;
    }

    public override readonly bool Equals(object obj)
    {
        return obj is SignalNodeIdentifier other && Equals(other);
    }

    public override readonly int GetHashCode()
    {
        return HashCode.Combine(_ownerId, _id);
    }

    public static bool operator ==(SignalNodeIdentifier left, SignalNodeIdentifier right)
        => left.Equals(right);

    public static bool operator !=(SignalNodeIdentifier left, SignalNodeIdentifier right)
        => !left.Equals(right);
}