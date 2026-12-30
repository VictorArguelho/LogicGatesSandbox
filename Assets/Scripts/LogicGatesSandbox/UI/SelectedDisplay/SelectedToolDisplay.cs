using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectedToolDisplay : MonoBehaviour
{
    [SerializeField] private SerializableDictionary<ToolCode, Sprite> _toolSprites;
    [SerializeField] private Image _image;
    [SerializeField] private TMP_Text _name;

    private void Awake() =>
        ToolManager.OnToolChange += UpdateDisplay;

    private void UpdateDisplay(ToolCode toolCode)
    {
        _image.sprite = _toolSprites.Dictionary[toolCode];
        _name.text = GetToolName(toolCode);
    }

    private string GetToolName(ToolCode toolCode) =>
        toolCode switch
        {
            ToolCode.Main => "Ferramenta principal",
            ToolCode.Wiring => "Ferramenta de cabeamento",
            ToolCode.Compact => "Ferramenta de compactação",
            _ => "Unknown Tool"
        };
}