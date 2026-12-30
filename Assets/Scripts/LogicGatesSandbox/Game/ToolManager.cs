using System;
using System.Linq;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class ToolManager : Singleton<ToolManager>
{
    public static ToolCode CurrentTool { get; private set; } = ToolCode.Main;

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

    public static bool IsTool(params ToolCode[] tool) =>
        tool.Contains(CurrentTool);
}