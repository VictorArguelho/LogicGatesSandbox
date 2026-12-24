using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class ToolManager : Singleton<ToolManager>
{
    public static ToolCode CurrentTool { get; private set; } = ToolCode.Selection;

    public static event Action<ToolCode> OnToolChange;

    protected override void Awake()
    {
        base.Awake();

        InputManager.OnChangeTool += HandleToolChange;
    }

    private void HandleToolChange(ToolCode tool)
    {
        CurrentTool = tool;
        OnToolChange?.Invoke(tool);
    }
}