using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class RestoreSpawner
{
    private static readonly Dictionary<ulong, IElement> _spawnedElements = new();

    public static void Spawn(CircuitRestoreData data, Vector2 position)
    {
        _spawnedElements.Clear();

        foreach (var elementRestore in data.Elements)
            SpawnElement(elementRestore, position);

        foreach (var cableRestore in data.Cables)
            SpawnCable(cableRestore);
    }

    private static void SpawnElement(ElementRestoreData data, Vector2 position)
    {
        Debug.Log(
            $"Type: {data.ElementData.Type} | " +
            $"Code: {data.ElementData.ComponentCode} | " +
            $"ID: {data.Id}"
        );

        var element = CircuitSpawner.SpawnElement(
            data.ElementData, 
            position + data.RelativePosition
        );

        foreach (var nodeRestore in data.SignalNodes)
        {
            var identifier = nodeRestore.Identifier;

            var node = element.GetSignalNode(
                identifier.Index,
                identifier.IsInput
            );

            Debug.Log(
                $"Restoring Node | Index: {identifier.Index} | " +
                $"IsInput: {identifier.IsInput} | " +
                $"Saved Signal: {nodeRestore.Signal} | " +
                $"Before: {node.Signal}"
            );

            node.SetSignal(nodeRestore.Signal, false);

            Debug.Log($"After: {node.Signal}");
        }

        _spawnedElements.Add(data.Id, element);
    }

    private static void SpawnCable(CableRestoreData data)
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

        node = element.GetSignalNode(identifier.Index, identifier.IsInput);
        return true;
    }
}