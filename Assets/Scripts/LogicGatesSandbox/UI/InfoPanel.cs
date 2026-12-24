using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InfoPanel : MonoBehaviour
{
    [SerializeField] private GameObject _content;
    [SerializeField] private TMP_Text _name;
    [SerializeField] private TMP_Text _description;
    [SerializeField] private Button _closeButton;

    private void Start()
    {
        _content.SetActive(false);
        CircuitMenu.OnShowCircuitInfo += Show;
        _closeButton.onClick.AddListener(Hide);
    }

    private void Show(CircuitData data)
    {
        InputManager.Activated = false;

        _name.text = data.Name;
        _description.text = data.Description;

        _content.SetActive(true);
    }

    private void Hide()
    {
        InputManager.Activated = true;

        _content.SetActive(false);
    }
}