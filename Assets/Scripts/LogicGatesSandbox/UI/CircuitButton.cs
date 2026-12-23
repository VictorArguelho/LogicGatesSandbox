using System;
using UnityEngine;
using UnityEngine.UI;

public class CircuitButton : MonoBehaviour
{
    [SerializeField] private Image _image;

    private CircuitData _circuitData;

    public void Initialize(CircuitDataAsset assetData)
    {
        _circuitData = assetData.Data;
        _image.sprite = _circuitData.MenuImage;
    }

    public void Select() =>
        CircuitMenu.HandleCircuitSelected(_circuitData);

    public void ShowInfo() =>
        CircuitMenu.HandleShowCircuitInfo(_circuitData);
}