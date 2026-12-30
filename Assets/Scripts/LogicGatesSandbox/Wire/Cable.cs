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

    public OrientedBounds GetBounds()
    {
        Vector2 direction = _destination - _origin;
        float length = direction.magnitude;

        if (length <= 0.0001f)
            return new OrientedBounds(
                _origin,
                Vector2.right,
                Vector2.up,
                Vector2.zero
            );

        direction /= length;

        Vector2 normal = new(-direction.y, direction.x);

        float halfWidth = _renderer.GetWidth() * 0.5f;

        return new OrientedBounds(
            (_origin + _destination) * 0.5f,
            direction,
            normal,
            new Vector2(
                length * 0.5f + halfWidth,
                halfWidth
            )
        );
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