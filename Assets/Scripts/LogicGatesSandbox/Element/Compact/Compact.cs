using UnityEngine;

public class Compact : IElement
{
    public ElementData Data => throw new System.NotImplementedException();

    public ulong Id => throw new System.NotImplementedException();

    public Vector2 Position => throw new System.NotImplementedException();

    public SignalNodeRestoreData[] SignalNodesRestoreData => throw new System.NotImplementedException();

    public SignalNode GetSignalNode(int index, SignalNodeType type)
    {
        throw new System.NotImplementedException();
    }

    public void RefreshState()
    {
        throw new System.NotImplementedException();
    }
}