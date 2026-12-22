using UnityEngine;

[RequireComponent(typeof(SelectionVisual))]
[RequireComponent(typeof(Interactable))]
[RequireComponent(typeof(Selectable))]
public abstract class CircuitComponent : MonoBehaviour
{
    private Interactable _interactable;

    public ulong Id { get; private set; }

    protected virtual void Awake() =>
        _interactable = GetComponent<Interactable>();

    protected virtual void OnEnable() =>
        _interactable.OnInteract += OnInteract;

    protected virtual void OnDisable() =>
        _interactable.OnInteract -= OnInteract;

    public virtual void Initialize(CircuitComponentData data, ulong id) =>
        Id = id;

    protected virtual void OnInteract() { }
}