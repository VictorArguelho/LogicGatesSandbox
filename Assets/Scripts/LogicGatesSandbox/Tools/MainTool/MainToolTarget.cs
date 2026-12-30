using System;
using UnityEngine;

public class MainToolTarget : MonoBehaviour
{
    [SerializeField] private Selectable _selectable;

    private bool _canBeMoved = true;
    private bool _canBeDeleted = true;
    private bool _canBeInteracted = true;

    public ToolCode InteractionTool { get; set; }

    public bool CanBeMoved
    {
        get => _canBeMoved;
        set
        {
            if (_canBeMoved == value)
                return;

            _canBeMoved = value;
            Register();
        }
    }

    public bool CanBeDeleted
    {
        get => _canBeDeleted;
        set
        {
            if (_canBeDeleted == value)
                return;

            _canBeDeleted = value;
            Register();
        }
    }

    public bool CanBeInteracted
    {
        get => _canBeInteracted;
        set
        {
            if (_canBeInteracted == value)
                return;

            _canBeInteracted = value;
            Register();
        }
    }

    public event Action OnMove;
    public event Action OnInteract;

    private void OnEnable()
    {
        _selectable.OnSelected += Register;
        _selectable.OnDeselected += Unregister;

        if (_selectable.IsSelected)
            Register();
    }

    private void OnDisable()
    {
        _selectable.OnSelected -= Register;
        _selectable.OnDeselected -= Unregister;
        Unregister();
    }

    private void Register()
    {
        Unregister();

        if (!_selectable.IsSelected)
            return;

        if (CanBeMoved)
            MainToolManager.OnDrag += HandleMove;

        if (CanBeDeleted)
            MainToolManager.OnDelete += HandleDelete;

        if (CanBeInteracted)
            MainToolManager.OnInteract += HandleInteract;
    }

    private void Unregister()
    {
        MainToolManager.OnDrag -= HandleMove;
        MainToolManager.OnDelete -= HandleDelete;
        MainToolManager.OnInteract -= HandleInteract;
    }

    private void HandleMove(Vector2 translation)
    {
        if (ToolManager.CurrentTool != InteractionTool)
            return;

        transform.Translate(translation);
        OnMove?.Invoke();
    }  

    private void HandleInteract()
    {
        if (ToolManager.CurrentTool != InteractionTool)
            return;

        OnInteract?.Invoke();
    }

    private void HandleDelete()
    {
        if (ToolManager.CurrentTool != InteractionTool)
            return;

        _selectable.Delete();
    }
}