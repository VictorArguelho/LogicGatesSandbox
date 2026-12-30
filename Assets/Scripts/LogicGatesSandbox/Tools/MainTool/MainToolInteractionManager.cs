using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class MainToolInteractionManager : Singleton<MainToolInteractionManager>
{
    public static event Action<Vector2> OnDrag;
    public static event Action OnInteract;
    public static event Action OnDelete;

    protected override void Awake()
    {
        base.Awake();

        InputManager.OnDelete += () => OnDelete?.Invoke();
        InputManager.OnInteract += () => OnInteract?.Invoke();
        InputManager.OnMouseMove += HandleMouseMove;
    }

    private void HandleMouseMove()
    {
        if (InputManager.IsDragging)
            OnDrag?.Invoke(InputManager.MouseWorldTranslation);
    }
}