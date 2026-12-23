using Unity.Scripting.LifecycleManagement;

[AutoStaticsCleanup]
public partial class ToolManager : Singleton<ToolManager>
{
    public static ToolCode CurrentTool { get; private set; } = ToolCode.Selection;

    protected override void Awake()
    {
        base.Awake();

        InputManager.OnChangeTool += (tool) => CurrentTool = tool;
    }
}