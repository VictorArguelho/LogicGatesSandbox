using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectedCircuitDisplay : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private TMP_Text _name;

    private void Awake() =>
        CircuitMenu.OnCircuitSelect += UpdateDisplay;

    private void UpdateDisplay(CircuitData data)
    {
        _image.sprite = data.MenuImage;
        _name.text = data.Name;
    }
}