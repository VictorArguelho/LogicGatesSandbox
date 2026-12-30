using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Selectable))]
public class SignalNode : MonoBehaviour
{
    private SignalNode _connectedInput;
    private readonly HashSet<SignalNode> _connectedOutputs = new();

    private Selectable _selectable;

    public SignalNodeIdentifier Identifier { get; private set; }
    public bool Signal { get; private set; } = false;
    public bool CanHaveInputs { get; private set; } = true;
    public bool CanHaveOutputs { get; private set; } = true;

    public bool CanConnectIn => _connectedInput == null && CanHaveInputs;
    public bool CanConnectOut => CanHaveOutputs;

    public event Action<bool> OnSignalChange;
    public event Action<bool> OnUpdateSignalVisual;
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

    public void Initialize(ulong ownerId, int index, SignalNodeType type)
    {
        Identifier = new(ownerId, index, type);

        if (type == SignalNodeType.Input)
        {
            CanHaveInputs = true;
            CanHaveOutputs = false;
        }

        if (type == SignalNodeType.Output)
        {
            CanHaveInputs = false;
            CanHaveOutputs = true;
        }

        if (type == SignalNodeType.Bidirectional)
        {
            CanHaveInputs = true;
            CanHaveOutputs = true;
        }
    }

    public SignalNodeRestoreData GetRestoreData() =>
        new(
            Identifier,
            Signal,
            _connectedInput != null
        );    

    public void Delete() =>
        _selectable.Delete();

    public void Moved() =>
        OnMove?.Invoke();

    public Vector2 GetPosition() =>
        transform.position;

    public void SetSignal(bool state, bool doColaterals = true)
    {
        if (Signal == state)
            return;

        Signal = state;
        OnUpdateSignalVisual?.Invoke(Signal);

        if (doColaterals)
            OnSignalChange?.Invoke(Signal);
    }

    public void InvertSignal() =>
        SetSignal(!Signal);

    public bool IsConnectedIn(SignalNode node) =>
        _connectedInput == node;

    public bool IsConnectedOut(SignalNode node) =>
        _connectedOutputs.Contains(node);

    public void Disconnect(SignalNode node)
    {
        DisconnectIn(node);
        DisconnectOut(node);

        node.DisconnectIn(this);
        node.DisconnectOut(this);
    }

    public bool TryConnectIn(SignalNode node, bool doColaterals = true)
    {
        if (node == this || !CanConnectIn || IsConnectedIn(node))
            return false;

        if (!node.TryConnectOut(this))
            return false;

        ConnectIn(node, doColaterals);
        return true;
    }

    private bool TryConnectOut(SignalNode node)
    {
        if (node == this || !CanConnectOut || IsConnectedOut(node))
            return false;

        ConnectOut(node);
        return true;
    }

    private void DisconnectIn(SignalNode node)
    {
        if (_connectedInput != node)
            return;

        _connectedInput = null;

        node.OnSignalChange -= HandleInputSignalChange;
        node.OnDelete -= DisconnectIn;

        OnDisconnectIn?.Invoke(node);
        SetSignal(false);
    }

    private void DisconnectOut(SignalNode node)
    {
        if (_connectedOutputs.Remove(node))
        {
            node.OnDelete -= DisconnectOut;
            OnDisconnectOut?.Invoke(node);
        }
    }

    private void ConnectIn(SignalNode node, bool doColaterals = true)
    {
        _connectedInput = node;

        node.OnSignalChange += HandleInputSignalChange;
        node.OnDelete += DisconnectIn;

        if (doColaterals)
            SetSignal(node.Signal);
    }

    private void ConnectOut(SignalNode node)
    {
        _connectedOutputs.Add(node);

        node.OnDelete += DisconnectOut;
    }

    private void HandleSelected()
    {
        if (CanConnectOut)
            SignalNodeManager.TryStartConnection(this);

        if (!ToolManager.IsTool(ToolCode.Main))
            SelectionController.Deselect(_selectable);
    }

    private void HandleInputSignalChange(bool signal) =>
        SetSignal(signal);

    private void HandleDelete(Selectable selectable) =>
        OnDelete?.Invoke(this);
}