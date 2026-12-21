using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class SelectionManager : Singleton<SelectionManager>
{
    private static readonly HashSet<Selectable> _registered = new();

    public static bool TrySelectUnderMouse(out Selectable selected)
    {
        foreach (var selectable in _registered)
        {
            if (!selectable.IsUnderMouse())
                continue;

            selected = selectable;
            return true;
        }

        selected = null;
        return false;
    }

    public static void SelectUnderArea(Bounds area, ICollection<Selectable> selected)
    {
        foreach (var selectable in _registered)
        {
            if (!selectable.IsOnArea(area))
                continue;

            selected.Add(selectable);
        }
    }

    public static void RegisterSelectable(Selectable selectable) =>
        _registered.Add(selectable);

    public static void UnregisterSelectable(Selectable selectable) =>
        _registered.Remove(selectable);
}