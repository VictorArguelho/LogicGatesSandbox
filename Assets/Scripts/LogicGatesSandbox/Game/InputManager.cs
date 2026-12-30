using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class InputManager : Singleton<InputManager>
{
    private static Camera _camera;

    public static event Action<ToolCode> OnChangeTool;

    public static event Action OnStartSpawnPreview;
    public static event Action OnEndSpawnPreview;
    public static event Action OnSpawn;
    public static event Action OnDelete;
    public static event Action OnInteract;
    public static event Action OnCopy;
    public static event Action OnStartPastePreview;
    public static event Action OnEndPastePreview;
    public static event Action OnPaste;

    public static event Action OnStartSelect;
    public static event Action OnEndSelect;

    public static bool IsMovingCamera => Input.GetMouseButton(2);
    public static bool IsDragging => IsTool(ToolCode.Main) && Input.GetMouseButton(1);

    public static bool IsShiftPressed => Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
    public static bool IsControlPressed => Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);

    public static event Action OnMouseMove;

    public static Vector2 MouseScreenPosition { get; private set; }
    public static Vector2 MouseScreenTranslation { get; private set; }
    public static Vector2 MouseWorldPosition { get; private set; }
    public static Vector2 MouseWorldTranslation { get; private set; }
    public static float ScrollDelta => Input.GetAxis("Mouse ScrollWheel");

    private static bool _activated = true;
    public static bool Activated
    {
        get => _activated;
        set
        {
            _activated = value;
            if (_activated == false)
                CancelActions();
        }
    }
    private static bool IsInAction => _isSelecting || _isSpawning || _isPasting;

    private static bool _isSelecting;
    private static bool _isSpawning;
    private static bool _isPasting;

    protected override void Awake()
    {
        base.Awake();
        _camera = Camera.main;
    }

    protected override void Update()
    {
        base.Update();

        UpdateMousePositions();

        if (!Activated)
            return;

        UpdateToolEvents();

        if (IsTool(ToolCode.Main))
            UpdateMainToolEvents();


        UpdateGeneralEvents();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
            return;

        CancelActions();
    }

    private void UpdateMousePositions()
    {
        Vector2 screenPosition = Input.mousePosition;
        Vector2 wordlPosition = _camera.ScreenToWorldPoint(screenPosition);

        MouseScreenTranslation = screenPosition - MouseScreenPosition;
        MouseScreenPosition = screenPosition;

        MouseWorldTranslation = wordlPosition - MouseWorldPosition;
        MouseWorldPosition = wordlPosition;

        if (MouseScreenTranslation != Vector2.zero)
            OnMouseMove?.Invoke();
    }

    private static void UpdateToolEvents()
    {
        if (IsInAction)
            return;

        if (Input.GetKeyDown(KeyCode.Alpha1))
            OnChangeTool?.Invoke(ToolCode.Main);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            OnChangeTool?.Invoke(ToolCode.Wiring);

        if (Input.GetKeyDown(KeyCode.Alpha3))
            OnChangeTool?.Invoke(ToolCode.Compact);
    }

    private static void UpdateMainToolEvents()
    {
        if (Input.GetKeyDown(KeyCode.E) && !_isPasting && !_isSelecting)
        {
            _isSpawning = true;
            OnStartSpawnPreview?.Invoke();
        }

        if (Input.GetKeyUp(KeyCode.E) && _isSpawning)
        {
            _isSpawning = false;
            OnEndSpawnPreview?.Invoke();
            OnSpawn?.Invoke();
        }

        if ((Input.GetKeyDown(KeyCode.Delete) || Input.GetKeyDown(KeyCode.Backspace)) && !IsInAction)
            OnDelete?.Invoke();

        if (Input.GetKeyDown(KeyCode.F) && !IsInAction)
            OnInteract?.Invoke();

        if (IsControlPressed && Input.GetKeyUp(KeyCode.C) && !IsInAction)
            OnCopy?.Invoke();

        if (IsControlPressed && Input.GetKeyDown(KeyCode.V) && !_isSpawning && !_isSelecting)
        {
            _isPasting = true;
            OnStartPastePreview?.Invoke();
        }

        if (Input.GetKeyUp(KeyCode.V) && _isPasting)
        {
            _isPasting = false;
            OnEndPastePreview?.Invoke();
            OnPaste?.Invoke();
        }
    }

    private static void UpdateGeneralEvents()
    {
        if (Input.GetMouseButtonDown(0) && !IsInAction)
        {
            _isSelecting = true;
            OnStartSelect?.Invoke();
        }

        if (Input.GetMouseButtonUp(0) && _isSelecting)
        {
            _isSelecting = false;
            OnEndSelect?.Invoke();
        }
    }

    private static void CancelActions()
    {
        if (_isSpawning)
        {
            _isSpawning = false;
            OnEndSpawnPreview?.Invoke();
        }

        if (_isPasting)
        {
            _isPasting = false;
            OnEndPastePreview?.Invoke();
        }

        if (_isSelecting)
        {
            _isSelecting = false;
            OnEndSelect?.Invoke();
        }
    }

    private static bool IsTool(params ToolCode[] tool) =>
        ToolManager.IsTool(tool);
}