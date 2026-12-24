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
    public static event Action OnStartPastePreview;
    public static event Action OnEndPastePreview;

    public static event Action OnCopy;
    public static event Action OnPaste;
    public static event Action OnSpawn;
    public static event Action OnDelete;

    public static event Action OnStartSelect;
    public static event Action OnEndSelect;
    public static event Action OnInteract;

    public static event Action OnMouseMove;

    public static bool IsMovingCamera => Input.GetMouseButton(2);
    public static bool IsDragging => Input.GetMouseButton(1);

    public static bool IsShiftPressed => Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
    public static bool IsControlPressed => Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);

    public static Vector2 MouseScreenPosition { get; private set; }
    public static Vector2 MouseScreenTranslation { get; private set; }
    public static Vector2 MouseWorldPosition { get; private set; }
    public static Vector2 MouseWorldTranslation { get; private set; }
    public static float ScrollDelta => Input.GetAxis("Mouse ScrollWheel");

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
    private static bool IsInAction => _isSpawning || _isPasting;

    private static bool _activated = true;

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
        UpdatePreviewEvents();
        UpdateControlEvents();
        UpdateInteractionEvents();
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
        if (Input.GetKeyDown(KeyCode.Alpha1) && !IsInAction)
            OnChangeTool?.Invoke(ToolCode.Selection);

        if (Input.GetKeyDown(KeyCode.Alpha2) && !IsInAction)
            OnChangeTool?.Invoke(ToolCode.Cable);
    }

    private static void UpdatePreviewEvents()
    {

        if (Input.GetKeyDown(KeyCode.E) && !_isPasting && !_isSelecting)
        {
            _isSpawning = true;
            OnStartSpawnPreview?.Invoke();
        }   

        if (Input.GetKeyUp(KeyCode.E) && _isSpawning)
            OnEndSpawnPreview?.Invoke();

        if (IsControlPressed && Input.GetKeyDown(KeyCode.V) && !_isSpawning && !_isSelecting)
        {
            _isPasting = true;
            OnStartPastePreview?.Invoke();
        }

        if (Input.GetKeyUp(KeyCode.V) && _isPasting)
            OnEndPastePreview?.Invoke();
    }

    private static void UpdateControlEvents()
    {
        if (IsControlPressed && Input.GetKeyUp(KeyCode.C) && !IsInAction)
            OnCopy?.Invoke();

        if (Input.GetKeyUp(KeyCode.V) && _isPasting)
        {
            _isPasting = false;
            OnPaste?.Invoke();
        }

        if (Input.GetKeyUp(KeyCode.E) && _isSpawning)
        {
            _isSpawning = false;
            OnSpawn?.Invoke();
        }

        if ((Input.GetKeyDown(KeyCode.Delete) || Input.GetKeyDown(KeyCode.Backspace)) && !IsInAction)
            OnDelete?.Invoke();
    }

    private static void UpdateInteractionEvents()
    {
        if (Input.GetMouseButtonDown(0))
        {
            _isSelecting = true;
            OnStartSelect?.Invoke();
        }

        if (Input.GetMouseButtonUp(0))
        {
            _isSelecting = false;
            OnEndSelect?.Invoke();
        }

        if (Input.GetKeyDown(KeyCode.F) && !IsInAction)
            OnInteract?.Invoke();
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
}