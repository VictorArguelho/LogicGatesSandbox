using System.Linq;
using UnityEngine;

public abstract class CircuitComponent : MonoBehaviour, IElement
{
    [Header("References")]
    [SerializeField] protected Selectable _selectable;
    [SerializeField] protected Interactable _interactable;

    [Header("SignalNodes")]
    [SerializeField] protected SignalNode[] _inputs;
    [SerializeField] protected SignalNode[] _outputs;
    [SerializeField] protected SignalNode[] _bidirectional;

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

        SetupSignalNodes();

        if (_inputs.Length > 0)
            OnRefreshOutput();
    }

    public SignalNode GetSignalNode(int index, SignalNodeType type)
    {
        if (type == SignalNodeType.Input)
            return _inputs[index];

        if (type == SignalNodeType.Output)
            return _outputs[index];

        if (type == SignalNodeType.Bidirectional)
            return _bidirectional[index];

        return null;
    }

    public void Refresh() =>
        OnRefreshOutput();

    protected virtual void OnInteract() { }
    protected virtual void OnInputChange(bool signal, SignalNode node)  =>
        OnRefreshOutput();
    protected virtual void OnRefreshOutput() { }

    private void SetupSignalNodes()
    {
        for (int i = 0; i < _inputs.Length; i++)
            SetupSignalGate(_inputs[i], i, SignalNodeType.Input);

        for (int i = 0; i < _outputs.Length; i++)
            SetupSignalGate(_outputs[i], i, SignalNodeType.Output);

        for (int i = 0; i < _bidirectional.Length; i++)
            SetupSignalGate(_bidirectional[i], i, SignalNodeType.Bidirectional);
    }

    private void SetupSignalGate(
        SignalNode node, 
        int index, 
        SignalNodeType type
    )
    {
        _interactable.OnMove += node.Moved;
        _selectable.OnDelete += (selectable) => node.Delete();
        node.Initialize(Id, index, type);

        if (type == SignalNodeType.Input || type == SignalNodeType.Bidirectional)
            node.OnSignalChange += (signal) => OnInputChange(signal, node);
    }

    private SignalNodeRestoreData[] GetSignalNodesRestoreData() =>
        _inputs
        .Concat(_outputs)
        .Concat(_bidirectional)
        .Select(node => node.GetRestoreData())
        .ToArray();
}