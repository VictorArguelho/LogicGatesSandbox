using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class CableRenderer : MonoBehaviour
{
    [Header("Rendering")]
    [SerializeField] private string _sortingLayerName = "Default";
    [SerializeField] private int _sortingOrder;

    [Header("Geometry")]
    [SerializeField, Min(0.01f)] private float _width = 0.2f;
    [SerializeField, Min(1)] private int _cornerSegments = 8;

    [Header("Arrows")]
    [SerializeField, Min(0.01f)] private float _arrowSpacing = 0.4f;
    [SerializeField, Min(0.01f)] private float _arrowLength = 0.12f;
    [SerializeField, Range(0.01f, 1f)] private float _arrowWidth = 0.5f;

    [Header("Inactive Colors")]
    [SerializeField] private Color _inactiveCableColor = Color.gray;
    [SerializeField] private Color _inactiveArrowColor = new(0.25f, 0.25f, 0.25f);

    [Header("Active Colors")]
    [SerializeField] private Color _activeCableColor = Color.blue;
    [SerializeField] private Color _activeArrowColor = Color.cyan;

    public Color InactiveCableColor
    {
        get => _inactiveCableColor;
        set => _inactiveCableColor = value;
    }

    public Color InactiveArrowColor
    {
        get => _inactiveArrowColor;
        set => _inactiveArrowColor = value;
    }

    public Color ActiveCableColor
    {
        get => _activeCableColor;
        set => _activeCableColor = value;
    }

    public Color ActiveArrowColor
    {
        get => _activeArrowColor;
        set => _activeArrowColor = value;
    }

    private MeshFilter _meshFilter;
    private MeshRenderer _meshRenderer;
    private Mesh _mesh;

    private readonly List<Vector3> _vertices = new();
    private readonly List<int> _cableTriangles = new();
    private readonly List<int> _arrowTriangles = new();

    private MaterialPropertyBlock _propertyBlock;

    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorProperty = Shader.PropertyToID("_Color");

    private bool _isPowered;

    private void Awake()
    {
        Initialize();

        _propertyBlock = new MaterialPropertyBlock();

        UpdateColors();
    }

    private void OnDestroy()
    {
        if (_mesh != null)
            Destroy(_mesh);
    }

    private void Initialize()
    {
        _meshFilter = GetComponent<MeshFilter>();
        _meshRenderer = GetComponent<MeshRenderer>();

        _meshRenderer.sortingLayerName = _sortingLayerName;
        _meshRenderer.sortingOrder = _sortingOrder;

        _mesh = new()
        {
            name = "Cable Mesh"
        };

        _mesh.MarkDynamic();

        _meshFilter.sharedMesh = _mesh;
    }

    public float GetWidth() => _width;

    public void SetPoints(Vector2 pointA, Vector2 pointB)
    {
        if (_mesh == null)
            Initialize();

        _mesh.Clear();

        _vertices.Clear();
        _cableTriangles.Clear();
        _arrowTriangles.Clear();

        Vector3 start = transform.InverseTransformPoint(pointA);
        Vector3 end = transform.InverseTransformPoint(pointB);

        Vector2 localStart = start;
        Vector2 localEnd = end;

        Vector2 direction = localEnd - localStart;
        float length = direction.magnitude;

        if (length <= 0.0001f)
            return;

        direction /= length;

        Vector2 normal = new(
            -direction.y,
            direction.x
        );

        GenerateCable(localStart, localEnd, direction, normal);

        GenerateArrows(localStart, length, direction, normal);

        _mesh.SetVertices(_vertices);

        _mesh.subMeshCount = 2;

        _mesh.SetTriangles(_cableTriangles, 0);
        _mesh.SetTriangles(_arrowTriangles, 1);

        _mesh.RecalculateBounds();
    }

    private void GenerateCable(
        Vector2 start,
        Vector2 end,
        Vector2 direction,
        Vector2 normal
    )
    {
        float radius = _width * 0.5f;

        int startIndex = _vertices.Count;

        for (int i = 0; i <= _cornerSegments; i++)
        {
            float angle = Mathf.PI * i / _cornerSegments;

            Vector2 offset =
                Mathf.Cos(angle) * radius * normal -
                Mathf.Sin(angle) * radius * direction;

            AddVertex(start + offset);
        }

        for (int i = 0; i <= _cornerSegments; i++)
        {
            float angle = Mathf.PI * i / _cornerSegments;

            Vector2 offset =
                Mathf.Cos(angle) * radius * -normal +
                Mathf.Sin(angle) * radius * direction;

            AddVertex(end + offset);
        }

        int centerIndex = _vertices.Count;

        AddVertex((start + end) * 0.5f);

        int perimeterCount = centerIndex - startIndex;

        for (int i = 0; i < perimeterCount; i++)
        {
            int next = startIndex + (i + 1) % perimeterCount;

            _cableTriangles.Add(centerIndex);
            _cableTriangles.Add(startIndex + i);
            _cableTriangles.Add(next);
        }
    }

    private void GenerateArrows(
        Vector2 start,
        float length,
        Vector2 direction,
        Vector2 normal
    )
    {
        float halfArrowWidth = _width * _arrowWidth * 0.5f;

        float maxArrowLength = _width * 0.8f;

        float actualArrowLength = Mathf.Min(
            _arrowLength,
            maxArrowLength
        );

        if (actualArrowLength <= 0f || _arrowSpacing <= 0f)
            return;

        for (
            float distance = _arrowSpacing * 0.5f;
            distance + actualArrowLength < length - _width * 0.5f;
            distance += _arrowSpacing)
        {
            Vector2 position = start + direction * distance;

            int index = _vertices.Count;

            AddVertex(position + normal * halfArrowWidth);
            AddVertex(position - normal * halfArrowWidth);
            AddVertex(position + direction * actualArrowLength);

            _arrowTriangles.Add(index);
            _arrowTriangles.Add(index + 1);
            _arrowTriangles.Add(index + 2);
        }
    }

    private void AddVertex(Vector2 position)
    {
        _vertices.Add(position);
    }

    public void SetPowered(bool powered)
    {
        if (_isPowered == powered)
            return;

        _isPowered = powered;
        UpdateColors();
    }

    public void UpdateColors()
    {
        if (_meshRenderer == null || _propertyBlock == null)
            return;

        Color cableColor = _isPowered
            ? ActiveCableColor
            : InactiveCableColor;

        Color arrowColor = _isPowered
            ? ActiveArrowColor
            : InactiveArrowColor;

        _propertyBlock.Clear();
        _propertyBlock.SetColor(BaseColor, cableColor);
        _propertyBlock.SetColor(ColorProperty, cableColor);

        _meshRenderer.SetPropertyBlock(_propertyBlock, 0);

        _propertyBlock.Clear();
        _propertyBlock.SetColor(BaseColor, arrowColor);
        _propertyBlock.SetColor(ColorProperty, arrowColor);

        _meshRenderer.SetPropertyBlock(_propertyBlock, 1);
    }
}