using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class InputManager : Singleton<InputManager>
{
    private static Camera _camera;

    public static event Action OnStartSelect;
    public static event Action OnEndSelect;
    public static event Action OnDelete;

    public static bool IsDragging => Input.GetMouseButton(1);
    public static bool IsShiftPressed => Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

    public static Vector2 MouseWorldPosition { get; private set; }
    public static Vector2 MouseTranslation { get; private set; }


    private void Start()
    {
        _camera = Camera.main;
    }

    protected override void Update()
    {
        base.Update();

        Vector2 mousePosition = _camera.ScreenToWorldPoint(Input.mousePosition);
        MouseTranslation = mousePosition - MouseWorldPosition;
        MouseWorldPosition = mousePosition;

        if (Input.GetMouseButtonDown(0))
            OnStartSelect?.Invoke();
                
        if (Input.GetMouseButtonUp(0))
            OnEndSelect?.Invoke();

        if (Input.GetKeyDown(KeyCode.Delete) || Input.GetKeyDown(KeyCode.Backspace))
            OnDelete?.Invoke();
    }
}