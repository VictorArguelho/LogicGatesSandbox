using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class InteractionManager : Singleton<InteractionManager>
{
    public static event Action<Vector2> OnMove;
    public static event Action OnDelete;

    protected override void Awake()
    {
        base.Awake();

        InputManager.OnDelete += () => OnDelete?.Invoke();
    }

    protected override void Update()
    {
        base.Update();

        if (InputManager.IsDragging && InputManager.MouseWordlTranslation != Vector2.zero)
            OnMove?.Invoke(InputManager.MouseWordlTranslation);
    }
}