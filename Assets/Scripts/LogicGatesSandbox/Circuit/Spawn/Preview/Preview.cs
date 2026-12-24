using UnityEngine;

public class Preview : MonoBehaviour
{
    private static readonly Color PREVIEW_COLOR = 
        new (
            0.4f, 
            1f, 
            0.4f,
            0.5f
        );

    private GameObject _previewObject;
    private bool _isSpawn;

    public void Initialize(ElementData data, Vector2 startPosition, bool isSpawn)
    {
        _isSpawn = isSpawn;

        _previewObject = new GameObject("Preview");
        _previewObject.transform.position = startPosition;
        _previewObject.transform.localScale = Vector2.one * data.PreviewScale;

        var renderer = _previewObject.AddComponent<SpriteRenderer>();
        renderer.sprite = data.PreviewImage;
        renderer.color = PREVIEW_COLOR;
        renderer.sortingLayerName = "Preview";

        InputManager.OnMouseMove += HandleMouseMoved;

        if (_isSpawn)
            InputManager.OnEndSpawnPreview += EndPreview;
        else
            InputManager.OnEndPastePreview += EndPreview;
    }

    private void EndPreview()
    {
        Destroy(_previewObject);
        Destroy(this);

        InputManager.OnMouseMove -= HandleMouseMoved;

        if (_isSpawn)
            InputManager.OnEndSpawnPreview -= EndPreview;
        else
            InputManager.OnEndPastePreview -= EndPreview;
    }

    private void HandleMouseMoved() =>
        _previewObject.transform.position += (Vector3)InputManager.MouseWorldTranslation;
}