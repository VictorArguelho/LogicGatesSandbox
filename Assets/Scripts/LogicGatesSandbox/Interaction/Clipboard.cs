using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class Clipboard : Singleton<Clipboard>
{
    private static CircuitRestoreData _restoreData;
    private static bool _wasCopied = false;

    protected override void Awake()
    {
        base.Awake();

        InputManager.OnCopy += HandleCopy;
        InputManager.OnPaste += HandlePaste;
    }

    public static CircuitRestoreData GetRestoreData() =>
        _restoreData;

    private static void HandleCopy()
    {
        var selecteds = SelectionController.GetAllSelected();

        Debug.Log($"Selected count: {selecteds.Length}");

        HashSet<IElement> elements = new();
        List<CircuitCable> cables = new();

        foreach (var selected in selecteds)
        {
            var element = selected.GetComponentInParent<IElement>();

            if (element != null)
                elements.Add(element);

            var cable = selected.GetComponentInParent<CircuitCable>();

            if (cable != null && !cables.Contains(cable))
                cables.Add(cable);

            Debug.Log(
                $"Selected: {selected.name} | " +
                $"Cable: {selected.GetComponentInParent<CircuitCable>()}"
            );
        }

        _restoreData = RestoreDataCreator.Create(
            new List<IElement>(elements).ToArray(),
            cables.ToArray(),
            InputManager.MouseWorldPosition
        );

        _wasCopied = true;
    }

    private static void HandlePaste()
    {
        if (!_wasCopied)
            return;

        CircuitSpawner.SpawnRestore(_restoreData, InputManager.MouseWorldPosition);
    }
}