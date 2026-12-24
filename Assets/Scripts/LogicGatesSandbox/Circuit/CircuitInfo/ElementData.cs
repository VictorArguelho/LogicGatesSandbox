using System;
using UnityEngine;

[Serializable]
public struct ElementData
{
    [Header("Information")]
    [SerializeField] private Sprite _previewImage;
    [SerializeField] private float _previewScale;

    [Header("Creation")]
    [SerializeField] private CircuitType _type;
    [SerializeField] private CircuitComponentCode _componentCode;
    [SerializeField] private CompactData _compactData;

    public ElementData(
        Sprite previewImage,
        float previewScale,

        CircuitType type,
        CircuitComponentCode componentCode
    )
    {
        _previewImage = previewImage;
        _previewScale = previewScale;

        _type = type;
        _componentCode = componentCode;
        _compactData = default;
    }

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
    public readonly CircuitComponentCode ComponentCode => _componentCode;
    public readonly CompactData CompactData => _compactData;
}