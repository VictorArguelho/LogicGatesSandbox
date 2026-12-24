using UnityEngine;

[RequireComponent(typeof(Cable))]
public class CableSelectionResponse : SelectionResponse
{
    private Cable _cable;

    private void Awake() =>
        _cable = GetComponent<Cable>();

    public override void OnSelected() =>
        _cable.SetColorsAlpha(SelectionResponse.SELECTED_ALPHA_RATIO);

    public override void OnDeselected() =>
        _cable.SetColorsAlpha(1f);
}