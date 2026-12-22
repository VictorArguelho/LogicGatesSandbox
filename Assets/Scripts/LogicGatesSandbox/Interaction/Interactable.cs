using System;
using UnityEngine;

[RequireComponent(typeof(Selectable))]
public class Interactable : MonoBehaviour
{
    private Selectable _selectable;

    public event Action OnInteract;

    private void Awake() =>
        _selectable = GetComponent<Selectable>();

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
        InteractionManager.OnDrag += HandleMove;
        InteractionManager.OnDelete += HandleDelete;
        InteractionManager.OnInteract += HandleInteract;
    }

    private void Unregister()
    {
        InteractionManager.OnDrag -= HandleMove;
        InteractionManager.OnDelete -= HandleDelete;
        InteractionManager.OnInteract -= HandleInteract;
    }

    private void HandleMove(Vector2 translation) =>
        transform.Translate(translation);

    private void HandleInteract() =>
        OnInteract?.Invoke();


    private void HandleDelete() =>
        _selectable.Delete();
}