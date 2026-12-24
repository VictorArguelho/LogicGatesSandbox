using Mono.Cecil.Cil;
using UnityEngine;

public abstract class CircuitComponent : MonoBehaviour, IElement
{
    [Header("References")]
    [SerializeField] protected Selectable _selectable;
    [SerializeField] protected Interactable _interactable;

    [Header("SignalNodes")]
    [SerializeField] protected SignalNode[] _inputs;
    [SerializeField] protected SignalNode[] _outputs;

    protected CircuitComponentCode Code { get; private set; }

    public ulong Id { get; private set; }
    public ElementData Data { get; private set; }
    public Vector2 Position => transform.position;
    public SignalNodeRestoreData[] SignalNodesRestoreData => GetSignalNodesRestoreData();

    protected virtual void OnEnable() =>
        _interactable.OnInteract += OnInteract;

    protected virtual void OnDisable() =>
        _interactable.OnInteract -= OnInteract;

    public virtual void Initialize(ElementData data, ulong id)
    {
        Data = data;
        Id = id;
        Code = data.ComponentCode;

        SetupInputSignalNodes(_inputs);
        SetupOutputSignalNodes(_outputs);

        if (_inputs.Length > 0)
            OnInputNodeChange(_inputs[0].Signal);
    }

    public SignalNode GetSignalNode(int index, bool isInput) =>
        isInput ? _inputs[index] : _outputs[index];

    protected virtual void OnInteract() { }
    protected virtual void OnInputNodeChange(bool signal) { }

    private void SetupInputSignalNodes(SignalNode[] nodes)
    {
        for (int i = 0; i < nodes.Length; i++)
            SetupSignalGate(nodes[i], i, false);
    }

    private void SetupOutputSignalNodes(SignalNode[] nodes)
    {
        for (int i = 0; i < nodes.Length; i++)
            SetupSignalGate(nodes[i], i, true);
    }

    private void SetupSignalGate(SignalNode node, int index, bool isOutput)
    {
        _interactable.OnMove += node.Moved;
        _selectable.OnDelete += (selectable) => node.Delete();
        node.CanHaveOutputs = isOutput;
        node.Initialize(Id, index, !isOutput);

        if (!isOutput)
            node.OnSignalChange += OnInputNodeChange;
    }

    private SignalNodeRestoreData[] GetSignalNodesRestoreData()
    {
        var inputsCount = _inputs.Length;
        var signalNodesCount = _inputs.Length + _outputs.Length;
        var restoreDatas = new SignalNodeRestoreData[signalNodesCount];

        for (int i = 0; i < inputsCount; i++)
            restoreDatas[i] = _inputs[i].GetRestoreData();

        for (int i = inputsCount; i < signalNodesCount; i++)
            restoreDatas[i] = _outputs[i - inputsCount].GetRestoreData();

        return restoreDatas;
    }
}