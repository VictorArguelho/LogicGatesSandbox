using UnityEngine;

[RequireComponent(typeof(Cable))]
[RequireComponent(typeof(Selectable))]
[RequireComponent(typeof(Interactable))]
public class CircuitCable : MonoBehaviour
{
    private Cable _cable;
    private Selectable _selectable;

    private SignalNode _output;
    private SignalNode _input;

    public SignalNodeIdentifier OutputIdentifier => _output.Identifier;
    public SignalNodeIdentifier InputIdentifier => _input.Identifier;

    private void Awake()
    {
        _cable = GetComponent<Cable>();
        _selectable = GetComponent<Selectable>();

        _selectable.OnDelete += HandleDelete;
        GetComponent<Interactable>().CanBeMoved = false;
    }
        

    public void Initialize(SignalNode output, SignalNode input)
    {
        if (_output != null || _input != null)
            return;

        _output = output;
        _input = input;

        RefreshPoints();
        _cable.Signal = output.Signal;

        _output.OnMove += RefreshPoints;
        _input.OnMove += RefreshPoints;

        _output.OnDisconnectOut += HandleOutDisconnected;
        _input.OnDisconnectIn += HandleInDisconnected;

        _output.OnSignalChange += _cable.SetSignal;
    }

    private void HandleOutDisconnected(SignalNode input)
    {
        if (input == _input)
            _selectable.Delete();
    }

    private void HandleInDisconnected(SignalNode output)
    {
        if (output == _output)
            _selectable.Delete();
    }

    private void HandleDelete(Selectable selectable)
    {
        if (_input == null)
            return;

        SignalNodeManager.Disconnect(_output, _input);

        _output.OnMove -= RefreshPoints;
        _input.OnMove -= RefreshPoints;

        _output.OnDisconnectOut -= HandleOutDisconnected;
        _input.OnDisconnectIn -= HandleInDisconnected;

        _output.OnSignalChange -= _cable.SetSignal;
    }

    private void RefreshPoints()
    {
        _cable.SetPoints(
            _output.GetPosition(),
            _input.GetPosition()
        );
    }
}