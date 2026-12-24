using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class InputManager : Singleton<InputManager>
{
    private static Camera _camera;

    public static event Action<ToolCode> OnChangeTool;
    public static event Action OnStartSpawnPreview;
    public static event Action OnStartPastePreview;
    public static event Action OnEndSpawnPreview;
    public static event Action OnEndPastePreview;
    public static event Action OnSpawn;

    public static event Action OnCopy;
    public static event Action OnPaste;

    public static event Action OnStartSelect;
    public static event Action OnEndSelect;
    public static event Action OnInteract;
    public static event Action OnDelete;

    public static event Action OnMouseMove;

    public static bool IsMovingCamera => Input.GetMouseButton(2);

    public static bool IsDragging => Input.GetMouseButton(1);
    public static bool IsShiftPressed => Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

    public static Vector2 MouseScreenPosition { get; private set; }
    public static Vector2 MouseScreenTranslation { get; private set; }
    public static Vector2 MouseWorldPosition { get; private set; }
    public static Vector2 MouseWordlTranslation { get; private set; }
    public static float ScrollDelta => Input.GetAxis("Mouse ScrollWheel");


    private void Start()
    {
        _camera = Camera.main;
    }

    protected override void Update()
    {
        base.Update();

        UpdateMousePositions();

        if (Input.GetMouseButtonDown(0))
            OnStartSelect?.Invoke();
                
        if (Input.GetMouseButtonUp(0))
            OnEndSelect?.Invoke();

        if (Input.GetKeyDown(KeyCode.Delete) || Input.GetKeyDown(KeyCode.Backspace))
            OnDelete?.Invoke();

        if (Input.GetKeyDown(KeyCode.F))
            OnInteract?.Invoke();

        if (Input.GetKeyDown(KeyCode.E))
            OnStartSpawnPreview?.Invoke();

        if (Input.GetKeyUp(KeyCode.E))
            OnEndSpawnPreview?.Invoke();

        if (Input.GetKeyUp(KeyCode.E))
            OnSpawn?.Invoke();

        if (Input.GetKeyDown(KeyCode.Alpha1))
            OnChangeTool?.Invoke(ToolCode.Selection);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            OnChangeTool?.Invoke(ToolCode.Cable);

        if (Input.GetKeyUp(KeyCode.C))
            OnCopy?.Invoke();

        if (Input.GetKeyDown(KeyCode.V))
            OnStartPastePreview?.Invoke();

        if (Input.GetKeyUp(KeyCode.V))
            OnEndPastePreview?.Invoke();

        if (Input.GetKeyUp(KeyCode.V))
            OnPaste?.Invoke();
    }

    private void UpdateMousePositions()
    {
        Vector2 screenPosition = Input.mousePosition;
        Vector2 wordlPosition = _camera.ScreenToWorldPoint(screenPosition);

        MouseScreenTranslation = screenPosition - MouseScreenPosition;
        MouseScreenPosition = screenPosition;

        MouseWordlTranslation = wordlPosition - MouseWorldPosition;
        MouseWorldPosition = wordlPosition;

        if (MouseScreenTranslation != Vector2.zero)
            OnMouseMove?.Invoke();
    }
}