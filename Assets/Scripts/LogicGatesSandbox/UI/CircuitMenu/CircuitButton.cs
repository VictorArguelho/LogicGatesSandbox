using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class CircuitButton : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private Button _infoButton;

    private Button _button;
    private CircuitData _circuitData;

    private void Awake()
    {
        _button = GetComponent<Button>();

        _button.onClick.AddListener(HandleSelect);
        _infoButton.onClick.AddListener(HandleShowInfo);
    }

    public void Initialize(CircuitDataAsset assetData)
    {
        _circuitData = assetData.Data;
        _image.sprite = _circuitData.MenuImage;
    }

    private void HandleSelect() =>
        CircuitMenu.HandleCircuitSelected(_circuitData);

    private void HandleShowInfo() =>
        CircuitMenu.HandleShowCircuitInfo(_circuitData);
}