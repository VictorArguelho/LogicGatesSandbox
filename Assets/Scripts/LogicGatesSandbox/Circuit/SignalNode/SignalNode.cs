using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Selectable))]
[RequireComponent(typeof(SelectionFeedback))]
public class SignalNode : MonoBehaviour
{
    public const int NO_LIMIT_CODE = -1;

    private readonly HashSet<SignalNodeIdentifier> _connectedInputs = new();
    private readonly HashSet<SignalNodeIdentifier> _connectedOutputs = new();

    private Selectable _selectable;

    private int _inputLimit = 1;

    public SignalNodeIdentifier Identifier { get; private set; }
    public bool Signal { get; private set; } = false;

    public int InputLimit
    {
        get => _inputLimit;
        set => _inputLimit = Mathf.Clamp(value, 0, 1);
    }
    public int OutputLimit { get; set; } = NO_LIMIT_CODE;

    public bool CanConnectIn => _connectedInputs.Count < InputLimit;
    public bool CanConnectOut => OutputLimit == NO_LIMIT_CODE || _connectedOutputs.Count < OutputLimit;

    public event Action<bool> OnSignalChange;
    public event Action<SignalNode> OnDisconnectIn;
    public event Action<SignalNode> OnDisconnectOut;
    public event Action<SignalNode> OnDelete;
    public event Action OnMove;

    private void Awake() =>
        _selectable = GetComponent<Selectable>();

    private void OnEnable()
    {
        _selectable.OnSelected += HandleSelected;
        _selectable.OnDelete += HandleDelete;
        SignalNodeManager.RegisterNodeSelectable(_selectable);
    }
        

    private void OnDisable()
    {
        _selectable.OnSelected -= HandleSelected;
        _selectable.OnDelete -= HandleDelete;
        SignalNodeManager.UnregisterNodeSelectable(_selectable);
    }

    public void Initialize(ulong ownerId, uint id) =>
        Identifier = new(ownerId, id);

    public void Moved() =>
        OnMove?.Invoke();

    public Vector2 GetPosition() =>
        transform.position;

    public void SetSignal(bool state)
    {
        if (Signal == state)
            return;

        Signal = state;
        OnSignalChange?.Invoke(Signal);
    }

    public void InvertSignal() =>
        SetSignal(!Signal);

    public bool IsConnectedIn(SignalNodeIdentifier identifier) =>
        _connectedInputs.Contains(identifier);

    public bool IsConnectedOut(SignalNodeIdentifier identifier) =>
        _connectedOutputs.Contains(identifier);

    public void Disconnect(SignalNode node)
    {
        DisconnectIn(node);
        DisconnectOut(node);

        node.DisconnectIn(this);
        node.DisconnectOut(this);
    }

    public bool TryConnectIn(SignalNode node)
    {
        if (node == this || !CanConnectIn || IsConnectedIn(node.Identifier))
            return false;

        if (!node.TryConnectOut(this))
            return false;

        ConnectIn(node);
        return true;
    }

    private bool TryConnectOut(SignalNode node)
    {
        if (node == this || !CanConnectOut || IsConnectedOut(node.Identifier))
            return false;

        ConnectOut(node);
        return true;
    }

    private void DisconnectIn(SignalNode node)
    {
        if (_connectedInputs.Remove(node.Identifier))
        {
            node.OnSignalChange -= SetSignal;
            node.OnDelete -= DisconnectIn;
            OnDisconnectIn?.Invoke(node);
            SetSignal(false);
        }
    }

    private void DisconnectOut(SignalNode node)
    {
        if (_connectedOutputs.Remove(node.Identifier))
        {
            node.OnDelete -= DisconnectOut;

            OnDisconnectOut?.Invoke(node);
        }     
    }

    private void ConnectIn(SignalNode node)
    {
        _connectedInputs.Add(node.Identifier);

        node.OnSignalChange += SetSignal;
        node.OnDelete += DisconnectIn;

        SetSignal(node.Signal);
    }

    private void ConnectOut(SignalNode node)
    {
        _connectedOutputs.Add(node.Identifier);

        node.OnDelete += DisconnectOut;
    }

    private void HandleSelected()
    {
        if (CanConnectOut)
            SignalNodeManager.TryStartConnection(this);
    }

    private void HandleDelete(Selectable selectable) =>
        OnDelete?.Invoke(this);
}