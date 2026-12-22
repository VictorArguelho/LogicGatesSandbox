using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Selectable))]
[RequireComponent(typeof(SelectionVisual))]
public class SignalNode : MonoBehaviour
{
    public const int NO_LIMIT_CODE = -1;

    private readonly HashSet<SignalNodeIdentifier> _connectedInputs = new();
    private readonly HashSet<SignalNodeIdentifier> _connectedOutputs = new();
    private Selectable _selectable;

    public SignalNodeIdentifier Identifier { get; private set; }
    public bool State { get; private set; } = false;

    public int InputLimit { get; set; } = NO_LIMIT_CODE;
    public int OutputLimit { get; set; } = NO_LIMIT_CODE;

    public bool CanConnectIn => InputLimit == NO_LIMIT_CODE || _connectedInputs.Count < InputLimit;
    public bool CanConnectOut => OutputLimit == NO_LIMIT_CODE || _connectedOutputs.Count < OutputLimit;

    public event Action<bool> OnStateChange;

    private void Awake() =>
        _selectable = GetComponent<Selectable>();

    private void OnEnable()
    {
        _selectable.OnSelected += HandleSelected;
        SignalNodeManager.RegisterNodeSelectable(_selectable);
    }
        

    private void OnDisable()
    {
        _selectable.OnSelected -= HandleSelected;
        SignalNodeManager.UnregisterNodeSelectable(_selectable);
    }

    public void Initialize(ulong ownerId, uint id) =>
        Identifier = new(ownerId, id);

    public void SetState(bool state)
    {
        if (State == state)
            return;

        State = state;
        OnStateChange?.Invoke(State);
    }

    public void InvertState() =>
        SetState(!State);

    public bool IsConnectedIn(SignalNodeIdentifier identifier) =>
        _connectedInputs.Contains(identifier);

    public bool IsConnectedOut(SignalNodeIdentifier identifier) =>
        _connectedOutputs.Contains(identifier);

    public bool TryConnectIn(SignalNode node)
    {
        if (node == this || !CanConnectIn || IsConnectedIn(node.Identifier))
            return false;

        if (!node.TryConnectOut(this))
            return false;

        _connectedInputs.Add(node.Identifier);
        node.OnStateChange += SetState;

        SetState(node.State);

        return true;
    }

    private bool TryConnectOut(SignalNode node)
    {
        if (node == this)
            return false;

        if (!CanConnectOut)
            return false;

        return _connectedOutputs.Add(node.Identifier);
    }

    public void DisconnectIn(SignalNode node)
    {
        if (_connectedInputs.Remove(node.Identifier))
            node.OnStateChange -= SetState;
    }

    public void DisconnectOut(SignalNode node) =>
        _connectedOutputs.Remove(node.Identifier);

    private void HandleSelected()
    {
        if (CanConnectOut)
            SignalNodeManager.TryStartConnection(this);
    }
}