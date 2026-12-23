using System;
using UnityEngine;

[Serializable]
public struct CircuitData
{
    [Header("Type")]
    [SerializeField] private CircuitType _type;

    [Header("Information")]
    [SerializeField] private Sprite _menuImage;
    [SerializeField] private string _name;
    [TextArea] [SerializeField] private string _description;

    [Header("Creation")]
    [SerializeField] private CircuitComponentCode _componentCode;
    [SerializeField] private CircuitCompactData _compactData;
    [SerializeField] private CircuitRestoreData _restoreData;

    public CircuitData(
        CircuitType type,
        Sprite menuImage,
        string name,
        string description,
        CircuitComponentCode componentCode
    )
    {
        _type = type;

        _menuImage = menuImage;
        _name = name;
        _description = description;

        _componentCode = componentCode;
        _compactData = default;
        _restoreData = default;
    }

    public CircuitData(
        CircuitType type,
        Sprite menuImage,
        string name,
        string description,
        CircuitCompactData compactData
    )
    {
        _type = type;

        _menuImage = menuImage;
        _name = name;
        _description = description;

        _componentCode = default;
        _compactData = compactData;
        _restoreData = default;
    }

    public CircuitData(
        CircuitType type,
        Sprite menuImage,
        string name,
        string description,
        CircuitRestoreData restoreData
    )
    {
        _type = type;

        _menuImage = menuImage;
        _name = name;
        _description = description;

        _componentCode = default;
        _compactData = default;
        _restoreData = restoreData;
    }

    public readonly CircuitType Type => _type;

    public readonly Sprite MenuImage => _menuImage;
    public readonly string Name => _name;
    public readonly string Description => _description;

    public readonly CircuitComponentCode ComponentCode => _componentCode;
    public readonly CircuitCompactData CompactData => _compactData;
    public readonly CircuitRestoreData RestoreData => _restoreData;
}