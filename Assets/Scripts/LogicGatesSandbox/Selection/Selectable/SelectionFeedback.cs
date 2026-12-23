using UnityEngine;

[RequireComponent(typeof(ISelectionResponse))]
[RequireComponent(typeof(Selectable))]
public class SelectionFeedback : MonoBehaviour
{
    private ISelectionResponse _response;
    private Selectable _selectable;
    
    private void Awake()
    {
        _response = GetComponent<ISelectionResponse>();
        _selectable = GetComponent<Selectable>();
    }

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