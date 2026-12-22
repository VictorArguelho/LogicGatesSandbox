using System;
using UnityEngine;

[Serializable]
public struct CircuitComponentData
{
    [SerializeField] private CircuitComponentCode _code;

    public CircuitComponentData(CircuitComponentCode code)
    {
        _code = code;
    }

    public readonly CircuitComponentCode Code => _code;
}