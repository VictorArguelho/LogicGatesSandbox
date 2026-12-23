using UnityEngine;

[RequireComponent(typeof(CableRenderer))]
public class Cable : MonoBehaviour
{
    private CableRenderer _renderer;
    private Vector2 _origin;
    private Vector2 _destination;
    private bool _signal = false;

    public Vector2 Origin
    {
        get => _origin;
        set
        {
            if (_origin == value)
                return;

            _origin = value;
            _renderer.SetPoints(Origin, Destination);
        }
    }

    public Vector2 Destination
    {
        get => _destination;
        set
        {
            if (_destination == value)
                return;

            _destination = value;
            _renderer.SetPoints(Origin, Destination);
        }
    }

    public bool Signal
    {
        get => _signal;
        set
        {
            if (_signal == value)
                return;

            _signal = value;
            _renderer.SetPowered(Signal);
        }
    }

    private void Awake()
    {
        _renderer = GetComponent<CableRenderer>();
        _renderer.SetPowered(Signal);
    }

    public Bounds GetBounds()
    {
        Vector3 min = Vector3.Min(
            transform.InverseTransformPoint(_origin),
            transform.InverseTransformPoint(_destination)
        );

        Vector3 max = Vector3.Max(
            transform.InverseTransformPoint(_origin),
            transform.InverseTransformPoint(_destination)
        );

        Bounds bounds = new((min + max) * 0.5f, max - min);
        bounds.Expand(_renderer.GetWidth());

        return bounds;
    }

    public void SetSignal(bool signal)
    {
        Signal = signal;
    }

    public void SetPoints(Vector2 origin, Vector2 destination)
    {
        _origin = origin;
        _destination = destination;

        _renderer.SetPoints(_origin, _destination);
    }

    public void SetColorsAlpha(float alpha)
    {
        _renderer.InactiveCableColor = new(
            _renderer.InactiveCableColor.r,
            _renderer.InactiveCableColor.g,
            _renderer.InactiveCableColor.b,
            alpha
        );

        _renderer.InactiveArrowColor = new(
            _renderer.InactiveArrowColor.r,
            _renderer.InactiveArrowColor.g,
            _renderer.InactiveArrowColor.b,
            alpha
        );

        _renderer.ActiveCableColor = new(
            _renderer.ActiveCableColor.r,
            _renderer.ActiveCableColor.g,
            _renderer.ActiveCableColor.b,
            alpha
        );

        _renderer.ActiveArrowColor = new(
            _renderer.ActiveArrowColor.r,
            _renderer.ActiveArrowColor.g,
            _renderer.ActiveArrowColor.b,
            alpha
        );

        _renderer.UpdateColors();
    }
}