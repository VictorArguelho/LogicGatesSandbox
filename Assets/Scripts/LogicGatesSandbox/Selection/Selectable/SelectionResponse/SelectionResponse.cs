using UnityEngine;

public abstract class SelectionResponse : MonoBehaviour
{
    protected const float SELECTED_ALPHA_RATIO = 0.5f;

    public abstract void OnSelected();
    public abstract void OnDeselected();
}