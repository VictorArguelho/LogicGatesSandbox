using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class RestoreSpawner
{
    private static readonly Dictionary<ulong, IElement> _spawnedElements = new();
    private static WireRestoreData[] _cables;

    public static void Spawn(CircuitRestoreData data, Vector2 position)
    {
        _spawnedElements.Clear();
        _cables = data.Cables;

        foreach (var elementRestore in data.Elements)
            SpawnElement(elementRestore, position);

        foreach (var cableRestore in data.Cables)
            SpawnCable(cableRestore);

        foreach (var element in _spawnedElements.Values)
            element.RefreshState();
    }

    private static void SpawnElement(ElementRestoreData data, Vector2 position)
    {
        var element = CircuitSpawner.SpawnElement(
            data.ElementData, 
            position + data.RelativePosition
        );

        foreach (var nodeRestore in data.SignalNodes)
        {
            var identifier = nodeRestore.Identifier;

            var node = element.GetSignalNode(
                identifier.Index,
                identifier.Type
            );

            if (nodeRestore.IsConnectedIn)
            {
                if (HasConnectionIn(nodeRestore.Identifier))
                    node.SetSignal(nodeRestore.Signal, false);
            }
            else
            {
                node.SetSignal(nodeRestore.Signal, false);
            }                
        }

        _spawnedElements.Add(data.Id, element);
    }

    private static bool HasConnectionIn(SignalNodeIdentifier identifier)
    {
        foreach (var connection in _cables)
            if (connection.InputIdentifier == identifier) 
                return true;

        return false;
    }

    private static void SpawnCable(WireRestoreData data)
    {
        if (
            TryGetSignalNode(data.InputIdentifier, out var inputNode) &&
            TryGetSignalNode(data.OutputIdentifier, out var outputNode)
        )
            SignalNodeManager.Connect(outputNode, inputNode, false);
    }

    private static bool TryGetSignalNode(
        SignalNodeIdentifier identifier,
        out SignalNode node
    )
    {
        node = null;

        if (!_spawnedElements.TryGetValue(identifier.OwnerId, out var element))
            return false;

        node = element.GetSignalNode(identifier.Index, identifier.Type);
        return true;
    }
}