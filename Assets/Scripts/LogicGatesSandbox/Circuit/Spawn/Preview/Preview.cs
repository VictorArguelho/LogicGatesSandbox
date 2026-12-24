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

    public void Initialize(Sprite sprite, float scale, Vector2 startPosition)
    {
        _previewObject = new GameObject("Preview");
        _previewObject.transform.position = startPosition;
        _previewObject.transform.localScale = Vector2.one * scale;

        var renderer = _previewObject.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = PREVIEW_COLOR;

        InputManager.OnMouseMove += HandleMouseMoved;
        InputManager.OnSpawn += EndPreview;
    }

    private void EndPreview()
    {
        Destroy(_previewObject);
        Destroy(this);

        InputManager.OnMouseMove -= HandleMouseMoved;
        InputManager.OnSpawn -= EndPreview;
    }

    private void HandleMouseMoved() =>
        _previewObject.transform.position += (Vector3)InputManager.MouseWordlTranslation;
}