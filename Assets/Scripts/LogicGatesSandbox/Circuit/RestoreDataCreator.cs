using UnityEngine;

public static class RestoreDataCreator
{
    public static CircuitRestoreData Create(IElement[] elements, CircuitCable[] cables, Vector2 relativePosition) =>
        new(
            GetElementsRestoreData(elements, relativePosition),
            GetCablesRestoreData(cables)
        );

    private static ElementRestoreData[] GetElementsRestoreData(
        IElement[] elements,
        Vector2 relativePosition
    )
    {
        var restoreData = new ElementRestoreData[elements.Length];

        for (int i = 0; i < restoreData.Length; i++)
            restoreData[i] = GetElementRestoreData(elements[i], relativePosition);

        return restoreData;
    }

    private static ElementRestoreData GetElementRestoreData(
        IElement element,
        Vector2 relativePosition
    )
    {
        Debug.Log($"Creating RestoreData | ID: {element.Id}");

        var nodes = element.SignalNodesRestoreData;

        foreach (var node in nodes)
        {
            Debug.Log(
                $"Saving Node | ID: {node.Identifier.OwnerId} | " +
                $"Index: {node.Identifier.Index} | " +
                $"IsInput: {node.Identifier.IsInput} | " +
                $"Signal: {node.Signal}"
            );
        }

        return new(
            element.Data,
            element.Id,
            element.Position - relativePosition,
            nodes
        );
    }

    private static CableRestoreData[] GetCablesRestoreData(CircuitCable[] cables)
    {
        var cablesRestoreData = new CableRestoreData[cables.Length];

        for (int i = 0; i < cablesRestoreData.Length; i++)
        {
            var cable = cables[i];

            cablesRestoreData[i] = new(
                cable.OutputIdentifier,
                cable.InputIdentifier
            );
        }

        return cablesRestoreData;
    }
}