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
}