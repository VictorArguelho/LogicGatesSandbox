using UnityEngine;

[RequireComponent(typeof(Selectable))]
public class SelectionFeedback : MonoBehaviour
{
    [SerializeField] private Selectable _selectable;
    [SerializeField] private SelectionResponse _response;

    private void OnEnable()
    {
        _selectable.OnSelected += _response.OnSelected;
        _selectable.OnDeselected += _response.OnDeselected;
    }

    private void OnDisable()
    {
        _selectable.OnSelected -= _response.OnSelected;
        _selectable.OnDeselected -= _response.OnDeselected;
    }
}