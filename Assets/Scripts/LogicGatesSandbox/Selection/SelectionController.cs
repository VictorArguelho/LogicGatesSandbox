using System.Collections.Generic;
using System.Linq;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class SelectionController : Singleton<SelectionController>
{
    private static readonly HashSet<Selectable> _selected = new();
    private static readonly HashSet<Selectable> _areaSelected = new();

    public static bool IsSelectingArea { get; private set; }
    public static Vector2 StartSelectionPoint { get; private set; }

    private void Start()
    {
        InputManager.OnStartSelect += HandleStartSelect;
        InputManager.OnEndSelect += HandleEndSelect;
        ToolManager.OnToolChange += (tool) => DeselectAll();
    }

    private void OnDestroy()
    {
        InputManager.OnStartSelect -= HandleStartSelect;
        InputManager.OnEndSelect -= HandleEndSelect;
    }

    public static Selectable[] GetAllSelected() =>
        _selected.ToArray();

    public static void Deselect(Selectable selectable)
    {
        if (_selected.Remove(selectable))
        {
            selectable.Deselect();
            selectable.OnDelete -= Deselect;
        }
    }

    private static void HandleStartSelect()
    {
        if (ToolManager.IsTool(ToolCode.Wiring, ToolCode.Compact))
        {
            TrySelectUnderMouse();
            return;
        }

        if (!TrySelectUnderMouse())
        {
            IsSelectingArea = true;
            StartSelectionPoint = InputManager.MouseWorldPosition;
        } 
    }

    private static void HandleEndSelect()
    {
        if (!IsSelectingArea)
        {
            TrySelectUnderMouse();
            return;
        }
            

        IsSelectingArea = false;

        if (!InputManager.IsShiftPressed)
            DeselectAll();

        SelectionManager.SelectUnderArea(GetAreaBounds(InputManager.MouseWorldPosition), _areaSelected);
        SelectAllAreaSelected();
    }

    private static bool TrySelectUnderMouse()
    {
        var exists = SelectionManager.TrySelectUnderMouse(out var selected);

        if (exists)
        {
            if (!InputManager.IsShiftPressed)
                DeselectAll();

            Select(selected);
        }

        return exists;
    }

    private static void SelectAllAreaSelected()
    {
        foreach (var selectable in _areaSelected)
            Select(selectable);

        _areaSelected.Clear();
    }

    private static void DeselectAll()
    {
        while (_selected.Count > 0)
            Deselect(_selected.First());
    }

    private static void Select(Selectable selectable)
    {
        if (_selected.Add(selectable))
        {
            selectable.Select();
            selectable.OnDelete += Deselect;
        }
    }

    private static Bounds GetAreaBounds(Vector2 finalSelectionPoint)
    {
        Bounds bounds = new();

        bounds.SetMinMax(
            Vector3.Min(StartSelectionPoint, finalSelectionPoint),
            Vector3.Max(StartSelectionPoint, finalSelectionPoint)
        );

        return bounds;
    }
}