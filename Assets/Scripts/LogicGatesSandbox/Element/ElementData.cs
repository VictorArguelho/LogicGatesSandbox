using System;
using UnityEngine;

[Serializable]
public struct ElementData
{
    [Header("Preview")]
    [SerializeField] private Sprite _previewImage;
    [SerializeField] private float _previewScale;

    [Header("Information")]
    [SerializeField] private CircuitType _type;

    [Header("Creation")]
    [SerializeField] private ModuleCode _componentCode;
    [SerializeField] private CompactData _compactData;

    //Component Constructor
    public ElementData(
        Sprite previewImage,
        float previewScale,

        CircuitType type,
        ModuleCode componentCode
    )
    {
        _previewImage = previewImage;
        _previewScale = previewScale;

        _type = type;
        _componentCode = componentCode;
        _compactData = default;
    }

    //Compact Constructor
    public ElementData(
        Sprite previewImage,
        float previewScale,

        CircuitType type,
        CompactData compactData
    )
    {
        _previewImage = previewImage;
        _previewScale = previewScale;

        _type = type;
        _componentCode = default;
        _compactData = compactData;
    }

    public readonly Sprite PreviewImage => _previewImage;
    public readonly float PreviewScale => _previewScale;

    public readonly CircuitType Type => _type;

    public readonly ModuleCode ComponentCode => _componentCode;
    public readonly CompactData CompactData => _compactData;
}