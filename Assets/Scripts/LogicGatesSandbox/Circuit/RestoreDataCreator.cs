using UnityEngine;

public static class RestoreDataCreator
{
    public static CircuitRestoreData Create(IElement[] elements, Wire[] cables, Vector2 relativePosition) =>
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
    ) =>
        new(
            element.Data,
            element.Id,
            element.Position - relativePosition,
            element.SignalNodesRestoreData
        );

    private static WireRestoreData[] GetCablesRestoreData(Wire[] cables)
    {
        var cablesRestoreData = new WireRestoreData[cables.Length];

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