using System;
using UnityEngine;

[RequireComponent(typeof(ISelectionBounds))]
public class Selectable : MonoBehaviour
{
    private ISelectionBounds _bounds;

    public bool IsSelected { get; private set; }

    public event Action OnSelected;
    public event Action OnDeselected;
    public event Action<Selectable> OnDelete;

    private void Awake() =>
        _bounds = GetComponent<ISelectionBounds>();

    private void OnEnable() =>
        SelectionManager.RegisterSelectable(this);
        

    private void OnDisable() =>
        SelectionManager.UnregisterSelectable(this);

    public void Select()
    {
        if (IsSelected)
            return;

        IsSelected = true;
        OnSelected?.Invoke();
    }

    public void Deselect()
    {
        if (!IsSelected)
            return;

        IsSelected = false;
        OnDeselected?.Invoke();
    }

    public void Delete()
    {
        OnDelete?.Invoke(this);
        Destroy(gameObject);
    }

    public bool IsUnderMouse() =>
        GetBounds().ContainsPoint(InputManager.MouseWorldPosition);

    public bool IsOnArea(Bounds bounds) =>
        GetBounds().Intersects(bounds);

    private OrientedBounds GetBounds() =>
        _bounds.GetBounds();
}