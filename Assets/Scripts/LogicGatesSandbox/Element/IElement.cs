using UnityEngine;

public interface IElement
{
    public ElementData Data { get; }
    public ulong Id { get; }
    public Vector2 Position { get; }
    public SignalNodeRestoreData[] SignalNodesRestoreData { get; }

    public SignalNode GetSignalNode(int index, SignalNodeType type);
    public void RefreshState();
}