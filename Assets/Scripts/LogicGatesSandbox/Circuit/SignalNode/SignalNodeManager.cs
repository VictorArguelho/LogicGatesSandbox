using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

[AutoStaticsCleanup]
public partial class SignalNodeManager : Singleton<SignalNodeManager>
{
    private static readonly HashSet<Selectable> _nodesSelectable = new();

    public static bool IsConnecting { get; private set; } = false;
    public static SignalNode ConnectingOutputNode { get; private set; }

    public static event Action<SignalNode> OnStartConnection;
    public static event Action OnEndConnection;
    public static event Action<SignalNode, SignalNode> OnConnect;

    protected override void Awake()
    {
        base.Awake();
        InputManager.OnEndSelect += TryEndConnection;
    }

    public static void RegisterNodeSelectable(Selectable nodeSelectable) =>
        _nodesSelectable.Add(nodeSelectable);

    public static void UnregisterNodeSelectable(Selectable nodeSelectable) =>
        _nodesSelectable.Remove(nodeSelectable);

    public static void Connect(SignalNode output, SignalNode input, bool doColaterals = true)
    {
        if (input.TryConnectIn(output, doColaterals))
            OnConnect?.Invoke(output, input);
    }

    public static void Disconnect(SignalNode output, SignalNode input)
    {
        if (!output.IsConnectedOut(input.Identifier) || !input.IsConnectedIn(output.Identifier))
            return;

        output.Disconnect(input);
        input.Disconnect(output);
    }

    public static void TryStartConnection(SignalNode node)
    {
        if (ToolManager.CurrentTool != ToolCode.Cable || IsConnecting)
            return;

        ConnectingOutputNode = node;
        IsConnecting = true;
        OnStartConnection?.Invoke(ConnectingOutputNode);
    }

    private static void TryEndConnection()
    {
        if (!IsConnecting)
            return;

        var node = GetNodeUnderMouse();

        if (node == null)
        {
            EndConnection();
            return;
        }

        if (node.TryConnectIn(ConnectingOutputNode))
            OnConnect?.Invoke(ConnectingOutputNode, node);

        EndConnection();
    }

    private static SignalNode GetNodeUnderMouse()
    {
        foreach (var nodeSelectable in _nodesSelectable)
        {
            if (nodeSelectable.IsUnderMouse())
                return nodeSelectable.GetComponent<SignalNode>();
        }

        return null;
    }

    private static void EndConnection()
    {
        IsConnecting = false;
        ConnectingOutputNode = null;
        OnEndConnection?.Invoke();
    }
}