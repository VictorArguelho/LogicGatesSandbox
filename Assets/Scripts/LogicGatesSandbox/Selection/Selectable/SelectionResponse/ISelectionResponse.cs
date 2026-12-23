public interface ISelectionResponse
{
    const float SELECTED_ALPHA_RATIO = 0.5f;

    public void OnSelected();
    public void OnDeselected();
}