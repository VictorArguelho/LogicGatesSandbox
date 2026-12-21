using UnityEngine;

[RequireComponent(typeof(Selectable))]
public class Interactable : MonoBehaviour
{
    private Selectable _selectable;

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
        InteractionManager.OnMove += HandleMove;
        InteractionManager.OnDelete += HandleDelete;
    }

    private void Unregister()
    {
        InteractionManager.OnMove -= HandleMove;
        InteractionManager.OnDelete -= HandleDelete;
    }

    private void HandleMove(Vector2 translation) =>
        transform.Translate(translation);

    private void HandleDelete() =>
        _selectable.Delete();
}