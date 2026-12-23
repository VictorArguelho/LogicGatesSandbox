using UnityEngine;

[RequireComponent(typeof(Cable))]
public class CableSelectionResponse : MonoBehaviour, ISelectionResponse
{
    private Cable _cable;

    private void Awake() =>
        _cable = GetComponent<Cable>();

    public void OnSelected() =>
        _cable.SetColorsAlpha(ISelectionResponse.SELECTED_ALPHA_RATIO);

    public void OnDeselected() =>
        _cable.SetColorsAlpha(1f);
}