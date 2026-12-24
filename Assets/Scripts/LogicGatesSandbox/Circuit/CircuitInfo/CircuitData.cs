using System;
using UnityEngine;

[Serializable]
public struct CircuitData
{
    [Header("Information")]
    [SerializeField] private Sprite _menuImage;
    [SerializeField] private string _name;
    [TextArea][SerializeField] private string _description;

    [Header("Creation")]
    [SerializeField] private CircuitType _type;
    [SerializeField] private ElementData _elementData;
    [SerializeField] private CircuitRestoreData _restoreData;

    public readonly Sprite MenuImage => _menuImage;
    public readonly string Name => _name;
    public readonly string Description => _description;

    public readonly CircuitType Type => _type;
    public readonly ElementData ElementData => _elementData;
    public readonly CircuitRestoreData RestoreData => _restoreData;

    public CircuitData(
        Sprite menuImage,
        string name,
        string description,

        CircuitType type, 
        ElementData elementData
    )
    {
        _menuImage = menuImage;
        _name = name;
        _description = description;

        _type = type;
        _elementData = elementData;
        _restoreData = default;
    }

    public CircuitData(
        Sprite menuImage,
        string name,
        string description,

        CircuitType type,
        CircuitRestoreData restoreData
    )
    {
        _menuImage = menuImage;
        _name = name;
        _description = description;

        _type = type;
        _elementData = default;
        _restoreData = restoreData;
    }
}