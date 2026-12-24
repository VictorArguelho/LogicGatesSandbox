using UnityEngine;

[RequireComponent(typeof(SelectionFeedback))]
[RequireComponent(typeof(Interactable))]
[RequireComponent(typeof(Selectable))]
public abstract class CircuitComponent : MonoBehaviour
{
    protected Interactable Interactable { get; private set; }

    public ulong Id { get; private set; }

    protected virtual void Awake() =>
        Interactable = GetComponent<Interactable>();

    protected virtual void OnEnable() =>
        Interactable.OnInteract += OnInteract;

    protected virtual void OnDisable() =>
        Interactable.OnInteract -= OnInteract;

    public virtual void Initialize(CircuitComponentCode code, ulong id) =>
        Id = id;

    protected virtual void OnInteract() { }
}